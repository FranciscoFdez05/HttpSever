<#
.SYNOPSIS
    Extrae de CHANGELOG.md la descripción del release de una etiqueta.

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
if ($Etiqueta -cne "v$version") { throw "La etiqueta $Etiqueta no coincide con la versión v$version de Directory.Build.props." }

$changelog = [IO.File]::ReadAllText((Join-Path $root 'CHANGELOG.md')) -replace "`r`n", "`n"
$notas = [regex]::Match($changelog, "(?ms)^## \[$([regex]::Escape($Etiqueta))\][^\n]*\n(.*?)(?=^## \[|\z)").Groups[1].Value.Trim()
if (-not $notas) { throw "CHANGELOG.md no tiene una sección para $Etiqueta." }

[IO.File]::WriteAllText($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destino), "$notas`n")
