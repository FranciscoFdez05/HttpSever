<p align="center">
	<a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-238636?style=for-the-badge" alt="Español (idioma actual)" /></a>
	<a href="README.en.md"><img src="https://img.shields.io/badge/English-30363D?style=for-the-badge" alt="Read in English" /></a>
</p>

<p align="center">
	<img src="Assets/logo.svg" alt="Logo de HttpServer" width="140" />
</p>

<h1 align="center">HttpServer</h1>

<p align="center">
	<a href="https://github.com/FranciscoFdez05/HttpSever/releases/latest"><img src="https://img.shields.io/badge/versi%C3%B3n-2.5.0-3DDC97" alt="Versión 2.5.0" /></a>
	<a href="https://github.com/FranciscoFdez05/HttpSever/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/FranciscoFdez05/HttpSever/build.yml?branch=master&label=CI&logo=github" alt="Estado del CI" /></a>
	<a href="LICENSE.txt"><img src="https://img.shields.io/badge/licencia-MIT-blue" alt="Licencia MIT" /></a>
</p>

<p align="center">
	<img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 y 11" />
	<img src="https://img.shields.io/badge/arquitectura-x64%20%7C%20x86%20%7C%20ARM64-6E7681" alt="Arquitecturas x64, x86 y ARM64" />
	<img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10" />
</p>

HttpServer comparte archivos y carpetas con otros equipos de tu red local. Eliges qué compartir, inicias el servidor y copias el comando de descarga (`wget`, `curl`, PowerShell…) o abres la página en cualquier navegador. Es una aplicación de escritorio para Windows, con versión portable y de línea de comandos, para quien necesita pasar archivos entre equipos sin instalar nada en el otro.

<p align="center">
	<img src="Assets/preview.png" alt="Ventana principal de HttpServer" width="840" />
</p>

## ✨ Características ✨

- **Archivos y carpetas**, uno o varios a la vez: con el diálogo, arrastrándolos a la ventana o desde el botón derecho del Explorador.
- **Descarga de todo en un ZIP**, generado al vuelo y sin archivos temporales.
- **Comando listo para copiar** para `wget`, `curl`, PowerShell o `certutil`, o solo la URL.
- **Página web de descarga** para cualquier navegador, también el del móvil, con **código QR** para abrirla.
- **Clave opcional en el enlace**, para que solo descargue quien lo tenga completo.
- **Parada automática** al descargarlo todo o pasado un tiempo.
- **Recepción de archivos** desde el móvil u otro equipo, desactivada por defecto.
- **Descargas reanudables** (`Range` / `206 Partial Content`) de los archivos sueltos.
- **Hash SHA-256** para comprobar que la descarga ha llegado bien.
- **Puerto manual o automático**, con aviso si está ocupado o reservado por Windows.
- **Elección de la IP** de este equipo (Ethernet, Wi-Fi, VPN…), con las de red local primero.
- **Progreso y velocidad** de cada transferencia, y totales de descargas, datos enviados y conexiones.
- **Registro en tiempo real** con peticiones, velocidades y descargas interrumpidas; se puede copiar, guardar y limpiar.
- **Tema claro y oscuro**, el de Windows o el que elijas.
- **En español e inglés**, con aviso opcional de versiones nuevas y actualización desde la propia ventana. Recuerda tus preferencias.

## 🖥 Requisitos

| Para | Necesitas |
|---|---|
| Usarlo | Windows 10 u 11. Las descargas ya incluyen .NET |
| Descargar desde otro equipo | Un navegador, `wget`, `curl`, PowerShell o `certutil`, y estar en la misma red |
| Compilarlo | SDK de .NET 10 o posterior |
| Generar los instaladores | Además, [Inno Setup](https://jrsoftware.org/isdl.php) 6.3 o posterior |

## 📦 Guía de instalación ⚙

### Instalador

1. Abre la [última versión](https://github.com/FranciscoFdez05/HttpSever/releases/latest).
2. Descarga el archivo `setup` de tu arquitectura. La mayoría de los PC son x64.
3. Ejecútalo. No necesita permisos de administrador, crea el acceso en el menú Inicio y añade **Compartir con HttpServer** al botón derecho del Explorador; esto último se puede desmarcar.

| | 64 bits | 32 bits | ARM |
|---|---|---|---|
| **Instalador** | `win-x64-setup.exe` | `win-x86-setup.exe` | `win-arm64-setup.exe` |
| **Portable** | `win-x64-portable.exe` | `win-x86-portable.exe` | `win-arm64-portable.exe` |
| **Línea de comandos** | `win-x64.exe` | `win-x86.exe` | `win-arm64.exe` |

Los nombres completos empiezan por `HttpServer-X.Y.Z-` o, en la línea de comandos, por `httpserver-cli-X.Y.Z-`, donde `X.Y.Z` es la versión. El instalador x86 solo funciona en Windows de 32 bits.

### Portable y línea de comandos

Son un único archivo que se ejecuta sin instalar nada. Descárgalo de la misma página y ábrelo.

### Verificar la descarga

Compara el hash del archivo con el que aparece en `SHA256SUMS`, en la misma página:

```powershell
Get-FileHash .\HttpServer-X.Y.Z-win-x64-setup.exe
```

### Desde el código

```bash
git clone https://github.com/FranciscoFdez05/HttpSever.git
cd HttpSever
dotnet run --project HttpSever.csproj -c Release
```

Para generar en `dist/` los instaladores, los portables y la línea de comandos, ejecuta en PowerShell:

```powershell
.\build.ps1
```

## 📋 Guía de uso 🕹

### Compartir archivos

1. Pulsa **Examinar** para elegir archivos o una carpeta, o arrástralos a la ventana. Con el instalador también puedes usar **Compartir con HttpServer** en el botón derecho del Explorador; en Windows 11 está en «Mostrar más opciones».
2. Escribe el **Puerto** o marca **Automático** para usar uno libre.
3. Si quieres, marca **Clave en el enlace** y elige cuándo se detiene el servidor.
4. Pulsa **Iniciar servidor**. La primera vez, Windows puede preguntar si permites el acceso a la red: acéptalo en **redes privadas**.
5. Elige la **Dirección** y la **Herramienta** del equipo que va a descargar, y pulsa **Copiar**.
6. Pega el comando en el otro equipo o abre la página en su navegador. **Abrir** te la muestra en el tuyo.
7. Para el móvil, pulsa **QR** y escanea el código con la cámara. Debe estar en la misma red.
8. Pulsa **Detener servidor** cuando termines. Las descargas en curso se cancelan.

Ejemplos de comandos generados:

```bash
wget -O 'informe.pdf' 'http://192.168.1.20:8888/informe.pdf'
curl -fL -o 'informe.pdf' 'http://192.168.1.20:8888/informe.pdf'
```

```powershell
Invoke-WebRequest -Uri 'http://192.168.1.20:8888/informe.pdf' -OutFile 'informe.pdf'
```

<p align="center">
	<img src="Assets/web.png" alt="Página web de descarga de HttpServer" width="420" />
</p>

### Recibir archivos

Marca **Guardar archivos en** antes de iniciar el servidor. La página mostrará un botón para enviar archivos a este equipo. También se pueden mandar desde una terminal; la dirección debe acabar en `/`:

```bash
curl -T foto.jpg 'http://192.168.1.20:8888/k7m2xw9qhd4r/'
```

Nunca se sobrescribe un archivo: si el nombre ya existe, se le añade un número. Al activar la recepción se marca también la clave.

### Seguir las transferencias

La pestaña **Transferencias** muestra el equipo, el progreso y la velocidad de cada una: `↑` es una descarga desde este equipo y `↓`, un archivo que estás recibiendo.

<p align="center">
	<img src="Assets/transfers.png" alt="Pestaña Transferencias de HttpServer con dos descargas y un envío en curso" width="840" />
</p>

### Ajustes

| Ajuste | Por defecto | Qué hace |
|---|---|---|
| Puerto | `8888` | Puerto en el que escucha, de 1 a 65535 |
| Automático | Desactivado | Busca un puerto libre a partir del 8888 |
| Clave en el enlace | Desactivado | Añade a la dirección una clave aleatoria, distinta en cada inicio |
| Detener al descargarlo todo | Desactivado | Para al descargarse el ZIP o todos los archivos |
| Límite de tiempo | Sin límite | Para a los 5, 15 o 30 minutos, 1 hora o 4 horas; las descargas en curso terminan |
| Guardar archivos en | Desactivado | Permite recibir archivos, en `Downloads\HttpServer` de tu usuario si no eliges otra carpeta |
| Dirección | La de red local más probable | IP que aparece en el comando y en el QR |
| Herramienta | `wget` | Formato del comando |
| Opciones › Tema | El de Windows | Claro u oscuro. También se cambia con el botón de arriba a la derecha |
| Opciones › Idioma | El de Windows | Español o inglés. La página web usa el del navegador de quien la visita |
| Opciones › Avisar si hay una versión nueva | Activado | Consulta GitHub al abrir. Para actualizar, pulsa el enlace de la barra de estado; no se descarga nada hasta que lo confirmas |

Se recuerdan entre ejecuciones, salvo la recepción de archivos, que siempre empieza desactivada.

### Línea de comandos

En los ejemplos, `httpserver-cli` es el archivo descargado con el nombre acortado.

```powershell
httpserver-cli informe.pdf                  # usa el primer puerto libre desde el 8888
httpserver-cli informe.pdf fotos --clave    # varios elementos, con clave en el enlace
httpserver-cli fotos --una-vez --tiempo 30  # se detiene al descargarlo todo o a los 30 minutos
httpserver-cli --recibir C:\Recibidos --clave
```

Muestra las direcciones, los comandos de descarga y el progreso. Con `--help` se ven todas las opciones. Pulsa **Ctrl+C** para detener el servidor.

### Limitaciones

> [!WARNING]
> La conexión no va cifrada, y sin la clave cualquier equipo de la red que conozca la dirección puede descargar lo que compartas. Úsalo solo en redes de confianza y detenlo al terminar.

- Solo usa IPv4.
- El ZIP no se puede reanudar si se corta; los archivos sueltos, sí.
- No se comparten los archivos ocultos o de sistema que haya dentro de las carpetas, ni los enlaces simbólicos.
- Se pueden recibir archivos de hasta 4 GB; en la línea de comandos se cambia con `--max-mb`.

### Problemas frecuentes

| Problema | Solución |
|---|---|
| El otro equipo no conecta | Permite HttpServer en el Firewall de Windows y comprueba que la **Dirección** elegida es la de la red que comparten |
| El puerto está en uso o reservado | Elige otro o marca **Automático** |
| La página responde «No encontrado» | Falta la clave: abre el enlace completo. Cambia cada vez que se inicia el servidor |
| El QR no abre nada en el móvil | Elige una dirección que no sea `127.0.0.1` y conecta el móvil a la misma red |
| La descarga se ha cortado | Reanúdala con `wget -c` o `curl -C -`. Se cortan solas tras 2 minutos sin actividad |

### Documentación

- [Documentación completa](DOCUMENTACION.md)
- [Historial de cambios](CHANGELOG.md)

## 🤝 Contribuciones 🤝

1. Haz un fork del repositorio.
2. Crea una rama: `git checkout -b feature/nueva-feature`.
3. Haz tus cambios y comprueba que pasan las pruebas:

   ```bash
   dotnet test tests/HttpServer.Tests.csproj
   ```

4. Haz commit (`git commit -m "Añadir nueva feature"`) y sube la rama (`git push origin feature/nueva-feature`).
5. Abre un Pull Request. El CI repite las pruebas y genera todos los archivos.

Para publicar una versión se actualizan el número en `Directory.Build.props` y el `CHANGELOG.md`, y se sube la etiqueta `vX.Y.Z`. El CI crea el release en borrador y se publica a mano. Los detalles están en la [documentación](DOCUMENTACION.md#publicar-una-versión).

## 📜 Licencia

HttpServer se distribuye bajo la [licencia MIT](LICENSE.txt). Las licencias de los componentes que incluye (.NET y QRCoder) están en [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

<p align="center">Developed with ❤ by <a href="https://github.com/FranciscoFdez05">Francisco</a></p>
