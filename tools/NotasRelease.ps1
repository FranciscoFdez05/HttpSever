<#
.SYNOPSIS
    Prepara la descripción del release de una etiqueta: su sección de CHANGELOG.md y cómo instalarlo.

.EXAMPLE
    ./tools/NotasRelease.ps1 -Etiqueta v2.3.0 -Destino notas.md
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Etiqueta,
    [Parameter(Mandatory)][string]$Destino
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot

$version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props') -Raw -Encoding UTF8)).Project.PropertyGroup.Version
if ($Etiqueta -cne "v$version") { throw "La etiqueta $Etiqueta no coincide con la versión $version de Directory.Build.props." }

$changelog = [IO.File]::ReadAllText((Join-Path $root 'CHANGELOG.md')) -replace "`r`n", "`n"
$notas = [regex]::Match($changelog, "(?ms)^## \[$([regex]::Escape($version))\][^\n]*\n(.*?)(?=^## \[|\z)").Groups[1].Value.Trim()
if (-not $notas) { throw "CHANGELOG.md no tiene una sección para $version." }

# «win-x64» es lo que necesita la mayoría de los equipos.
$instalacion = @"
### Instalación
- **Instalador** (recomendado): ``HttpServer-$version-win-x64-setup.exe``. En Windows ARM, el ``win-arm64``; en Windows de 32 bits, el ``win-x86``. Si ya tienes HttpServer instalado, ejecútalo encima: actualiza la versión y conserva las preferencias.
- **Portable**, sin instalar nada: ``HttpServer-$version-win-x64-portable.exe``. **Línea de comandos**: ``httpserver-cli-$version-win-x64.exe``. También para ``win-arm64`` y ``win-x86``.
- Los archivos no llevan firma digital, así que Windows SmartScreen puede mostrar una advertencia al abrirlos. Puedes comprobarlos con los hashes de ``SHA256SUMS``.
"@ -replace "`r`n", "`n"

[IO.File]::WriteAllText($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destino), "$notas`n`n$instalacion`n")
