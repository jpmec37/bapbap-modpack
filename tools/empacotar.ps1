param(
    [string]$BapbapDir = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP",
    [string]$Dotnet = "dotnet",
    [string]$Version = "1.0-beta-kat",
    [string]$OutDir = "",
    [string]$DotnetPortableZip = ""
)

# Runtime .NET 6 portatil: o MelonLoader 0.7.3 procura em
# <jogo>\MelonLoader\Dependencies\dotnet ANTES do .NET do sistema e antes de
# tentar baixar do GitHub. E o mesmo pacote que ele baixaria (LavaGang/PortableDotnet).
$portableUrl = "https://github.com/LavaGang/PortableDotnet/raw/refs/heads/6.0.25/dotnet6.windows.x86_64.zip"
$portableSha256 = "5C5426532311AC569ACDE59858A2E341648662ECFDC6CF0DE004F6424398C073"

# Monta o zip de release do BAPBAP Modpack:
#   1) compila BAPBAPModpack em Release (net6.0)
#   2) copia o instalador, a DLL unificada e o MelonLoader da instalacao local do jogo
#   3) embute o runtime .NET 6 portatil em files\MelonLoader\Dependencies\dotnet
#   4) gera OutDir\BAPBAP-Modpack-v<Version>.zip
# Uso:
#   powershell -ExecutionPolicy Bypass -File tools\empacotar.ps1 -Version 1.0-beta-kat
#   powershell -ExecutionPolicy Bypass -File tools\empacotar.ps1 -BapbapDir "D:\SteamLibrary\steamapps\common\BAPBAP"

$ErrorActionPreference = "Stop"

$repo = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutDir)) { $OutDir = Join-Path $repo "release" }

if (-not (Test-Path -LiteralPath (Join-Path $BapbapDir "bapbap.exe"))) {
    throw "Nao achei bapbap.exe em '$BapbapDir'. Passe -BapbapDir '<pasta do BAPBAP>'."
}
$melon = Join-Path $BapbapDir "MelonLoader"
foreach ($need in @("net6\MelonLoader.dll", "Il2CppAssemblies\Assembly-CSharp.dll")) {
    if (-not (Test-Path -LiteralPath (Join-Path $melon $need))) {
        throw "Nao achei '$need' em '$melon'. Abra o jogo pelo menos uma vez com o MelonLoader para gerar os arquivos."
    }
}

# 1) build
$project = Join-Path $repo "src\BAPBAPModpack\BAPBAPModpack.csproj"
& $Dotnet build $project -c Release --nologo "-p:BapbapDir=$BapbapDir"
if ($LASTEXITCODE -ne 0) { throw "Falha ao compilar BAPBAPModpack." }

$dll = Join-Path $repo "src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll"
if (-not (Test-Path -LiteralPath $dll)) {
    throw "DLL compilada nao encontrada: $dll"
}

# 2) staging
$stage = Join-Path ([System.IO.Path]::GetTempPath()) ("bapbap-modpack-stage-" + [guid]::NewGuid().ToString("N"))
$pkg = Join-Path $stage "BAPBAP-Modpack"
$files = Join-Path $pkg "files"
New-Item -ItemType Directory -Path $files -Force | Out-Null

try {
    Copy-Item -LiteralPath (Join-Path $repo "installer\INSTALAR.bat") -Destination $pkg
    Copy-Item -LiteralPath (Join-Path $repo "installer\DESINSTALAR.bat") -Destination $pkg
    Copy-Item -LiteralPath (Join-Path $repo "installer\LEIA-ME.txt") -Destination $pkg
    foreach ($document in @("LICENSE", "THIRD-PARTY-NOTICES.md", "CHANGELOG.md")) {
        Copy-Item -LiteralPath (Join-Path $repo $document) -Destination $pkg
    }
    $installerFiles = Join-Path $repo "installer\files"
    Copy-Item -LiteralPath (Join-Path $installerFiles ".bapbap-melonloader.json") -Destination $files
    Copy-Item -LiteralPath (Join-Path $installerFiles "UserData") -Destination $files -Recurse
    $mods = Join-Path $files "Mods"
    New-Item -ItemType Directory -Path $mods | Out-Null
    Copy-Item -LiteralPath $dll -Destination $mods

    foreach ($sub in @("Dependencies", "Documentation", "net35", "net472", "net6")) {
        $from = Join-Path $melon $sub
        if (-not (Test-Path -LiteralPath $from)) { throw "Pasta do MelonLoader ausente: $from" }
        Copy-Item -LiteralPath $from -Destination (Join-Path $files ("MelonLoader\" + $sub)) -Recurse -Force
    }
    Copy-Item -LiteralPath (Join-Path $BapbapDir "version.dll") -Destination (Join-Path $files "version.dll") -Force

    # Estes caches são gerados a partir dos arquivos do jogo na máquina local.
    $generator = Join-Path $files "MelonLoader\Dependencies\Il2CppAssemblyGenerator"
    foreach ($relativeCache in @("Config.cfg", "Cpp2IL\cpp2il_out", "UnityDependencies")) {
        $cache = Join-Path $generator $relativeCache
        if (Test-Path -LiteralPath $cache) {
            $resolvedCache = (Resolve-Path -LiteralPath $cache).Path
            if (-not $resolvedCache.StartsWith($generator + "\", [StringComparison]::OrdinalIgnoreCase)) {
                throw "Cache fora da pasta de staging: $resolvedCache"
            }
            Remove-Item -LiteralPath $resolvedCache -Recurse -Force
        }
    }

    # 3) runtime .NET 6 portatil (usado pelo MelonLoader antes do .NET do sistema)
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    if ([string]::IsNullOrWhiteSpace($DotnetPortableZip)) {
        $DotnetPortableZip = Join-Path ([System.IO.Path]::GetTempPath()) "dotnet6.windows.x86_64.zip"
    }
    $precisaBaixar = -not (Test-Path -LiteralPath $DotnetPortableZip)
    if (-not $precisaBaixar) {
        $precisaBaixar = (Get-FileHash -LiteralPath $DotnetPortableZip -Algorithm SHA256).Hash -ne $portableSha256
    }
    if ($precisaBaixar) {
        Write-Host "Baixando runtime .NET 6 portatil de $portableUrl ..."
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        Invoke-WebRequest -Uri $portableUrl -OutFile $DotnetPortableZip -UseBasicParsing
    }
    $gotHash = (Get-FileHash -LiteralPath $DotnetPortableZip -Algorithm SHA256).Hash
    if ($gotHash -ne $portableSha256) { throw "Hash inesperado do runtime .NET portatil: $gotHash" }

    $deps = Join-Path $files "MelonLoader\Dependencies"
    $portableDir = Join-Path $deps "dotnet"
    if (Test-Path -LiteralPath $portableDir) { Remove-Item -LiteralPath $portableDir -Recurse -Force }
    [System.IO.Compression.ZipFile]::ExtractToDirectory($DotnetPortableZip, $deps)
    if (-not (Test-Path -LiteralPath (Join-Path $portableDir "host\fxr\6.0.25\hostfxr.dll"))) {
        throw "Runtime .NET portatil extraido sem hostfxr.dll em '$portableDir'."
    }

    # 4) zip
    New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
    $zip = Join-Path $OutDir ("BAPBAP-Modpack-v{0}.zip" -f $Version)
    if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
    [System.IO.Compression.ZipFile]::CreateFromDirectory($pkg, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)

    $count = (Get-ChildItem -LiteralPath $pkg -Recurse -File).Count
    Write-Host ("OK -> {0} ({1} arquivos, {2:N1} MB)" -f $zip, $count, ((Get-Item -LiteralPath $zip).Length / 1MB))
}
finally {
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
}
