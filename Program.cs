using HttpServer.UI;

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
        static void Main()
        {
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
            ventana = new MainForm();
            try
            {
                Application.Run(ventana);
            }
            finally
            {
                ventana.CerrarPuerto();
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
                    $"Se ha producido un error inesperado:{Environment.NewLine}{Environment.NewLine}{ex?.Message}",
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
