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

            // Cualquier excepción que se escape de un evento se muestra en un mensaje en vez de cerrar el programa.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;

            try
            {
                Contexto contexto = Contexto.Instancia;   // carga los .txt
                new ServicioAutenticacion(contexto.Usuarios).CrearUsuariosPorDefecto();
            }
            catch (EcoResiduosException ex)
            {
                MessageBox.Show($"No se pudieron cargar los datos:\n\n{ex.Message}", "EcoResiduos",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ciclo de sesiones: login → ventana principal. Si el usuario usa Archivo → Salir,
            // se cierra la sesión y vuelve a aparecer el login. Si cierra el login o la ventana con la X, el programa termina.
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

        /// <summary>Muestra el error que se escapó de un evento sin cerrar el programa.</summary>
        private static void Application_ThreadException(object? sender, ThreadExceptionEventArgs e)
        {
            Tool.MostrarError(e.Exception);
        }
    }
}
