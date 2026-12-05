namespace EcoResiduos.Domain
{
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
