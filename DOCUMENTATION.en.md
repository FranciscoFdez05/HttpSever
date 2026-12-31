# HttpServer documentation

[Leer en español](DOCUMENTACION.md) · [Back to the README](README.en.md)

Covers how HttpServer 2.5.0 is built, how to configure it, and how to build, test and publish it. To install and use it, start with the [README](README.en.md).

- [Architecture](#architecture)
- [How it works](#how-it-works)
- [HTTP protocol](#http-protocol)
- [Configuration](#configuration)
- [Command line](#command-line)
- [Security](#security)
- [Building](#building)
- [Tests](#tests)
- [Publishing a version](#publishing-a-version)

## Architecture

There are three .NET 10 projects that share the code in `Core/`:

| Project | Target | What it is |
|---|---|---|
| `HttpSever.csproj` | `net10.0-windows` | Desktop app (Windows Forms). Produces `HttpServer.exe` |
| `Cli/HttpServer.Cli.csproj` | `net10.0` | Command line. Produces `httpserver-cli.exe` |
| `tests/HttpServer.Tests.csproj` | `net10.0` | xUnit tests |

The command line and the tests compile the `Core/` files directly, with no library in between. `HttpSever.sln` only includes the desktop app. The app's only dependency is [QRCoder](https://github.com/Shane32/QRCoder), used by the desktop version.

`Core/` does not depend on Windows Forms. `ServidorArchivos` reports through events (`Registro`, `Fallo` and `ParadaAutomatica`), raised from background threads, and exposes statistics that the interface polls.

### Folder structure

```
HttpSever/
├── Program.cs                          Entry point and global error handling
├── Core/                               Logic independent of the interface
│   ├── ServidorArchivos.cs             HTTP/1.1 server: connections, routes and files
│   ├── ServidorArchivos.Zip.cs         ZIP and hash list
│   ├── ServidorArchivos.Recepcion.cs   Receiving files
│   ├── OpcionesServidor.cs             What is shared and how; generates the key
│   ├── ContenidoCompartido.cs          Shared files and folders
│   ├── SolicitudHttp.cs                Request parsing and validation
│   ├── PaginaIndice.cs                 Web page
│   ├── FlujoTrozos.cs                  Responses of unknown size (chunked)
│   ├── CalculadoraHash.cs              SHA-256 hashes, cached
│   ├── RegistroDescargas.cs            Knows when a computer has a complete file
│   ├── Transferencia.cs                Progress and speed of a transfer
│   ├── RegistroEventArgs.cs            Log entries
│   ├── GeneradorComandos.cs            URLs and wget, curl, PowerShell and certutil commands
│   ├── UtilidadesRed.cs                Local IPs, free ports and size formatting
│   ├── TiposMime.cs                    Content type by extension
│   ├── Configuracion.cs                Saved preferences
│   ├── Textos.cs                       Spanish and English texts
│   ├── Actualizaciones.cs              Checks for and downloads new versions
│   └── Licencias.cs                    Licenses embedded in the executable
├── UI/                                 Desktop interface
│   ├── MainForm.cs                     Main window
│   ├── MainForm.Designer.cs            Window controls
│   ├── MainForm.Idioma.cs              Texts, options menu and version notice
│   ├── MainForm.Tema.cs                Light and dark theme button and menu
│   ├── Actualizador.cs                 Installs the new version over the current one
│   ├── ListaTransferencias.cs          Table of transfers in progress
│   ├── SeleccionMultiple.cs            Gathers what was selected in File Explorer
│   ├── QrForm.cs, VistaQr.cs           QR code window and drawing
│   ├── LicenciasForm.cs                Licenses window
│   ├── CampoPuerto.cs                  Port text field
│   ├── Recursos.cs                     Embedded icon
│   ├── ListaDesplegable.cs             Option list of the drop-downs
│   ├── Controles.cs, DibujanteMenus.cs Buttons, fields, tabs and menus in the theme colors
│   └── Tema.cs                         Colors of the light and dark themes
├── Cli/Program.cs                      Command-line app
├── tests/                              Automated tests
├── Assets/                             Logo (SVG, PNG and ICO) and documentation screenshots
├── img/                                Screenshots used by the CHANGELOG
├── installer/HttpServer.iss            Installer (Inno Setup)
├── tools/GenerarLogo.ps1               Generates logo.png and logo.ico
├── tools/NotasRelease.ps1              Extracts a version's notes from the CHANGELOG
├── Directory.Build.props               Version and shared metadata
├── build.ps1                           Builds the release files into dist/
└── .github/workflows/build.yml         CI
```

## How it works

### Shared content

`ContenidoCompartido` keeps the chosen paths. Folders are read on every request, so the page always reflects what is on disk. If two items have the same name, a number is added to the second one.

Inside folders, hidden or system items and symbolic links are left out. Paths with `..`, device names or other forms that Windows would interpret differently are rejected.

### Connections

The server listens on every IPv4 interface and handles one request per connection (`Connection: close`).

| Limit | Value |
|---|---|
| Simultaneous connections | 128; further ones are rejected |
| Header size | 16 KB |
| Time to send the request | 15 seconds |
| Transfer without activity | 2 minutes |
| Files listed on the page | 1000; the ZIP includes all of them |

### Port

With **Automatic**, and on the command line when no port is given, 100 ports are tried from 8888 and the first free one is used. If there is none, Windows assigns one. In the desktop app, if another program takes the port right before starting, it tries up to 5 times.

### Addresses

The list shows private IPs (RFC 1918) on interfaces with a gateway first, then the other private ones, then the rest. `127.0.0.1` is always last. `169.254.*` addresses and those of disconnected or tunnel interfaces are not shown.

### ZIP

It is built while it is being sent, with no temporary files and no compression: on a local network, sending the data takes less time than compressing it. Since the size is not known in advance, it shows no percentage and cannot be resumed. If a file is locked, it is skipped and the log says so.

The ZIP is named after the shared item or, if there are several, `HttpServer.zip`.

### Hashes

On start, SHA-256 hashes are computed and shown in the log if there are 20 files or fewer, adding up to 2 GB at most. Otherwise they are computed when someone asks for them on the page. They are remembered as long as the file does not change.

### Automatic stop

- **Once downloaded:** when the ZIP or every single file has been completed. A download made in parts counts if the same computer has received the whole file.
- **By time:** once the chosen limit is reached.

In both cases the port is closed and transfers in progress are allowed to finish. **Stop server**, on the other hand, cancels them.

### Receiving files

Files are written under a temporary name (`.httpserver-*.tmp`) and renamed when complete, so a partial file never has the final name. Also:

- Nothing is overwritten: `photo.jpg` becomes `photo (2).jpg`.
- Folders are removed from the received name, invalid characters are replaced with `_`, and it is cut to 200 characters.
- Free space is checked before starting, except on network folders.
- Files are marked as coming from another computer, so Windows warns before running them. This is not possible on FAT32 or exFAT drives.

### File Explorer menu

The installer registers **Share with HttpServer** for files and folders. File Explorer opens one process per selected item; the first one waits a few seconds and gathers the rest in its window.

### Language

The app uses the Windows language: Spanish if it is Spanish, Catalan, Galician or Basque, and English otherwise. The web page follows the visitor's `Accept-Language` header.

### Updates

When the desktop app opens, it checks the latest release with the GitHub API. If it is newer, the status bar shows a link to update. Nothing is downloaded until you confirm. The command line does not make this check.

The file is downloaded from the release to a temporary folder and used only if its size and SHA-256 hash match the ones GitHub publishes. The window then closes, and the server with it, and the update is installed:

- **Installed**: the installer runs with `/SILENT` and `/REINICIAR=1`, which opens the app again. If it was installed for all users, Windows asks for administrator permission.
- **Portable**: the downloaded version is opened with `--reemplazar <path> <process>`; it waits for the previous one to exit, takes its place and opens from there. The file keeps its name, even if it includes the previous version number.

If the file is missing from the release or the portable's folder is not writable, the link opens the release page. For a version to be able to update to the next one, the release file names, `/REINICIAR` and `--reemplazar` must not change.

## HTTP protocol

If there is a key, every path is preceded by `/{key}`.

| Request | Response |
|---|---|
| `GET /` | HTML page with the files |
| `GET /?zip` | Everything in a ZIP |
| `GET /?sha256` | Hashes, in `sha256sum` format |
| `GET /{path}` | One file |
| `PUT /{name}` | Receives a file, if receiving is turned on |

`HEAD` works on the same paths as `GET`. Files support `Range` with a single range and `If-Range`, and carry `ETag` and `Last-Modified`.

| Code | When |
|---|---|
| `200` / `206` | Full or partial response |
| `201` | File received; the body is the name it was saved under |
| `301` | The trailing slash after the key is missing |
| `400` | Invalid request or file name |
| `404` | Does not exist, or the key is missing |
| `405` | Method not allowed |
| `411` | Upload without `Content-Length` |
| `413` | Larger than the maximum size |
| `416` | Range outside the file |
| `500` | The file could not be read or saved |
| `507` | Not enough disk space |

Examples:

```bash
# Resume a download
curl -C - -O 'http://192.168.1.20:8888/report.pdf'

# Check the hashes of what you downloaded, from the folder that contains it
curl -s 'http://192.168.1.20:8888/?sha256' | sha256sum -c

# Send a file
curl -T photo.jpg 'http://192.168.1.20:8888/k7m2xw9qhd4r/'
```

## Configuration

The desktop app saves the preferences on exit to `%AppData%\HttpServer\configuracion.json`. If the file does not exist or cannot be read, the defaults are used. The command line does not use it.

| Key | Default | Content |
|---|---|---|
| `Formato` | `1` | File version; do not change it |
| `Puerto` | `8888` | Port typed by hand; kept even when the automatic one is used |
| `PuertoAutomatico` | `false` | Find a free port |
| `TipoComando` | `0` | `0` wget, `1` curl, `2` PowerShell, `3` certutil, `4` URL only |
| `UltimaDireccion` | `null` | Chosen IP |
| `UltimaCarpeta` | `null` | Folder the dialog opens in |
| `UsarClave` | `false` | Key in the link |
| `DetenerTrasDescarga` | `false` | Stop once downloaded |
| `LimiteMinutos` | `0` | `0` (no limit), `5`, `15`, `30`, `60` or `240` |
| `CarpetaRecepcion` | `null` | Folder for received files; if not set, the user's `Downloads\HttpServer` |
| `Idioma` | `null` | `"es"`, `"en"` or `null` to use the Windows one |
| `Tema` | `null` | `"claro"` (light), `"oscuro"` (dark) or `null` to use the Windows one |
| `BuscarActualizaciones` | `true` | Tell about new versions |

Whether receiving is turned on is not saved: it has to be checked every time.

The log keeps about 5000 lines at most; when it reaches that limit, the oldest 1000 are removed.

## Command line

```
httpserver-cli <file or folder>... [options]
httpserver-cli --receive <folder> [options]
```

| Option | In Spanish | What it does |
|---|---|---|
| `-p`, `--port <n>` | `--puerto` | Port, from 1 to 65535. By default, the first free one from 8888 |
| `-c`, `--key` | `--clave` | Adds a random key to the link |
| `-u`, `--once` | `--una-vez` | Stops once everything has been downloaded |
| `-t`, `--time <min>` | `--tiempo` | Stops after that many minutes, from 1 to 10080 (7 days) |
| `-r`, `--receive <folder>` | `--recibir` | Allows receiving files into that folder |
| `--max-mb <n>` | `--max-mb` | Maximum size of each received file, in MB. 4096 by default |
| `--language <es\|en>` | `--idioma` | Language of the messages. By default, the system one |
| `-h`, `--help` | `--help` | Shows the help |
| `-v`, `--version` | `--version` | Shows the version |
| `--licenses` | `--licencias` | Shows the license and those of the bundled components |

Both the Spanish and the English names always work, whatever the language.

| Exit code | Meaning |
|---|---|
| `0` | Success, also when stopped with Ctrl+C |
| `1` | Error: the file does not exist, the port could not be opened… |
| `2` | Wrong options |

## Security

- **The connection is not encrypted.** Anyone able to capture the network traffic can see the files and the key.
- **Key:** 12 random characters, different on every start. Without it, every path returns `404`. The log does not store the path of failed attempts, in case it was the key with a typo.
- **Without a key**, any computer on the network can download and, if receiving is turned on, send files.
- The web page loads nothing external (`Content-Security-Policy`) and does not reveal its address to other sites (`Referrer-Policy: no-referrer`).
- Line breaks and other control characters in requests do not reach the log.
- The port is closed when the window closes, when Windows shuts down and on an unexpected error.

## Building

You need the .NET 10 SDK or later.

```bash
dotnet build HttpSever.csproj -c Release
dotnet run --project Cli/HttpServer.Cli.csproj -- report.pdf
```

To build every release file you also need [Inno Setup](https://jrsoftware.org/isdl.php) 6.3 or later. In PowerShell:

```powershell
.\build.ps1
```

> [!WARNING]
> `build.ps1` deletes the `dist/` folder before starting.

It builds these for `win-x64`, `win-x86` and `win-arm64`, with .NET included:

| File | Content |
|---|---|
| `HttpServer-X.Y.Z-<runtime>-setup.exe` | Installer |
| `HttpServer-X.Y.Z-<runtime>-portable.exe` | Portable |
| `httpserver-cli-X.Y.Z-<runtime>.exe` | Command line |
| `SHA256SUMS` | Hashes of the above |

| Parameter | What for |
|---|---|
| `-Iscc <path>` | Say where `ISCC.exe` is, if it is not found automatically |
| `-Huella <thumbprint>` | Sign the executables and installers with a code signing certificate from the Windows store |

Without `-Huella`, the files are left unsigned. This is what the CI does.

If you change the logo, `tools/GenerarLogo.ps1` generates `logo.png` and `logo.ico` again. The geometry is written in the script itself and must match `logo.svg`.

## Tests

```bash
dotnet test tests/HttpServer.Tests.csproj
```

They start the server on free ports of this computer, with temporary folders that are deleted at the end.

| File | What it checks |
|---|---|
| `DescargaTests.cs` | Downloads, ranges, folders, ZIP, hashes, page language and invalid requests |
| `ProteccionTests.cs` | Key, automatic stop and receiving files |
| `UtilidadesTests.cs` | Version comparison, update downloads, downloaded ranges, keys and commands |

## Publishing a version

1. Update `Version` in `Directory.Build.props`.
2. Add a `## [X.Y.Z] - YYYY-MM-DD` section to `CHANGELOG.md`. Its content will be the release description; `tools/NotasRelease.ps1` adds the installation notes.
3. Update the version badge in `README.md` and `README.en.md`, and the version mentioned in this documentation in both languages.
4. Push the changes to `master` and then the tag:

   ```bash
   git tag vX.Y.Z
   git push origin vX.Y.Z
   ```

5. The CI runs the tests, runs `build.ps1` and creates a draft release. It fails if the tag does not match the version or if the CHANGELOG section is missing.
6. Review the draft on GitHub and publish it.

The CI also runs, without creating the release, on every change to `master`, on every Pull Request and by hand. The files it builds are kept as an artifact of the run.
