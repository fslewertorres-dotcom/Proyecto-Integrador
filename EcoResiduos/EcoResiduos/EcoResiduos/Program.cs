using EcoResiduos.Exceptions;
using EcoResiduos.Infraestructure;
using EcoResiduos.Presentation;
using EcoResiduos.Services;
using EcoResiduos.Tools;

namespace EcoResiduos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;

            try
            {
                Contexto contexto = Contexto.Instancia;
                new ServicioAutenticacion(contexto.Usuarios).CrearUsuariosPorDefecto();
            }
            catch (EcoResiduosException ex)
            {
                MessageBox.Show($"No se pudieron cargar los datos:\n\n{ex.Message}", "EcoResiduos",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new FrLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                bool volverAlLogin;
                using (var principal = new FrMain())
                {
                    Application.Run(principal);
                    volverAlLogin = principal.VolverAlLogin;
                }

                Sesion.Cerrar();
                if (!volverAlLogin) return;
            }
        }

        private static void Application_ThreadException(object? sender, ThreadExceptionEventArgs e)
        {
            Tool.MostrarError(e.Exception);
        }
    }
}
