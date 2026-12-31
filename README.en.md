<p align="center">
	<a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-30363D?style=for-the-badge" alt="Leer en español" /></a>
	<a href="README.en.md"><img src="https://img.shields.io/badge/English-238636?style=for-the-badge" alt="English (current language)" /></a>
</p>

<p align="center">
	<img src="Assets/logo.svg" alt="HttpServer logo" width="140" />
</p>

<h1 align="center">HttpServer</h1>

<p align="center">
	<a href="https://github.com/FranciscoFdez05/HttpSever/releases/latest"><img src="https://img.shields.io/badge/version-2.5.0-3DDC97" alt="Version 2.5.0" /></a>
	<a href="https://github.com/FranciscoFdez05/HttpSever/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/FranciscoFdez05/HttpSever/build.yml?branch=master&label=CI&logo=github" alt="CI status" /></a>
	<a href="LICENSE.txt"><img src="https://img.shields.io/badge/license-MIT-blue" alt="MIT license" /></a>
</p>

<p align="center">
	<img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 and 11" />
	<img src="https://img.shields.io/badge/architecture-x64%20%7C%20x86%20%7C%20ARM64-6E7681" alt="x64, x86 and ARM64 architectures" />
	<img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10" />
</p>

HttpServer shares files and folders with other computers on your local network. Choose what to share, start the server, and copy the download command (`wget`, `curl`, PowerShell…) or open the page in any browser. It is a Windows desktop app, with portable and command-line versions, for anyone who needs to move files between computers without installing anything on the other one.

<p align="center">
	<img src="Assets/preview.en.png" alt="HttpServer main window" width="840" />
</p>

## ✨ Features ✨

- **Files and folders**, one or several at once: from the dialog, by dragging them to the window, or from the File Explorer right-click menu.
- **Download everything as a ZIP**, built on the fly with no temporary files.
- **Ready-to-copy command** for `wget`, `curl`, PowerShell or `certutil`, or just the URL.
- **Download web page** for any browser, phones included, with a **QR code** to open it.
- **Optional key in the link**, so only people with the full link can download.
- **Automatic stop** once everything has been downloaded or after a set time.
- **Receive files** from a phone or another computer, off by default.
- **Resumable downloads** (`Range` / `206 Partial Content`) for individual files.
- **SHA-256 hash** to check that a download arrived intact.
- **Manual or automatic port**, with a warning if it is in use or reserved by Windows.
- **Choice of this computer's IP** (Ethernet, Wi-Fi, VPN…), local network addresses first.
- **Progress and speed** of every transfer, plus totals for downloads, data sent and connections.
- **Live log** with requests, speeds and interrupted downloads; you can copy, save and clear it.
- **Light and dark theme**, the Windows one or the one you choose.
- **In Spanish and English**, with optional notice of new versions and updates from the window itself. It remembers your preferences.

## 🖥 Requirements

| To | You need |
|---|---|
| Use it | Windows 10 or 11. The downloads already include .NET |
| Download from another computer | A browser, `wget`, `curl`, PowerShell or `certutil`, on the same network |
| Build it | .NET 10 SDK or later |
| Build the installers | Also [Inno Setup](https://jrsoftware.org/isdl.php) 6.3 or later |

## 📦 Installation guide ⚙

### Installer

1. Open the [latest release](https://github.com/FranciscoFdez05/HttpSever/releases/latest).
2. Download the `setup` file for your architecture. Most PCs are x64.
3. Run it. It needs no administrator rights, creates the Start menu shortcut and adds **Share with HttpServer** to the File Explorer right-click menu; you can untick the latter.

| | 64-bit | 32-bit | ARM |
|---|---|---|---|
| **Installer** | `win-x64-setup.exe` | `win-x86-setup.exe` | `win-arm64-setup.exe` |
| **Portable** | `win-x64-portable.exe` | `win-x86-portable.exe` | `win-arm64-portable.exe` |
| **Command line** | `win-x64.exe` | `win-x86.exe` | `win-arm64.exe` |

Full names start with `HttpServer-X.Y.Z-` or, for the command line, `httpserver-cli-X.Y.Z-`, where `X.Y.Z` is the version. The x86 installer only works on 32-bit Windows.

### Portable and command line

Each one is a single file that runs without installing anything. Download it from the same page and open it.

### Verify the download

Compare the file's hash with the one listed in `SHA256SUMS`, on the same page:

```powershell
Get-FileHash .\HttpServer-X.Y.Z-win-x64-setup.exe
```

### From source

```bash
git clone https://github.com/FranciscoFdez05/HttpSever.git
cd HttpSever
dotnet run --project HttpSever.csproj -c Release
```

To build the installers, portables and command-line versions into `dist/`, run this in PowerShell:

```powershell
.\build.ps1
```

## 📋 User guide 🕹

### Share files

1. Click **Browse** to choose files or a folder, or drag them to the window. With the installer you can also use **Share with HttpServer** in the File Explorer right-click menu; on Windows 11 it is under "Show more options".
2. Type the **Port** or check **Automatic** to use a free one.
3. If you like, check **Key in the link** and choose when the server stops.
4. Click **Start server**. The first time, Windows may ask whether to allow network access: accept it for **private networks**.
5. Choose the **Address** and the **Tool** for the computer that will download, and click **Copy**.
6. Paste the command on the other computer or open the page in its browser. **Open** shows it in yours.
7. For a phone, click **QR** and scan the code with the camera. It must be on the same network.
8. Click **Stop server** when you are done. Downloads in progress are cancelled.

Examples of generated commands:

```bash
wget -O 'report.pdf' 'http://192.168.1.20:8888/report.pdf'
curl -fL -o 'report.pdf' 'http://192.168.1.20:8888/report.pdf'
```

```powershell
Invoke-WebRequest -Uri 'http://192.168.1.20:8888/report.pdf' -OutFile 'report.pdf'
```

<p align="center">
	<img src="Assets/web.en.png" alt="HttpServer download web page" width="420" />
</p>

### Receive files

Check **Save files to** before starting the server. The page will show a button to send files to this computer. They can also be sent from a terminal; the address must end in `/`:

```bash
curl -T photo.jpg 'http://192.168.1.20:8888/k7m2xw9qhd4r/'
```

Files are never overwritten: if the name already exists, a number is added. Turning this on also checks the key option.

### Follow the transfers

The **Transfers** tab shows the computer, progress and speed of each one: `↑` is a download from this computer and `↓` is a file you are receiving.

<p align="center">
	<img src="Assets/transfers.en.png" alt="HttpServer Transfers tab with two downloads and one upload in progress" width="840" />
</p>

### Settings

| Setting | Default | What it does |
|---|---|---|
| Port | `8888` | Port the server listens on, from 1 to 65535 |
| Automatic | Off | Finds a free port starting at 8888 |
| Key in the link | Off | Adds a random key to the address, different on every start |
| Stop once downloaded | Off | Stops once the ZIP or every file has been downloaded |
| Time limit | No limit | Stops after 5, 15 or 30 minutes, 1 hour or 4 hours; downloads in progress finish |
| Save files to | Off | Allows receiving files, into `Downloads\HttpServer` in your user folder unless you choose another one |
| Address | Most likely local network one | IP shown in the command and the QR code |
| Tool | `wget` | Command format |
| Options › Theme | Same as Windows | Light or dark. You can also switch it with the button at the top right |
| Options › Language | Same as Windows | Spanish or English. The web page uses the visitor's browser language |
| Options › Tell me about new versions | On | Checks GitHub on startup. To update, click the link in the status bar; nothing is downloaded until you confirm |

They are remembered between runs, except for receiving files, which always starts off.

### Command line

In the examples, `httpserver-cli` is the downloaded file with its name shortened.

```powershell
httpserver-cli report.pdf                # uses the first free port from 8888
httpserver-cli report.pdf photos --key   # several items, with a key in the link
httpserver-cli photos --once --time 30   # stops once everything is downloaded or after 30 minutes
httpserver-cli --receive C:\Received --key
```

It shows the addresses, the download commands and the progress. Use `--help` to see every option. Press **Ctrl+C** to stop the server.

### Limitations

> [!WARNING]
> The connection is not encrypted, and without the key any computer on the network that knows the address can download what you share. Use it only on networks you trust and stop it when you are done.

- It only uses IPv4.
- The ZIP cannot be resumed if it is cut off; individual files can.
- Hidden or system files inside folders are not shared, and neither are symbolic links.
- Received files can be up to 4 GB each; on the command line, change this with `--max-mb`.

### Common problems

| Problem | Solution |
|---|---|
| The other computer cannot connect | Allow HttpServer in Windows Firewall and check that the chosen **Address** belongs to the network they share |
| The port is in use or reserved | Choose another one or check **Automatic** |
| The page says "Not found" | The key is missing: open the full link. It changes every time the server starts |
| The QR code opens nothing on the phone | Choose an address other than `127.0.0.1` and connect the phone to the same network |
| The download was cut off | Resume it with `wget -c` or `curl -C -`. Downloads are dropped after 2 minutes without activity |

### Documentation

- [Full documentation](DOCUMENTATION.en.md)
- [Changelog](CHANGELOG.md)

## 🤝 Contributing 🤝

1. Fork the repository.
2. Create a branch: `git checkout -b feature/new-feature`.
3. Make your changes and check that the tests pass:

   ```bash
   dotnet test tests/HttpServer.Tests.csproj
   ```

4. Commit (`git commit -m "Add new feature"`) and push the branch (`git push origin feature/new-feature`).
5. Open a Pull Request. The CI runs the tests again and builds every file.

To publish a version, update the number in `Directory.Build.props` and `CHANGELOG.md`, and push the `vX.Y.Z` tag. The CI creates a draft release, which is published by hand. See the [documentation](DOCUMENTATION.en.md#publishing-a-version) for details.

## 📜 License

HttpServer is distributed under the [MIT license](LICENSE.txt). The licenses of the bundled components (.NET and QRCoder) are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

<p align="center">Developed with ❤ by <a href="https://github.com/FranciscoFdez05">Francisco</a></p>
