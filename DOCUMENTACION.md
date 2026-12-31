# Documentación de HttpServer

[Read in English](DOCUMENTATION.en.md) · [Volver al README](README.md)

Detalla cómo está hecho HttpServer 2.5.0, cómo se configura y cómo se compila, prueba y publica. Para instalarlo y usarlo, empieza por el [README](README.md).

- [Arquitectura](#arquitectura)
- [Cómo funciona](#cómo-funciona)
- [Protocolo HTTP](#protocolo-http)
- [Configuración](#configuración)
- [Línea de comandos](#línea-de-comandos)
- [Seguridad](#seguridad)
- [Compilación](#compilación)
- [Pruebas](#pruebas)
- [Publicar una versión](#publicar-una-versión)

## Arquitectura

Hay tres proyectos de .NET 10 que comparten el código de `Core/`:

| Proyecto | Destino | Qué es |
|---|---|---|
| `HttpSever.csproj` | `net10.0-windows` | Aplicación de escritorio (Windows Forms). Genera `HttpServer.exe` |
| `Cli/HttpServer.Cli.csproj` | `net10.0` | Línea de comandos. Genera `httpserver-cli.exe` |
| `tests/HttpServer.Tests.csproj` | `net10.0` | Pruebas con xUnit |

La línea de comandos y las pruebas compilan los archivos de `Core/` directamente, sin una biblioteca intermedia. `HttpSever.sln` solo incluye la aplicación de escritorio. La única dependencia de la aplicación es [QRCoder](https://github.com/Shane32/QRCoder), que usa el escritorio.

`Core/` no depende de Windows Forms. `ServidorArchivos` informa con eventos (`Registro`, `Fallo` y `ParadaAutomatica`), que llegan desde hilos secundarios, y expone estadísticas que la interfaz consulta.

### Estructura de carpetas

```
HttpSever/
├── Program.cs                          Punto de entrada y gestión global de errores
├── Core/                               Lógica independiente de la interfaz
│   ├── ServidorArchivos.cs             Servidor HTTP/1.1: conexiones, rutas y archivos
│   ├── ServidorArchivos.Zip.cs         ZIP y lista de hashes
│   ├── ServidorArchivos.Recepcion.cs   Recepción de archivos
│   ├── OpcionesServidor.cs             Qué se comparte y cómo; genera la clave
│   ├── ContenidoCompartido.cs          Archivos y carpetas que se comparten
│   ├── SolicitudHttp.cs                Lectura y validación de peticiones
│   ├── PaginaIndice.cs                 Página web
│   ├── FlujoTrozos.cs                  Respuestas de tamaño desconocido (chunked)
│   ├── CalculadoraHash.cs              Hashes SHA-256, con memoria
│   ├── RegistroDescargas.cs            Sabe si un equipo ya tiene un archivo completo
│   ├── Transferencia.cs                Progreso y velocidad de una transferencia
│   ├── RegistroEventArgs.cs            Entradas del registro
│   ├── GeneradorComandos.cs            URL y comandos wget, curl, PowerShell y certutil
│   ├── UtilidadesRed.cs                IP locales, puertos libres y formato de tamaños
│   ├── TiposMime.cs                    Tipo de contenido por extensión
│   ├── Configuracion.cs                Preferencias guardadas
│   ├── Textos.cs                       Textos en español e inglés
│   ├── Actualizaciones.cs              Consulta y descarga de versiones nuevas
│   └── Licencias.cs                    Licencias incrustadas en el ejecutable
├── UI/                                 Interfaz de escritorio
│   ├── MainForm.cs                     Ventana principal
│   ├── MainForm.Designer.cs            Controles de la ventana
│   ├── MainForm.Idioma.cs              Textos, menú de opciones y aviso de versión
│   ├── MainForm.Tema.cs                Botón y menú del tema claro u oscuro
│   ├── Actualizador.cs                 Instala la versión nueva sobre la actual
│   ├── ListaTransferencias.cs          Tabla de transferencias en curso
│   ├── SeleccionMultiple.cs            Reúne lo elegido en el Explorador
│   ├── QrForm.cs, VistaQr.cs           Ventana y dibujo del código QR
│   ├── LicenciasForm.cs                Ventana con las licencias
│   ├── CampoPuerto.cs                  Campo de texto para el puerto
│   ├── Recursos.cs                     Icono incrustado
│   ├── ListaDesplegable.cs             Lista de opciones de los desplegables
│   ├── Controles.cs, DibujanteMenus.cs Botones, campos, pestañas y menús con los colores del tema
│   └── Tema.cs                         Colores de los temas claro y oscuro
├── Cli/Program.cs                      Aplicación de línea de comandos
├── tests/                              Pruebas automáticas
├── Assets/                             Logo (SVG, PNG e ICO) y capturas de la documentación
├── img/                                Capturas que usa el CHANGELOG
├── installer/HttpServer.iss            Instalador (Inno Setup)
├── tools/GenerarLogo.ps1               Genera logo.png y logo.ico
├── tools/NotasRelease.ps1              Extrae del CHANGELOG las notas de una versión
├── Directory.Build.props               Versión y datos comunes
├── build.ps1                           Genera en dist/ los archivos del release
└── .github/workflows/build.yml         CI
```

## Cómo funciona

### Contenido compartido

`ContenidoCompartido` guarda las rutas elegidas. Las carpetas se leen en cada consulta, así que la página siempre refleja lo que hay en el disco. Si dos elementos se llaman igual, al segundo se le añade un número.

De las carpetas se omiten los elementos ocultos o de sistema y los enlaces simbólicos. Las rutas con `..`, nombres de dispositivo u otras formas que Windows interpretaría de otro modo se rechazan.

### Conexiones

El servidor escucha en todas las interfaces IPv4 y atiende una petición por conexión (`Connection: close`).

| Límite | Valor |
|---|---|
| Conexiones simultáneas | 128; las siguientes se rechazan |
| Tamaño de las cabeceras | 16 KB |
| Tiempo para enviar la petición | 15 segundos |
| Transferencia sin actividad | 2 minutos |
| Archivos en la lista de la página | 1000; el ZIP los incluye todos |

### Puerto

Con **Automático**, y en la línea de comandos si no se indica ninguno, se prueban 100 puertos desde el 8888 y se usa el primero libre. Si no hay ninguno, lo asigna Windows. En la aplicación de escritorio, si otro programa ocupa el puerto justo antes de iniciar, se reintenta hasta 5 veces.

### Direcciones

La lista muestra primero las IP privadas (RFC 1918) de interfaces con puerta de enlace, después el resto de privadas y por último las demás. `127.0.0.1` siempre está al final. No aparecen las direcciones `169.254.*` ni las de interfaces desconectadas o de túnel.

### ZIP

Se genera mientras se envía, sin archivos temporales y sin comprimir: en una red local se tarda menos en enviar los datos que en comprimirlos. Como no se conoce el tamaño de antemano, no muestra porcentaje ni se puede reanudar. Si un archivo está bloqueado, se omite y se avisa en el registro.

El ZIP lleva el nombre del elemento compartido o, si hay varios, `HttpServer.zip`.

### Hashes

Al iniciar se calculan los SHA-256 y se muestran en el registro, si hay 20 archivos o menos y suman 2 GB como máximo. En los demás casos se calculan cuando alguien los pide desde la página. Se recuerdan mientras el archivo no cambie.

### Parada automática

- **Al descargarlo todo:** cuando se completa el ZIP o cada uno de los archivos. Una descarga hecha por partes cuenta si el mismo equipo ha recibido el archivo entero.
- **Por tiempo:** pasado el límite elegido.

En ambos casos se cierra el puerto y se espera a que terminen las transferencias en curso. Con **Detener servidor**, en cambio, se cancelan.

### Recepción de archivos

Los archivos se escriben con un nombre provisional (`.httpserver-*.tmp`) y se renombran al completarse, de modo que nunca queda uno a medias con el nombre definitivo. Además:

- No se sobrescribe nada: `foto.jpg` pasa a ser `foto (2).jpg`.
- Del nombre recibido se quitan las carpetas, se sustituyen los caracteres no válidos por `_` y se recorta a 200 caracteres.
- Se comprueba el espacio libre antes de empezar, salvo en carpetas de red.
- Se marcan como procedentes de otro equipo, para que Windows avise antes de ejecutarlos. No es posible en discos FAT32 o exFAT.

### Menú del Explorador

El instalador registra **Compartir con HttpServer** para archivos y carpetas. El Explorador abre un proceso por cada elemento seleccionado; el primero espera unos segundos y reúne en su ventana los del resto.

### Idioma

La aplicación usa el idioma de Windows: español si es español, catalán, gallego o euskera, e inglés en los demás casos. La página web sigue la cabecera `Accept-Language` del visitante.

### Actualizaciones

Al abrir la aplicación de escritorio se consulta la última release en la API de GitHub. Si es más reciente, la barra de estado muestra un enlace para actualizar. No se descarga nada hasta que lo confirmas. La línea de comandos no hace esta consulta.

El archivo se descarga de la release en una carpeta temporal y solo se usa si su tamaño y su hash SHA-256 coinciden con los que publica GitHub. Después se cierra la ventana, y con ella el servidor, y se instala según el caso:

- **Instalada**: se ejecuta el instalador con `/SILENT` y `/REINICIAR=1`, que vuelve a abrir la aplicación. Si se instaló para todos los usuarios, Windows pide permiso de administrador.
- **Portable**: se abre la versión descargada con `--reemplazar <ruta> <proceso>`; espera a que termine la anterior, ocupa su lugar y se abre desde allí. El archivo conserva su nombre, aunque incluya el número de la versión anterior.

Si falta el archivo en la release o no se puede escribir en la carpeta de la portable, el enlace abre la página de la versión. Para que una versión pueda actualizar a la siguiente no deben cambiar los nombres de los archivos de la release, `/REINICIAR` ni `--reemplazar`.

## Protocolo HTTP

Si hay clave, todas las rutas van precedidas de `/{clave}`.

| Petición | Respuesta |
|---|---|
| `GET /` | Página HTML con los archivos |
| `GET /?zip` | Todo en un ZIP |
| `GET /?sha256` | Hashes, en el formato de `sha256sum` |
| `GET /{ruta}` | Un archivo |
| `PUT /{nombre}` | Recibe un archivo, si la recepción está activada |

`HEAD` funciona en las mismas rutas que `GET`. Los archivos admiten `Range` con un único rango e `If-Range`, y llevan `ETag` y `Last-Modified`.

| Código | Cuándo |
|---|---|
| `200` / `206` | Respuesta completa o parcial |
| `201` | Archivo recibido; el cuerpo es el nombre con el que se ha guardado |
| `301` | Falta la barra final después de la clave |
| `400` | Petición o nombre de archivo no válidos |
| `404` | No existe, o falta la clave |
| `405` | Método no permitido |
| `411` | Envío sin `Content-Length` |
| `413` | Supera el tamaño máximo |
| `416` | Rango fuera del archivo |
| `500` | No se pudo leer o guardar el archivo |
| `507` | No hay espacio suficiente |

Ejemplos:

```bash
# Reanudar una descarga
curl -C - -O 'http://192.168.1.20:8888/informe.pdf'

# Comprobar los hashes de lo descargado, desde la carpeta que lo contiene
curl -s 'http://192.168.1.20:8888/?sha256' | sha256sum -c

# Enviar un archivo
curl -T foto.jpg 'http://192.168.1.20:8888/k7m2xw9qhd4r/'
```

## Configuración

La aplicación de escritorio guarda las preferencias al cerrarse en `%AppData%\HttpServer\configuracion.json`. Si el archivo no existe o no se puede leer, se usan los valores por defecto. La línea de comandos no lo utiliza.

| Clave | Por defecto | Contenido |
|---|---|---|
| `Formato` | `1` | Versión del archivo; no hay que cambiarla |
| `Puerto` | `8888` | Puerto escrito a mano; se conserva aunque se use el automático |
| `PuertoAutomatico` | `false` | Buscar un puerto libre |
| `TipoComando` | `0` | `0` wget, `1` curl, `2` PowerShell, `3` certutil, `4` solo URL |
| `UltimaDireccion` | `null` | IP elegida |
| `UltimaCarpeta` | `null` | Carpeta en la que se abre el diálogo |
| `UsarClave` | `false` | Clave en el enlace |
| `DetenerTrasDescarga` | `false` | Detener al descargarlo todo |
| `LimiteMinutos` | `0` | `0` (sin límite), `5`, `15`, `30`, `60` o `240` |
| `CarpetaRecepcion` | `null` | Carpeta para lo recibido; sin valor, `Downloads\HttpServer` del usuario |
| `Idioma` | `null` | `"es"`, `"en"` o `null` para usar el de Windows |
| `Tema` | `null` | `"claro"`, `"oscuro"` o `null` para usar el de Windows |
| `BuscarActualizaciones` | `true` | Avisar de versiones nuevas |

Que la recepción esté activada no se guarda: hay que marcarla cada vez.

El registro conserva como máximo unas 5000 líneas; al llegar a ese límite se borran las 1000 más antiguas.

## Línea de comandos

```
httpserver-cli <archivo o carpeta>... [opciones]
httpserver-cli --recibir <carpeta> [opciones]
```

| Opción | En inglés | Qué hace |
|---|---|---|
| `-p`, `--puerto <n>` | `--port` | Puerto, de 1 a 65535. Si se omite, el primero libre desde el 8888 |
| `-c`, `--clave` | `--key` | Añade una clave aleatoria al enlace |
| `-u`, `--una-vez` | `--once` | Se detiene cuando se ha descargado todo |
| `-t`, `--tiempo <min>` | `--time` | Se detiene pasados esos minutos, de 1 a 10080 (7 días) |
| `-r`, `--recibir <carpeta>` | `--receive` | Permite recibir archivos en esa carpeta |
| `--max-mb <n>` | `--max-mb` | Tamaño máximo de cada archivo recibido, en MB. Por defecto, 4096 |
| `--idioma <es\|en>` | `--language` | Idioma de los mensajes. Si se omite, el del sistema |
| `-h`, `--help` | `--help` | Muestra la ayuda |
| `-v`, `--version` | `--version` | Muestra la versión |
| `--licencias` | `--licenses` | Muestra la licencia y las de los componentes incluidos |

Los nombres en español y en inglés funcionan siempre, sea cual sea el idioma.

| Código de salida | Significado |
|---|---|
| `0` | Correcto, también al detenerlo con Ctrl+C |
| `1` | Error: no existe el archivo, no se pudo abrir el puerto… |
| `2` | Opciones incorrectas |

## Seguridad

- **La conexión no va cifrada.** Quien pueda capturar el tráfico de la red puede ver los archivos y la clave.
- **Clave:** 12 caracteres aleatorios, distintos en cada inicio. Sin ella, todas las rutas responden `404`. El registro no guarda la ruta de los intentos fallidos, por si fuera la clave con una errata.
- **Sin clave**, cualquier equipo de la red puede descargar y, si la recepción está activada, enviar archivos.
- La página web no carga nada externo (`Content-Security-Policy`) y no revela su dirección a otros sitios (`Referrer-Policy: no-referrer`).
- Los saltos de línea y otros caracteres de control de las peticiones no llegan al registro.
- El puerto se cierra al cerrar la ventana, al apagar Windows y ante un error inesperado.

## Compilación

Hace falta el SDK de .NET 10 o posterior.

```bash
dotnet build HttpSever.csproj -c Release
dotnet run --project Cli/HttpServer.Cli.csproj -- informe.pdf
```

Para generar todos los archivos del release hace falta además [Inno Setup](https://jrsoftware.org/isdl.php) 6.3 o posterior. En PowerShell:

```powershell
.\build.ps1
```

> [!WARNING]
> `build.ps1` borra la carpeta `dist/` antes de empezar.

Genera para `win-x64`, `win-x86` y `win-arm64`, con .NET incluido:

| Archivo | Contenido |
|---|---|
| `HttpServer-X.Y.Z-<runtime>-setup.exe` | Instalador |
| `HttpServer-X.Y.Z-<runtime>-portable.exe` | Portable |
| `httpserver-cli-X.Y.Z-<runtime>.exe` | Línea de comandos |
| `SHA256SUMS` | Hashes de los anteriores |

| Parámetro | Para qué |
|---|---|
| `-Iscc <ruta>` | Indicar dónde está `ISCC.exe`, si no se encuentra solo |
| `-Huella <huella>` | Firmar los ejecutables y los instaladores con un certificado de firma de código del almacén de Windows |

Sin `-Huella`, los archivos quedan sin firmar. Es lo que hace el CI.

Si cambias el logo, `tools/GenerarLogo.ps1` vuelve a generar `logo.png` y `logo.ico`. La geometría está escrita en el propio script y debe coincidir con la de `logo.svg`.

## Pruebas

```bash
dotnet test tests/HttpServer.Tests.csproj
```

Inician el servidor en puertos libres de este equipo, con carpetas temporales que se borran al terminar.

| Archivo | Qué comprueba |
|---|---|
| `DescargaTests.cs` | Descargas, rangos, carpetas, ZIP, hashes, idioma de la página y peticiones no válidas |
| `ProteccionTests.cs` | Clave, parada automática y recepción de archivos |
| `UtilidadesTests.cs` | Comparación de versiones, descarga de actualizaciones, tramos descargados, claves y comandos |

## Publicar una versión

1. Actualiza `Version` en `Directory.Build.props`.
2. Añade a `CHANGELOG.md` una sección `## [X.Y.Z] - AAAA-MM-DD`. Su contenido será la descripción del release; `tools/NotasRelease.ps1` le añade cómo instalarlo.
3. Actualiza la insignia de versión en `README.md` y `README.en.md`, y la versión que cita esta documentación en los dos idiomas.
4. Sube los cambios a `master` y después la etiqueta:

   ```bash
   git tag vX.Y.Z
   git push origin vX.Y.Z
   ```

5. El CI pasa las pruebas, ejecuta `build.ps1` y crea un release en borrador. Falla si la etiqueta no coincide con la versión o si falta la sección del CHANGELOG.
6. Revisa el borrador en GitHub y publícalo.

El CI también se ejecuta, sin crear el release, en cada cambio en `master`, en cada Pull Request y a mano. Los archivos generados quedan como artefacto de la ejecución.
