using HttpServer.UI;
using static HttpServer.Core.Textos;

namespace HttpServer
{
    internal static class Program
    {
        private static MainForm? ventana;
        private static bool mostrandoError;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // La portable recién descargada se copia sobre la anterior antes de abrirse.
            if (Actualizador.Reemplazar(args))
            {
                return;
            }

            // Con «Compartir con HttpServer», las rutas llegan como argumentos.
            string[] rutas = [.. args.Where(Path.Exists).Select(Path.GetFullPath)];
            SeleccionMultiple? receptor = null;
            if (rutas.Length > 0 && SeleccionMultiple.Entregar(rutas, out receptor))
            {
                return;
            }

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => MostrarErrorInesperado(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                // El proceso va a terminar: el puerto se cierra antes de mostrar el aviso.
                ventana?.CerrarPuerto();
                MostrarErrorInesperado(e.ExceptionObject as Exception);
            };

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            ventana = new MainForm(rutas, receptor);
            try
            {
                Application.Run(ventana);
            }
            finally
            {
                ventana.CerrarPuerto();
                receptor?.Dispose();
            }

            if (ventana.Actualizacion is FileStream actualizacion)
            {
                // Se cierra después de ponerla en marcha: hasta entonces nadie puede cambiar el archivo.
                using (actualizacion)
                {
                    Actualizador.Iniciar(actualizacion.Name);
                }
            }
        }

        private static void MostrarErrorInesperado(Exception? ex)
        {
            // Si el error se repite (p. ej. en un temporizador), no se acumulan ventanas de aviso.
            if (mostrandoError)
            {
                return;
            }

            mostrandoError = true;
            try
            {
                MessageBox.Show(
                    T("Se ha producido un error inesperado:", "An unexpected error occurred:") + $"{Environment.NewLine}{Environment.NewLine}{ex?.Message}",
                    "HttpServer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                mostrandoError = false;
            }
        }
    }
}
