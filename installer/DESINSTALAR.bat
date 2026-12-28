@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion

echo ========================================================
echo         BAPBAP Modpack - Desinstalador de Mods
echo ========================================================
echo.

tasklist /FI "IMAGENAME eq bapbap.exe" 2>nul | find /I "bapbap.exe" >nul
if "%ERRORLEVEL%"=="0" (
    echo [ERRO] Feche o BAPBAP antes de desinstalar os mods.
    pause
    exit /b 1
)

set "GAME=%~1"
for %%P in (
    "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
    "C:\SteamLibrary\steamapps\common\BAPBAP"
    "D:\SteamLibrary\steamapps\common\BAPBAP"
    "D:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
    "E:\SteamLibrary\steamapps\common\BAPBAP"
    "F:\SteamLibrary\steamapps\common\BAPBAP"
) do (
    if not defined GAME if exist "%%~P\bapbap.exe" set "GAME=%%~P"
)

if not defined GAME (
    set /p "GAME=Cole aqui o caminho da pasta do BAPBAP (sem aspas): "
)

set "GAME=!GAME:"=!"
if not exist "!GAME!\bapbap.exe" (
    echo [ERRO] Nao encontrei "bapbap.exe" em: !GAME!
    pause
    exit /b 1
)

echo Removendo o modpack de "!GAME!\Mods"...
for %%F in (BAPBAPModpack.dll FiveAugments.dll BlackHpNumbers.dll) do (
    if exist "!GAME!\Mods\%%F" del /F /Q "!GAME!\Mods\%%F" 2>nul
    if exist "!GAME!\Mods\%%F" (
        echo [ERRO] Nao consegui remover Mods\%%F.
        pause
        exit /b 1
    )
)
echo Configuracoes em UserData e backups de DLLs preservados.

echo.
echo Deseja remover tambem o MelonLoader completo? (S/N)
set /p "RML=> "
if /I "!RML!"=="S" (
    del /F /Q "!GAME!\version.dll" 2>nul
    del /F /Q "!GAME!\.bapbap-melonloader.json" 2>nul
    rmdir /S /Q "!GAME!\MelonLoader" 2>nul
    echo MelonLoader removido!
)

echo.
echo Pronto! Seu BAPBAP foi limpo.
pause
