using EcoResiduos.Domain;

namespace EcoResiduos.Infraestructure
{
    public static class Sesion
    {
        public static Usuario? UsuarioActual { get; private set; }

        public static void Iniciar(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        public static void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}
