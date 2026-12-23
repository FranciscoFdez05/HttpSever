<#
.SYNOPSIS
    Genera la descripción del release a partir de CHANGELOG.md y de los archivos de dist/.

.EXAMPLE
    ./tools/NotasRelease.ps1 -Etiqueta 2.2.0 -Destino notas.md
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Etiqueta,
    [Parameter(Mandatory)][string]$Destino,
    [string]$Dist = (Join-Path $PSScriptRoot '..\dist')
)

$ErrorActionPreference = 'Stop'

$version = $Etiqueta -replace '^v', ''
$repo = 'FranciscoFdez05/HttpSever'
$descargas = "https://github.com/$repo/releases/download/$Etiqueta"
$imagenes = "https://raw.githubusercontent.com/$repo/$Etiqueta/img"

$archivos = foreach ($runtime in 'win-x64', 'win-arm64') {
    "HttpServer-$version-$runtime-setup.exe"
    "HttpServer-$version-$runtime-portable.exe"
    "httpserver-cli-$version-$runtime.exe"
}
$hashes = foreach ($archivo in $archivos) {
    $ruta = Join-Path $Dist $archivo
    if (-not (Test-Path $ruta)) { throw "Falta $archivo. ¿Coincide la etiqueta $Etiqueta con la versión de Directory.Build.props?" }
    '{0}  {1}' -f (Get-FileHash $ruta -Algorithm SHA256).Hash.ToLowerInvariant(), $archivo
}
$enlaces = $archivos | ForEach-Object { "[``$_``]($descargas/$_)" }

$changelog = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..\CHANGELOG.md'))
$cambios = [regex]::Match($changelog, "(?ms)^## \[$([regex]::Escape($version))\][^\n]*\n(.*?)(?=^## \[|\z)").Groups[1].Value
# Las imágenes del changelog usan rutas relativas, que no funcionan en la página del release.
$cambios = ($cambios -replace '(?s)<p align="center">.*?</p>', '').Trim()
if (-not $cambios) { throw "CHANGELOG.md no tiene una sección para la versión $version." }

$notas = @"
**HttpServer** comparte un archivo con otros equipos de tu red local en un par de clics: elige el archivo, inicia el servidor y descárgalo desde cualquier navegador, con ``wget``, ``curl`` o PowerShell, o escaneando un código QR con el móvil.

<p align="center">
  <img src="$imagenes/HttpServerPrincipal.png" alt="Ventana principal de HttpServer">
  <img src="$imagenes/HttpServerQr.png" alt="Código QR para descargar con el móvil">
</p>

## 📥 Descargas

| | x64 (la mayoría de los PC) | ARM |
|---|---|---|
| **Instalador** | $($enlaces[0]) | $($enlaces[3]) |
| **Portable** | $($enlaces[1]) | $($enlaces[4]) |
| **Línea de comandos** | $($enlaces[2]) | $($enlaces[5]) |

- **Instalador**: la opción recomendada. Crea el acceso en el menú Inicio y no necesita permisos de administrador.
- **Portable**: un único archivo que se ejecuta sin instalar nada.
- **Línea de comandos**: para usarlo desde la terminal, por ejemplo ``httpserver-cli-$version-win-x64.exe informe.pdf``.

Funciona en Windows 10 y 11. No hace falta instalar .NET: ya viene incluido.

## ✨ Novedades de la versión $version

$cambios

[Historial completo de cambios](https://github.com/$repo/blob/$Etiqueta/CHANGELOG.md)

## ⚠️ Antes de empezar

- Los archivos no están firmados, así que Windows SmartScreen puede mostrar un aviso la primera vez. Pulsa **Más información** → **Ejecutar de todas formas**.
- Si Windows pregunta por el acceso a la red, permítelo en **redes privadas**.
- El servidor no usa contraseña ni cifrado: úsalo solo en redes de confianza y detenlo al terminar.

<details>
<summary>Hashes SHA-256</summary>

``````text
$($hashes -join "`n")
``````

</details>
"@

[IO.File]::WriteAllText($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destino), ($notas -replace "`r`n", "`n"))
