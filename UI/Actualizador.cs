using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using HttpServer.Core;
using Microsoft.Win32;
using static HttpServer.Core.Textos;

namespace HttpServer.UI;

/// <summary>
/// Instala una versión nueva sobre la que se está ejecutando: con el instalador si la aplicación se
/// instaló, o reemplazando el .exe si es la portable.
/// </summary>
internal static class Actualizador
{
    // La versión descargada recibe este argumento de la anterior: no debe cambiar entre versiones.
    private const string ArgumentoReemplazar = "--reemplazar";
    private const string PrefijoCarpeta = "HttpServer-actualizacion-";
    private const string ClaveDesinstalacion =
        @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{6C0B7B0E-5D0B-4B0C-9C55-2F3B9A7E41D8}_is1";

    private static readonly string Ejecutable = Environment.ProcessPath!;
    private static readonly string Carpeta = Path.GetDirectoryName(Ejecutable)!;

    private static bool Instalada => File.Exists(Path.Combine(Carpeta, "unins000.exe"));

    /// <returns>
    /// El archivo que actualiza esta copia, o null si hay que hacerlo a mano: falta en la release, la
    /// carpeta de la portable no admite cambios o es una compilación de desarrollo.
    /// </returns>
    public static ArchivoPublicado? ArchivoPara(VersionPublicada version)
    {
        if (File.Exists(Path.ChangeExtension(Ejecutable, ".dll")) || (!Instalada && !SePuedeEscribir()))
        {
            return null;
        }

        string arquitectura = RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();
        return version.Archivo($"HttpServer-{version.Numero}-win-{arquitectura}-{(Instalada ? "setup" : "portable")}.exe");
    }

    private static bool SePuedeEscribir()
    {
        try
        {
            string prueba = Path.Combine(Carpeta, Path.GetRandomFileName());
            using FileStream _ = new(prueba, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public static async Task<FileStream> DescargarAsync(ArchivoPublicado archivo, IProgress<int> progreso, CancellationToken token)
    {
        string carpeta = Directory.CreateTempSubdirectory(PrefijoCarpeta).FullName;
        return await Actualizaciones.DescargarAsync(archivo, Path.Combine(carpeta, Path.GetFileName(archivo.Nombre)), progreso, token: token);
    }

    /// <summary>Pone en marcha la actualización. Este proceso debe terminar justo después.</summary>
    public static void Iniciar(string descargado)
    {
        ProcessStartInfo inicio = new(descargado) { WorkingDirectory = Carpeta };
        if (Instalada)
        {
            // Con /REINICIAR, el instalador vuelve a abrir la aplicación al terminar.
            inicio.ArgumentList.Add("/SILENT");
            inicio.ArgumentList.Add("/NORESTART");
            inicio.ArgumentList.Add(InstaladaParaTodos() ? "/ALLUSERS" : "/CURRENTUSER");
            inicio.ArgumentList.Add("/REINICIAR=1");
        }
        else
        {
            inicio.ArgumentList.Add(ArgumentoReemplazar);
            inicio.ArgumentList.Add(Ejecutable);
            inicio.ArgumentList.Add(Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
        }

        Process.Start(inicio)?.Dispose();
    }

    private static bool InstaladaParaTodos()
    {
        using RegistryKey? clave = Registry.LocalMachine.OpenSubKey(ClaveDesinstalacion);
        return clave?.GetValue("InstallLocation") is string ruta
            && Path.TrimEndingDirectorySeparator(ruta).Equals(Carpeta, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Si este proceso es la portable recién descargada, ocupa el lugar de la anterior y la abre.
    /// </summary>
    /// <returns>false si los argumentos no piden eso y la aplicación debe abrirse como siempre.</returns>
    public static bool Reemplazar(string[] args)
    {
        if (args is not [ArgumentoReemplazar, string destino, string proceso] || !int.TryParse(proceso, NumberStyles.None, CultureInfo.InvariantCulture, out int id))
        {
            return false;
        }

        Elegir(Configuracion.Cargar().Idioma);
        EsperarFin(id);

        while (Copiar(destino) is Exception error)
        {
            DialogResult respuesta = MessageBox.Show(
                T($"No se pudo actualizar {destino}. Si HttpServer está abierto en otra ventana, ciérralo y reinténtalo.", $"Could not update {destino}. If HttpServer is open in another window, close it and try again.")
                    + $"{Environment.NewLine}{Environment.NewLine}{error.Message}",
                "HttpServer",
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Retry)
            {
                break;
            }
        }

        // Si se ha cancelado, sigue ahí la versión anterior.
        Process.Start(new ProcessStartInfo(destino) { WorkingDirectory = Path.GetDirectoryName(destino) })?.Dispose();
        return true;
    }

    private static void EsperarFin(int id)
    {
        try
        {
            using Process anterior = Process.GetProcessById(id);
            anterior.WaitForExit(TimeSpan.FromSeconds(30));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // Ya había terminado.
        }
    }

    private static Exception? Copiar(string destino)
    {
        // Se copia aparte y se reemplaza de una vez, para no dejar el .exe a medias si algo falla.
        string temporal = destino + ".nuevo";
        for (int intento = 1; ; intento++)
        {
            try
            {
                File.Copy(Ejecutable, temporal, overwrite: true);
                File.Move(temporal, destino, overwrite: true);
                return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // El antivirus puede retener el archivo un momento.
                if (intento < 10)
                {
                    Thread.Sleep(300);
                    continue;
                }

                try
                {
                    File.Delete(temporal);
                }
                catch (Exception otro) when (otro is IOException or UnauthorizedAccessException)
                {
                }
                return ex;
            }
        }
    }

    /// <summary>Borra lo que dejaron las actualizaciones anteriores. Lo que siga en uso se conserva.</summary>
    public static void Limpiar()
    {
        try
        {
            using Process actual = Process.GetCurrentProcess();
            foreach (DirectoryInfo carpeta in new DirectoryInfo(Path.GetTempPath()).EnumerateDirectories(PrefijoCarpeta + "*"))
            {
                // Las posteriores al inicio son de una descarga de esta misma ventana.
                if (carpeta.CreationTime < actual.StartTime)
                {
                    try
                    {
                        carpeta.Delete(recursive: true);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                    }
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
