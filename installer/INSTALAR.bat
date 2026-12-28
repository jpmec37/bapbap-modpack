@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion

echo ========================================================
echo          BAPBAP Modpack v1.0-beta - Instalador
echo   (MelonLoader 0.7.3 + .NET 6 portatil + BAPBAPModpack.dll)
echo ========================================================
echo.

set "SRC=%~dp0files"
set "FALTANDO="
for %%F in (
    "version.dll"
    ".bapbap-melonloader.json"
    "MelonLoader\net6\MelonLoader.dll"
    "MelonLoader\Dependencies\Il2CppAssemblyGenerator\Il2CppAssemblyGenerator.dll"
    "MelonLoader\Dependencies\dotnet\host\fxr\6.0.25\hostfxr.dll"
    "MelonLoader\Dependencies\dotnet\shared\Microsoft.NETCore.App\6.0.25\coreclr.dll"
    "Mods\BAPBAPModpack.dll"
    "UserData\FiveAugments.json"
    "UserData\BlackHpNumbers.json"
    "UserData\Loader.cfg"
) do (
    if not exist "%SRC%\%%~F" set "FALTANDO=!FALTANDO! %%~F"
)

if defined FALTANDO (
    echo [ERRO] Faltam arquivos do pacote na pasta "files":
    echo   !FALTANDO!
    echo.
    echo Causas comuns:
    echo  - o .zip nao foi extraido por completo ^(extraia tudo de novo numa pasta nova^);
    echo  - o antivirus colocou algum arquivo em quarentena ^(o version.dll e o
    echo    MelonLoader costumam dar falso positivo^).
    echo.
    pause
    exit /b 1
)

:: Verifica se o jogo esta aberto
tasklist /FI "IMAGENAME eq bapbap.exe" 2>nul | find /I "bapbap.exe" >nul
if not errorlevel 1 (
    echo [AVISO] O BAPBAP esta aberto agora!
    echo Feche o jogo antes de continuar.
    echo.
    pause
    tasklist /FI "IMAGENAME eq bapbap.exe" 2>nul | find /I "bapbap.exe" >nul
    if not errorlevel 1 (
        echo [ERRO] O BAPBAP ainda esta aberto. Feche o jogo e tente novamente.
        pause
        exit /b 1
    )
)

:: Tenta detectar a pasta do BAPBAP automaticamente
set "GAME=%~1"
for %%P in (
    "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
    "C:\Program Files\Steam\steamapps\common\BAPBAP"
    "C:\SteamLibrary\steamapps\common\BAPBAP"
    "D:\SteamLibrary\steamapps\common\BAPBAP"
    "D:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
    "E:\SteamLibrary\steamapps\common\BAPBAP"
    "F:\SteamLibrary\steamapps\common\BAPBAP"
    "G:\SteamLibrary\steamapps\common\BAPBAP"
) do (
    if not defined GAME if exist "%%~P\bapbap.exe" set "GAME=%%~P"
)

:: Tenta tambem as bibliotecas listadas no Steam (libraryfolders.vdf)
if not defined GAME (
    set "STEAMDIR="
    for /f "tokens=2,*" %%A in ('reg query "HKCU\Software\Valve\Steam" /v SteamPath 2^>nul ^| find /I "SteamPath"') do set "STEAMDIR=%%B"
    if defined STEAMDIR set "STEAMDIR=!STEAMDIR:/=\!"
    if defined STEAMDIR if exist "!STEAMDIR!\steamapps\libraryfolders.vdf" call :procurar_vdf "!STEAMDIR!\steamapps\libraryfolders.vdf"
)

if not defined GAME (
    echo Nao encontrei o BAPBAP automaticamente.
    echo Como achar: na Steam, clique direito no BAPBAP ^> Gerenciar ^> Explorar arquivos locais.
    echo.
    set /p "GAME=Cole aqui o caminho da pasta do BAPBAP (sem aspas): "
)

set "GAME=!GAME:"=!"
if not exist "!GAME!\bapbap.exe" (
    echo.
    echo [ERRO] Nao encontrei "bapbap.exe" em:
    echo !GAME!
    echo.
    pause
    exit /b 1
)

echo Pasta encontrada: !GAME!
echo.
echo Instalando MelonLoader 0.7.3, BAPBAPModpack e configuracoes...
echo.

set "FALHAS=0"
call :copiar_arquivo "%SRC%\version.dll" "!GAME!\version.dll" "version.dll"
call :copiar_arquivo "%SRC%\.bapbap-melonloader.json" "!GAME!\.bapbap-melonloader.json" ".bapbap-melonloader.json"
call :copiar_pasta "%SRC%\MelonLoader" "!GAME!\MelonLoader" "MelonLoader"
call :copiar_pasta "%SRC%\UserData\FiveAugments\Icons" "!GAME!\UserData\FiveAugments\Icons" "Icones de augments"
for %%F in (FiveAugments.json BlackHpNumbers.json Loader.cfg) do (
    if exist "!GAME!\UserData\%%F" (
        echo [OK] UserData\%%F preservado
    ) else (
        call :copiar_arquivo "%SRC%\UserData\%%F" "!GAME!\UserData\%%F" "UserData\%%F"
        call :conferir "!GAME!\UserData\%%F" "%SRC%\UserData\%%F" "UserData\%%F"
    )
)
echo.

:: Confere se os arquivos principais ficaram iguais aos do pacote
call :conferir "!GAME!\version.dll" "%SRC%\version.dll" "version.dll"
call :conferir "!GAME!\MelonLoader\net6\MelonLoader.dll" "%SRC%\MelonLoader\net6\MelonLoader.dll" "MelonLoader\net6\MelonLoader.dll"
call :conferir "!GAME!\MelonLoader\Dependencies\dotnet\host\fxr\6.0.25\hostfxr.dll" "%SRC%\MelonLoader\Dependencies\dotnet\host\fxr\6.0.25\hostfxr.dll" "MelonLoader\Dependencies\dotnet\host\fxr\6.0.25\hostfxr.dll"
call :conferir "!GAME!\MelonLoader\Dependencies\dotnet\shared\Microsoft.NETCore.App\6.0.25\coreclr.dll" "%SRC%\MelonLoader\Dependencies\dotnet\shared\Microsoft.NETCore.App\6.0.25\coreclr.dll" "MelonLoader\Dependencies\dotnet\shared\Microsoft.NETCore.App\6.0.25\coreclr.dll"
echo.

if "!FALHAS!"=="0" call :instalar_mod_unificado

if "!FALHAS!" NEQ "0" (
    echo ========================================================
    echo   [ERRO] A INSTALACAO NAO FOI CONCLUIDA - falhas: !FALHAS!
    echo ========================================================
    echo.
    echo Possiveis causas:
    echo  - falta de permissao para escrever na pasta do jogo:
    echo    feche esta janela, clique com o botao direito no INSTALAR.bat
    echo    e escolha "Executar como administrador";
    echo  - o antivirus bloqueou ou apagou algum arquivo ^(veja se ele avisou algo^);
    echo  - o jogo abriu durante a copia: feche o BAPBAP e rode o INSTALAR.bat de novo.
    echo.
    pause
    exit /b 1
)

echo ========================================================
echo              INSTALACAO CONCLUIDA COM SUCESSO!
echo ========================================================
echo.
echo O pacote ja inclui o runtime .NET 6 portatil: nao precisa
echo instalar o .NET nem baixar nada.
echo.
echo Agora e so abrir o BAPBAP pela Steam.
echo NA PRIMEIRA VEZ, pode demorar uns 20 a 40 segundos a mais
echo enquanto o MelonLoader gera os arquivos internos do jogo.
echo.
echo Ao entrar no jogo, confira se aparecem as 5 cartas de augment
echo e os numeros de vida em preto na barra de HP.
echo Se algo nao aparecer, envie o arquivo BAPBAP\MelonLoader\Latest.log.
echo.
echo Dica: se usar BapHub, NAO deixe ele trocar o MelonLoader 0.7.3.
echo.
pause
exit /b 0

:instalar_mod_unificado
set "MODS=!GAME!\Mods"
set "BACKUP="
if exist "!MODS!\*.dll" (
    call :reservar_backup
    if errorlevel 1 (
        echo [ERRO] Nao consegui criar a pasta de backup das DLLs.
        set /a FALHAS+=1
        goto :eof
    )
    for %%F in ("!MODS!\*.dll") do (
        move /-Y "%%~fF" "!BACKUP!\" >nul
        if errorlevel 1 (
            echo [ERRO] Nao consegui mover %%~nxF para o backup.
            set /a FALHAS+=1
            goto :restaurar_mods
        )
    )
)
call :copiar_arquivo "%SRC%\Mods\BAPBAPModpack.dll" "!MODS!\BAPBAPModpack.dll" "Mods\BAPBAPModpack.dll"
call :conferir "!MODS!\BAPBAPModpack.dll" "%SRC%\Mods\BAPBAPModpack.dll" "Mods\BAPBAPModpack.dll"
if not "!FALHAS!"=="0" (
    if exist "!MODS!\BAPBAPModpack.dll" del /F /Q "!MODS!\BAPBAPModpack.dll" 2>nul
    goto :restaurar_mods
)
if defined BACKUP echo [OK] DLLs anteriores guardadas em "!BACKUP!"
goto :eof

:reservar_backup
set "BACKUP=!GAME!\BAPBAPModpack-Backups\!RANDOM!-!RANDOM!"
if exist "!BACKUP!" goto :reservar_backup
mkdir "!BACKUP!" 2>nul
exit /b !errorlevel!

:restaurar_mods
if not defined BACKUP goto :eof
for %%F in ("!BACKUP!\*.dll") do if exist "%%~fF" (
    move /-Y "%%~fF" "!MODS!\" >nul
    if errorlevel 1 echo [ERRO] Restaure %%~nxF de "!BACKUP!" antes de abrir o jogo.
)
goto :eof

:procurar_vdf
if not exist "%~1" goto :eof
for /f "usebackq tokens=1,*" %%A in ("%~1") do (
    if /I "%%~A"=="path" (
        set "LIB=%%~B"
        set "LIB=!LIB:\\=\!"
        if not defined GAME if exist "!LIB!\steamapps\common\BAPBAP\bapbap.exe" set "GAME=!LIB!\steamapps\common\BAPBAP"
    )
)
goto :eof

:copiar_arquivo
set "D1=%~dp1"
set "D2=%~dp2"
set "D1=!D1:~0,-1!"
set "D2=!D2:~0,-1!"
robocopy "!D1!" "!D2!" "%~nx1" /R:1 /W:1 /NFL /NDL /NJH /NJS /NP >nul
set "RC=!errorlevel!"
if !RC! GEQ 8 (
    echo [ERRO] Falha ao copiar %~3
    set /a FALHAS+=1
) else (
    echo [OK] %~3
)
goto :eof

:copiar_pasta
robocopy "%~1" "%~2" /E /R:1 /W:1 /NFL /NDL /NJH /NJS /NP >nul
set "RC=!errorlevel!"
if !RC! GEQ 8 (
    echo [ERRO] Falha ao copiar a pasta %~3
    set /a FALHAS+=1
) else (
    echo [OK] %~3
)
goto :eof

:conferir
if not exist "%~1" (
    echo [ERRO] %~3 nao foi encontrado na pasta do jogo
    set /a FALHAS+=1
    goto :eof
)
fc /b "%~1" "%~2" >nul 2>&1
if errorlevel 1 (
    echo [ERRO] %~3 ficou diferente do pacote depois da copia
    set /a FALHAS+=1
) else (
    echo [OK] %~3
)
goto :eof
