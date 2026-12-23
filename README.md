<p align="center">
  <img src="Assets/logo.png" alt="HttpServer" width="128">
</p>

<h1 align="center">HttpServer</h1>

<p align="center">
  <a href="https://github.com/FranciscoFdez05/HttpSever/releases/latest"><img src="https://img.shields.io/github/v/release/FranciscoFdez05/HttpSever?label=versi%C3%B3n" alt="Última versión"></a>
  <a href="https://github.com/FranciscoFdez05/HttpSever/actions/workflows/build.yml"><img src="https://github.com/FranciscoFdez05/HttpSever/actions/workflows/build.yml/badge.svg" alt="CI"></a>
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 | 11">
  <a href="LICENSE.txt"><img src="https://img.shields.io/badge/License-MIT-blue" alt="License: MIT"></a>
</p>

HttpServer comparte un archivo con otros equipos de tu red local en un par de clics: eliges el archivo, pulsas «Iniciar servidor» y copias el comando de descarga (`wget`, `curl`, PowerShell…) o abres la URL en cualquier navegador. Es una aplicación de escritorio para Windows, sin configuración y con versión portable.

<p align="center">
  <img src="img/HttpServerPrincipal.png" alt="Ventana principal de HttpServer">
</p>

## ✨ Características

- 📂 **Selección de archivo** con diálogo o arrastrando el archivo a la ventana.
- 🚪 **Puerto configurable**, con aviso claro si está ocupado o reservado por Windows, o **automático**: busca uno libre a partir del `8888`.
- 🌐 **Elección de la IP** de este equipo (Ethernet, Wi-Fi, VPN…), con las direcciones de red local primero.
- 📋 **Comando de descarga listo para copiar** en varios formatos: `wget`, `curl`, PowerShell, `certutil` o solo la URL.
- ⏯️ **Descargas reanudables** (`Range` / `206 Partial Content`): `wget -c` y `curl -C -` continúan donde se cortaron.
- 🖥️ **Página web de descarga** al abrir `http://IP:puerto/` desde cualquier navegador (también en el móvil).
- 📱 **Código QR** para descargar el archivo con el móvil escaneándolo con la cámara.
- 📜 **Registro en tiempo real** con hora, nivel, peticiones, velocidad de transferencia y descargas interrumpidas; se puede copiar o guardar.
- 📊 **Barra de estado** con descargas completadas, datos enviados y conexiones activas.
- 💾 **Recuerda tus preferencias** (puerto, IP, herramienta y última carpeta).

## 🖥️ Requisitos

- Windows 10 u 11.
- Las descargas de Releases ya incluyen .NET. Para compilar hace falta el SDK de .NET 10.

## ⚙️ Instalación

Descarga la **v2.3.0** (o cualquier otra versión desde [Releases](https://github.com/FranciscoFdez05/HttpSever/releases)):

| | 64 bits | 32 bits | ARM |
|---|---|---|---|
| **Instalador** | [x64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-x64-setup.exe) | [x86](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-x86-setup.exe) | [ARM64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-arm64-setup.exe) |
| **Portable** | [x64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-x64-portable.exe) | [x86](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-x86-portable.exe) | [ARM64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/HttpServer-v2.3.0-win-arm64-portable.exe) |
| **Línea de comandos** | [x64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/httpserver-cli-v2.3.0-win-x64.exe) | [x86](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/httpserver-cli-v2.3.0-win-x86.exe) | [ARM64](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/httpserver-cli-v2.3.0-win-arm64.exe) |

La mayoría de los PC son de 64 bits. El instalador crea el acceso en el menú Inicio y no necesita permisos de administrador; el portable es un único archivo que funciona sin instalar nada. Los hashes están en [SHA256SUMS](https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.3.0/SHA256SUMS).

O ejecútalo desde el código:

```bash
git clone https://github.com/FranciscoFdez05/HttpSever.git
cd HttpSever
dotnet run --project HttpSever.csproj -c Release
```

Para generar todos los archivos del release en `dist/` (requiere [Inno Setup](https://jrsoftware.org/isdl.php)), ejecuta `.\build.ps1`.

## 📋 Uso

1. Pulsa **Examinar…** (o arrastra un archivo a la ventana) para elegir qué compartir.
2. Escribe el **puerto** (por defecto `8888`) o marca **Automático** para usar uno libre.
3. Pulsa **Iniciar servidor**.
4. Elige la **dirección** y la **herramienta** del equipo que va a descargar, y pulsa **Copiar**.
5. Pega el comando en el otro equipo. También puedes abrir `http://IP:puerto/` en un navegador; **Abrir** te la muestra en el tuyo.
6. Para descargarlo en el **móvil**, pulsa **QR**, escanea el código con la cámara y toca **Descargar archivo**. El móvil debe estar en la misma red.
7. Pulsa **Detener servidor** cuando termines. Las descargas en curso se cancelan.

Ejemplos de comandos generados:

```bash
wget -O 'informe.pdf' 'http://192.168.1.20:8888/informe.pdf'
curl -fL -o 'informe.pdf' 'http://192.168.1.20:8888/informe.pdf'
```

```powershell
Invoke-WebRequest -Uri 'http://192.168.1.20:8888/informe.pdf' -OutFile 'informe.pdf'
```

### Línea de comandos

```powershell
httpserver-cli informe.pdf                # usa el primer puerto libre desde el 8888
httpserver-cli informe.pdf --puerto 9000
```

Muestra las direcciones y los comandos de descarga. Pulsa **Ctrl+C** para detener el servidor.

> [!NOTE]
> La primera vez que inicies el servidor, Windows puede preguntar si permites el acceso a la red. Acepta en **redes privadas** para que otros equipos puedan conectarse.

> [!WARNING]
> El servidor no tiene autenticación ni cifrado: cualquier equipo de la red que conozca la URL puede descargar el archivo mientras esté activo. Úsalo solo en redes de confianza y detenlo al terminar.

## 🗂️ Estructura del proyecto

```
HttpSever/
├── Program.cs                 Punto de entrada y gestión global de errores
├── Core/                      Lógica independiente de la interfaz
│   ├── ServidorArchivos.cs    Servidor HTTP/1.1 (GET, HEAD, Range, ETag…)
│   ├── SolicitudHttp.cs       Lectura y validación de peticiones
│   ├── PaginaIndice.cs        Página web de descarga
│   ├── GeneradorComandos.cs   Comandos wget, curl, PowerShell, certutil
│   ├── UtilidadesRed.cs       Detección de IPs locales y formato de tamaños
│   ├── TiposMime.cs           Tipos de contenido por extensión
│   ├── Licencias.cs           Licencias incrustadas en el ejecutable
│   ├── Configuracion.cs       Preferencias en %AppData%\HttpServer
│   └── RegistroEventArgs.cs   Eventos de registro
├── Cli/                       Aplicación de línea de comandos (httpserver-cli)
├── UI/
│   ├── MainForm.cs            Ventana principal
│   ├── MainForm.Designer.cs
│   ├── QrForm.cs              Ventana con el código QR
│   ├── LicenciasForm.cs       Ventana con las licencias
│   ├── VistaQr.cs             Dibujo del código QR
│   └── Recursos.cs            Carga del logo incrustado
├── Assets/                    Logo (SVG fuente, PNG e ICO)
├── installer/HttpServer.iss   Instalador (Inno Setup)
├── build.ps1                  Genera los archivos del release en dist/
└── tools/                     Logo y notas del release
```

El servidor (`Core/ServidorArchivos`) no depende de WinForms: informa mediante el evento `Registro` y expone estadísticas que la interfaz consulta.

## 🤝 Contribuir

Las contribuciones son bienvenidas:

1. Haz un fork del repositorio.
2. Crea una rama (`git checkout -b feature/nueva-feature`).
3. Haz commit de tus cambios (`git commit -m 'Añadir nueva feature'`).
4. Sube la rama (`git push origin feature/nueva-feature`).
5. Abre un Pull Request.

## 📄 Licencia

Distribuido bajo la licencia incluida en [LICENSE.txt](LICENSE.txt). Las de los componentes que incluye están en [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

**Developed with ❤️ by [Francisco](https://github.com/FranciscoFdez05)**
