namespace EcoResiduos.Domain
{
    public struct Rectangulo
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Ancho { get; set; }
        public double Alto { get; set; }

        public Rectangulo(double x, double y, double ancho, double alto)
        {
            X = x;
            Y = y;
            Ancho = ancho;
            Alto = alto;
        }
    }

    public class Casa
    {
        public int Numero { get; set; }
        public int Hilera { get; set; }
        public int Via { get; set; }
        public Rectangulo Lote { get; set; }

        public Casa(int numero, int hilera, int via, Rectangulo lote)
        {
            Numero = numero;
            Hilera = hilera;
            Via = via;
            Lote = lote;
        }
    }

    public class ZonaComun
    {
        public string Nombre { get; set; }
        public TipoPunto Tipo { get; set; }
        public Rectangulo Area { get; set; }

        public ZonaComun(string nombre, TipoPunto tipo, Rectangulo area)
        {
            Nombre = nombre;
            Tipo = tipo;
            Area = area;
        }
    }

    public static class PlanoConjunto
    {
        public const double LoteAncho = 120;
        public const double LoteAlto = 160;
        public const double FrenteCasa = 6;
        public const double FondoCasa = 16;
        public const int CasasPorHilera = 12;

        private static readonly double[] YHileras = { 0, 22, 38, 60, 76, 98, 114, 136 };
        public static readonly double[] YVias = { 19, 57, 95, 133 };

        public static readonly Rectangulo ViaPrincipal = new Rectangulo(0, 0, 8, 160);
        public static readonly Rectangulo Sendero = new Rectangulo(80, 16, 4, 120);

        public static readonly Casa[] Casas = CrearCasas();

        public static readonly ZonaComun[] ZonasComunes =
        {
            new ZonaComun("Piscina", TipoPunto.Piscina, new Rectangulo(84, 4, 36, 32)),
            new ZonaComun("Gimnasio", TipoPunto.Gimnasio, new Rectangulo(84, 40, 36, 22)),
            new ZonaComun("Zona de asados", TipoPunto.ZonaAsados, new Rectangulo(84, 68, 36, 34)),
            new ZonaComun("Parque infantil", TipoPunto.ParqueInfantil, new Rectangulo(84, 108, 36, 38)),
        };

        public static Rectangulo ViaInterna(int indice)
        {
            return new Rectangulo(8, YVias[indice] - 3, 74, 6);
        }

        private static Casa[] CrearCasas()
        {
            Casa[] casas = new Casa[YHileras.Length * CasasPorHilera];
            int n = 0;
            for (int h = 0; h < YHileras.Length; h++)
            {
                for (int c = 0; c < CasasPorHilera; c++)
                {
                    Rectangulo lote = new Rectangulo(8 + c * FrenteCasa, YHileras[h], FrenteCasa, FondoCasa);
                    casas[n] = new Casa(n + 1, h + 1, YVias.Length - h / 2, lote);
                    n++;
                }
            }
            return casas;
        }
    }
}
