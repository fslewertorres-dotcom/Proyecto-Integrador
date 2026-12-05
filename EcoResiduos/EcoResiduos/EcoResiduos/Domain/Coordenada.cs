namespace EcoResiduos.Domain
{
    /// <summary>Un punto del plano en metros (se usa para mover el carrito del operario).</summary>
    public class Coordenada
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Coordenada(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
