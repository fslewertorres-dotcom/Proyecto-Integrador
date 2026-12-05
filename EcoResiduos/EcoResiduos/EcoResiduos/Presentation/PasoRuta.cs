namespace EcoResiduos.Presentation
{
    public enum EstadoPaso
    {
        Pendiente,
        Actual,
        Hecho
    }

    public class PasoRuta
    {
        public string Numero { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
        public EstadoPaso Estado { get; set; } = EstadoPaso.Pendiente;
        public long PuntoId { get; set; } = -1;

        public override string ToString()
        {
            return Titulo;
        }
    }
}
