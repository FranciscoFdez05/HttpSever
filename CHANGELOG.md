# Changelog

Todos los cambios relevantes de HttpServer se documentan en este archivo.

## [v2.3.0] - 2026-12-23

### Cambiado
- Los nombres de los archivos llevan una «v» delante de la versión: por ejemplo, `HttpServer-v2.3.0-win-x64-setup.exe` en lugar de `HttpServer-2.3.0-win-x64-setup.exe`. También la muestran el título de la ventana y `httpserver-cli --version`.
- El editor que aparece en las propiedades de los archivos y en «Aplicaciones instaladas» de Windows pasa a ser FranciscoFdez05 en lugar de Francisco. Desde ahí también se llega a la página para informar de problemas y a la de nuevas versiones.
- Los hashes para verificar las descargas se publican en el archivo `SHA256SUMS`, en lugar de en la descripción de la versión.

### Añadido
- Versiones para Windows de 32 bits (x86), que antes no tenía ninguna: instalador (`HttpServer-v2.3.0-win-x86-setup.exe`), portable (`HttpServer-v2.3.0-win-x86-portable.exe`) y línea de comandos (`httpserver-cli-v2.3.0-win-x86.exe`). El instalador x86 solo funciona en Windows de 32 bits; en los de 64 bits hay que usar el x64 o el ARM.
- Enlace «Licencias» en la barra de estado: muestra la licencia de HttpServer y las de los componentes que incluye (.NET y QRCoder). En la línea de comandos se ven con `httpserver-cli --licencias`, y el instalador las copia junto al programa en `THIRD-PARTY-NOTICES.txt`.

## [v2.2.0] - 2026-12-23

### Añadido
- Versión de línea de comandos (`httpserver-cli`): comparte un archivo desde la terminal, elige un puerto libre y muestra las direcciones y los comandos de descarga.
- Instalador, portable y línea de comandos nativos para Windows en ARM (`win-arm64`).

## [v2.1.0] - 2026-12-23

<p align="center">
  <img src="img/HttpServerPrincipal.png" alt="Ventana principal de HttpServer">
  <img src="img/HttpServerQr.png" alt="Ventana con el código QR para descargar con el móvil">
</p>

### Cambiado
- El puerto por defecto pasa a ser el 8888 en lugar del 8080. Si las preferencias guardadas tenían el 8080, se cambian una sola vez.
- Interfaz clara con controles nativos de Windows, en línea con HashVerifier y MediaGrab: sin cabecera oscura y con el registro sobre fondo blanco.
- El puerto se escribe en un campo de texto que solo admite números, sin las flechas que tapaban el valor.

### Añadido
- Casilla «Automático» junto al puerto: comprueba qué puertos están ocupados, empezando por el 8888, y usa el primero libre. El puerto escrito a mano se conserva.
- Botón «QR»: muestra un código QR para abrir la página de descarga con la cámara del móvil.
- Versión portable (`HttpServer-2.1.0-win-x64-portable.exe`): un único archivo que funciona sin instalar nada, tampoco .NET.
- Instalador (`HttpServer-2.1.0-win-x64-setup.exe`): incluye .NET, no necesita permisos de administrador y crea el acceso en el menú Inicio.
- Las descargas sin actividad durante 2 minutos se cortan (se pueden reanudar) y se limita a 128 el número de conexiones simultáneas.
- Si el servidor deja de poder aceptar conexiones, se detiene, cierra el puerto y lo indica en el registro.

### Corregido
- El puerto se cierra siempre al cerrar la ventana, al apagar Windows y ante un error inesperado, aunque haya descargas en curso.
- Un inicio fallido ya no puede dejar el puerto abierto.
- Cerrar la ventana mientras el servidor se está deteniendo, o con un error al detenerlo, ya no la deja bloqueada.
- Los errores al leer el archivo compartido (USB extraído, red caída…) se muestran en el registro.
- Las peticiones no pueden insertar saltos de línea en el registro.
- Las preferencias se guardan de forma atómica.

## [v2.0.0] - 2026-10-19

### Añadido
- Logo e icono de la aplicación (ejecutable, ventana y página web).
- Nueva interfaz redimensionable con cabecera, tarjetas por sección, indicador de estado y barra de estadísticas (descargas, datos enviados y conexiones activas).
- Arrastrar y soltar un archivo sobre la ventana para seleccionarlo.
- Selector de la IP local (Ethernet, Wi-Fi, VPN…) para generar el comando.
- Comandos de descarga para `wget`, `curl`, PowerShell, `certutil` o solo la URL.
- Botón «Abrir» para ver la página de descarga en el navegador.
- Página web de descarga en `http://IP:puerto/` con modo oscuro.
- Descargas reanudables mediante cabeceras `Range` (`206 Partial Content`).
- Nombre de archivo original en la descarga (`Content-Disposition`), también con espacios y acentos.
- Registro con hora, nivel, velocidad de transferencia y descargas interrumpidas; se puede copiar, guardar y limpiar.
- Preferencias guardadas entre ejecuciones (puerto, IP, herramienta y última carpeta).
- Compilación automática con GitHub Actions y publicación del ejecutable en las releases.

### Cambiado
- El servidor HTTP se separa de la interfaz (`Core/`) y la ventana pasa a `UI/MainForm`.
- El ejecutable se llama ahora `HttpServer.exe` y se publica como un único archivo.
- Mensajes de error claros cuando el puerto está ocupado o reservado por Windows.

### Corregido
- La detección de IP privada aceptaba cualquier dirección `172.*`; ahora solo el rango `172.16.0.0/12`.
- Las peticiones mal formadas o que no llegan a tiempo se rechazan en lugar de dejar la conexión abierta.
- Al detener el servidor o cerrar la ventana se cancelan correctamente las descargas en curso.

## [v1.0] - 2026-03-18

- Primera versión.
