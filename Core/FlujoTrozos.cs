using System.Globalization;
using System.Text;

namespace HttpServer.Core;

/// <summary>
/// Flujo de escritura para respuestas de tamaño desconocido. Usa <c>Transfer-Encoding: chunked</c>,
/// con lo que el cliente detecta si la descarga se corta. Con HTTP/1.0 escribe los datos tal cual.
/// </summary>
internal sealed class FlujoTrozos(Stream destino, bool trozos, TimeSpan inactividad, CancellationToken token, Action<int> alEscribir) : Stream
{
    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (buffer.IsEmpty)
        {
            // Un trozo vacío indicaría el final de la respuesta.
            return;
        }

        using CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(token, cancellationToken);
        limite.CancelAfter(inactividad);

        if (trozos)
        {
            await destino.WriteAsync(Encoding.ASCII.GetBytes(buffer.Length.ToString("x", CultureInfo.InvariantCulture) + "\r\n"), limite.Token).ConfigureAwait(false);
        }
        await destino.WriteAsync(buffer, limite.Token).ConfigureAwait(false);
        if (trozos)
        {
            await destino.WriteAsync("\r\n"u8.ToArray(), limite.Token).ConfigureAwait(false);
        }

        alEscribir(buffer.Length);
    }

    /// <summary>Marca el final correcto de la respuesta.</summary>
    public async Task TerminarAsync()
    {
        if (trozos)
        {
            await destino.WriteAsync("0\r\n\r\n"u8.ToArray(), token).ConfigureAwait(false);
        }
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    public override void Write(byte[] buffer, int offset, int count) =>
        WriteAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();

    public override void Flush() { }
    public override Task FlushAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
}
