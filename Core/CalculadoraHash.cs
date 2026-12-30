using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace HttpServer.Core;

/// <summary>
/// Calcula hashes SHA-256 de uno en uno y los recuerda mientras el archivo no cambie.
/// </summary>
internal sealed class CalculadoraHash
{
    private readonly ConcurrentDictionary<(string Ruta, long Longitud, DateTime Modificado), string> conocidos = new();
    private readonly SemaphoreSlim turno = new(1, 1);

    public string? Conocido(FileInfo archivo) => conocidos.GetValueOrDefault(Clave(archivo));

    public async Task<string> ObtenerAsync(FileInfo archivo, CancellationToken token)
    {
        var clave = Clave(archivo);
        if (conocidos.TryGetValue(clave, out string? hash))
        {
            return hash;
        }

        await turno.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!conocidos.TryGetValue(clave, out hash))
            {
                FileStream lectura = new(archivo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete,
                    128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                await using (lectura.ConfigureAwait(false))
                {
                    hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(lectura, token).ConfigureAwait(false));
                }
                conocidos[clave] = hash;
            }

            return hash;
        }
        finally
        {
            turno.Release();
        }
    }

    private static (string, long, DateTime) Clave(FileInfo archivo) => (archivo.FullName, archivo.Length, archivo.LastWriteTimeUtc);
}
