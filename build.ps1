<#
.SYNOPSIS
    Compila HttpServer y prepara en dist/ los archivos para GitHub Releases.

.DESCRIPTION
    Genera en dist/ (X.Y.Z es la versión de HttpSever.csproj):
      HttpServer.exe                             Normal: muy pequeño; necesita .NET Desktop Runtime 10.
      HttpServer-vX.Y.Z-win-x64-portable.exe     Portable: todo incluido, funciona sin instalar nada.
      HttpServer-vX.Y.Z-win-x64-instalador.exe   Instalador, con .NET incluido.
      SHA256SUMS.txt                             Hashes para verificar las descargas.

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
$dist = Join-Path $root 'dist'
$runtime = 'win-x64'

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

$version = ([xml](Get-Content $project -Raw -Encoding UTF8)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$prefix = "HttpServer-v$version-$runtime"
$staging = Join-Path ([IO.Path]::GetTempPath()) ("HttpServer-" + [guid]::NewGuid())

function Publish-Variant([string]$Name, [bool]$SelfContained, [bool]$Compress) {
    Write-Host "Publicando variante $Name..." -ForegroundColor Cyan
    $output = Join-Path $staging $Name
    $arguments = @("-p:RuntimeIdentifier=$runtime", "-p:SelfContained=$SelfContained")
    if ($SelfContained) {
        $arguments += '-p:IncludeNativeLibrariesForSelfExtract=true', "-p:EnableCompressionInSingleFile=$Compress"
    }
    & dotnet publish $project -c Release @arguments -o $output --nologo --verbosity quiet | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish falló (código $LASTEXITCODE)." }
    return $output
}

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Path $dist | Out-Null

try {
    $normal = Publish-Variant 'normal' $false $false
    Copy-Item (Join-Path $normal 'HttpServer.exe') $dist

    $portable = Publish-Variant 'portable' $true $true
    Copy-Item (Join-Path $portable 'HttpServer.exe') (Join-Path $dist "$prefix-portable.exe")

    # Sin comprimir: el instalador ya comprime, y así la aplicación instalada arranca antes.
    $installed = Publish-Variant 'instalador' $true $false
    & $Iscc /Qp "/DVersion=$version" "/DOrigen=$installed" "/DDestino=$dist" (Join-Path $root 'installer\HttpServer.iss')
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup falló (código $LASTEXITCODE)." }
}
finally {
    Remove-Item $staging -Recurse -Force -ErrorAction SilentlyContinue
}

$hashes = Get-ChildItem $dist -Filter *.exe | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(), $_.Name
}
[IO.File]::WriteAllLines((Join-Path $dist 'SHA256SUMS.txt'), [string[]]$hashes)

Write-Host "HttpServer $version listo en $dist" -ForegroundColor Green
Get-ChildItem $dist -File | ForEach-Object { '  {0,-45} {1,8:N1} MB' -f $_.Name, ($_.Length / 1MB) }
