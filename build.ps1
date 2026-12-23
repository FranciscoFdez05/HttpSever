<#
.SYNOPSIS
    Compila HttpServer y prepara en dist/ los archivos para GitHub Releases.

.DESCRIPTION
    Genera en dist/ (X.Y.Z es la versión de Directory.Build.props), para win-x64, win-x86 y win-arm64:
      HttpServer-vX.Y.Z-<runtime>-setup.exe     Instalador.
      HttpServer-vX.Y.Z-<runtime>-portable.exe  Portable: funciona sin instalar nada.
      httpserver-cli-vX.Y.Z-<runtime>.exe       Línea de comandos.
      SHA256SUMS                                Hashes para verificar las descargas.
    Todos incluyen .NET.

    Requiere el SDK de .NET 10 o posterior e Inno Setup 6.3 o posterior (https://jrsoftware.org/isdl.php).

.EXAMPLE
    .\build.ps1
.EXAMPLE
    .\build.ps1 -Iscc C:\ruta\ISCC.exe
#>
[CmdletBinding()]
param(
    # Ruta de ISCC.exe; si se omite, se busca en el PATH y en las carpetas habituales.
    [string]$Iscc
)

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$project = Join-Path $root 'HttpSever.csproj'
$cliProject = Join-Path $root 'Cli\HttpServer.Cli.csproj'
$dist = Join-Path $root 'dist'
$runtimes = 'win-x64', 'win-x86', 'win-arm64'

if (-not $Iscc) {
    $Iscc = @(
        (Get-Command ISCC.exe -ErrorAction SilentlyContinue).Source
        foreach ($base in $env:ProgramFiles, ${env:ProgramFiles(x86)}, "$env:LOCALAPPDATA\Programs") {
            "$base\Inno Setup 7\ISCC.exe"
            "$base\Inno Setup 6\ISCC.exe"
        }
    ) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
}
if (-not $Iscc -or -not (Test-Path $Iscc)) {
    throw 'No se encontró Inno Setup. Instálalo (https://jrsoftware.org/isdl.php) o indica la ruta con -Iscc.'
}

$version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props') -Raw -Encoding UTF8)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$staging = Join-Path ([IO.Path]::GetTempPath()) ("HttpServer-" + [guid]::NewGuid())

function Publish-Variant([string]$Project, [string]$Name, [string]$Runtime, [string[]]$Options) {
    Write-Host "Publicando $Name ($Runtime)..." -ForegroundColor Cyan
    $output = Join-Path $staging "$Name-$Runtime"
    & dotnet publish $Project -c Release "-p:RuntimeIdentifier=$Runtime" -p:SelfContained=true @Options -o $output --nologo --verbosity quiet | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish falló (código $LASTEXITCODE)." }
    return $output
}

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Path $dist | Out-Null

try {
    foreach ($runtime in $runtimes) {
        $portable = Publish-Variant $project 'portable' $runtime '-p:IncludeNativeLibrariesForSelfExtract=true', '-p:EnableCompressionInSingleFile=true'
        Copy-Item (Join-Path $portable 'HttpServer.exe') (Join-Path $dist "HttpServer-v$version-$runtime-portable.exe")

        $cli = Publish-Variant $cliProject 'cli' $runtime
        Copy-Item (Join-Path $cli 'httpserver-cli.exe') (Join-Path $dist "httpserver-cli-v$version-$runtime.exe")

        # Sin comprimir: el instalador ya comprime, y así la aplicación instalada arranca antes.
        $installed = Publish-Variant $project 'instalador' $runtime '-p:IncludeNativeLibrariesForSelfExtract=true', '-p:EnableCompressionInSingleFile=false'
        & $Iscc /Qp "/DVersion=$version" "/DRuntime=$runtime" "/DOrigen=$installed" "/DDestino=$dist" (Join-Path $root 'installer\HttpServer.iss')
        if ($LASTEXITCODE -ne 0) { throw "Inno Setup falló (código $LASTEXITCODE)." }
    }
}
finally {
    Remove-Item $staging -Recurse -Force -ErrorAction SilentlyContinue
}

$hashes = Get-ChildItem $dist -Filter *.exe | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(), $_.Name
}
[IO.File]::WriteAllText((Join-Path $dist 'SHA256SUMS'), ($hashes -join "`n") + "`n")

Write-Host "HttpServer v$version listo en $dist" -ForegroundColor Green
Get-ChildItem $dist -File | ForEach-Object { '  {0,-45} {1,8:N1} MB' -f $_.Name, ($_.Length / 1MB) }
