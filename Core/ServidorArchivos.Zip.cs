using System.IO.Compression;
using System.Net.Sockets;
using System.Text;

namespace HttpServer.Core;

// Respuestas que abarcan todos los archivos: ZIP y hashes.
public sealed partial class ServidorArchivos
{
    private static readonly DateTime FechaMinimaZip = new(1980, 1, 1);

    private async Task EnviarZipAsync(SolicitudHttp solicitud, NetworkStream flujo, string ip, string resumen, bool soloCabeceras, CancellationToken token)
    {
        string nombre = Contenido.Nombre + ".zip";
        bool trozos = solicitud.Version != "HTTP/1.0";

        StringBuilder cabeceras = new("HTTP/1.1 200 OK\r\n");
        AgregarCabecerasComunes(cabeceras, "application/zip", null);
        cabeceras.Append("Content-Disposition: ").Append(ContentDisposition(nombre)).Append("\r\n");
        if (trozos)
        {
            cabeceras.Append("Transfer-Encoding: chunked\r\n");
        }
        cabeceras.Append("\r\n");
        await flujo.WriteAsync(Encoding.ASCII.GetBytes(cabeceras.ToString()), token).ConfigureAwait(false);

        Registrar(NivelRegistro.Peticion, $"{resumen} 200" + (soloCabeceras ? string.Empty : Textos.T(" — enviando ZIP", " — sending ZIP")));
        if (soloCabeceras)
        {
            return;
        }

        Transferencia transferencia = IniciarTransferencia(ip, nombre, null, false, out long id);
        try
        {
            FlujoTrozos salida = new(flujo, trozos, TiempoMaximoInactividad, token, escritos =>
            {
                transferencia.Sumar(escritos);
                Interlocked.Add(ref bytesEnviados, escritos);
            });

            ZipArchive zip = await ZipArchive.CreateAsync(salida, ZipArchiveMode.Create, leaveOpen: true, Encoding.UTF8, token).ConfigureAwait(false);
            await using (zip.ConfigureAwait(false))
            {
                foreach (ArchivoCompartido archivo in Contenido.Listar())
                {
                    await AgregarAlZipAsync(zip, archivo, token).ConfigureAwait(false);
                }
            }
            await salida.TerminarAsync().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException)
        {
            Registrar(NivelRegistro.Advertencia,
                Textos.T($"{ip} descarga interrumpida tras", $"{ip} download interrupted after") + $" {UtilidadesRed.FormatearTamano(transferencia.Bytes)}");
            throw;
        }
        finally
        {
            transferencias.TryRemove(id, out _);
        }

        Interlocked.Increment(ref descargasCompletadas);
        RegistrarFin(transferencia, Textos.T("descarga completada", "download completed"));
        if (opciones.DetenerTrasDescarga)
        {
            PararAutomaticamente(Textos.T("Descarga completada: el servidor se detiene.", "Download completed: the server is stopping."));
        }
    }

    private async Task AgregarAlZipAsync(ZipArchive zip, ArchivoCompartido archivo, CancellationToken token)
    {
        FileStream lectura;
        try
        {
            lectura = new FileStream(archivo.Archivo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete,
                TamanoBuffer, FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Un archivo bloqueado no impide descargar los demás.
            Registrar(NivelRegistro.Advertencia, Textos.T(
                $"No se ha incluido en el ZIP {archivo.RutaPublica}: {ex.Message}",
                $"Left out of the ZIP: {archivo.RutaPublica}: {ex.Message}"));
            return;
        }

        await using (lectura.ConfigureAwait(false))
        {
            // Sin comprimir: en una red local se tarda menos en enviar los datos que en comprimirlos.
            ZipArchiveEntry entrada = zip.CreateEntry(archivo.RutaPublica, CompressionLevel.NoCompression);
            DateTime fecha = archivo.Archivo.LastWriteTime;
            entrada.LastWriteTime = fecha < FechaMinimaZip ? FechaMinimaZip : fecha;
            Stream escritura = await entrada.OpenAsync(token).ConfigureAwait(false);
            await using (escritura.ConfigureAwait(false))
            {
                await lectura.CopyToAsync(escritura, TamanoBuffer, token).ConfigureAwait(false);
            }
        }
    }

    /// <summary>Hashes en el formato de <c>sha256sum</c>. Los que falten se calculan en el momento.</summary>
    private async Task EnviarHashesAsync(NetworkStream flujo, string resumen, bool soloCabeceras, CancellationToken token)
    {
        StringBuilder texto = new();
        if (!soloCabeceras)
        {
            foreach (ArchivoCompartido archivo in Contenido.Listar())
            {
                try
                {
                    texto.Append(await hashes.ObtenerAsync(archivo.Archivo, token).ConfigureAwait(false)).Append("  ").Append(archivo.RutaPublica).Append('\n');
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Registrar(NivelRegistro.Advertencia, Textos.T(
                        $"No se pudo calcular el hash de {archivo.RutaPublica}: {ex.Message}",
                        $"Could not hash {archivo.RutaPublica}: {ex.Message}"));
                }
            }
        }

        await EnviarRespuestaAsync(flujo, 200, "OK", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes(texto.ToString()), soloCabeceras, token).ConfigureAwait(false);
        Registrar(NivelRegistro.Peticion, $"{resumen} 200");
    }
}
