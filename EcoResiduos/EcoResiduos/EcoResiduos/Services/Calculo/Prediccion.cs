using EcoResiduos.Domain;

namespace EcoResiduos.Services.Calculo
{
    public static class Prediccion
    {
        public const double PasoHoras = 0.25;
        public const double HorizonteHoras = 168;

        private static double Simpson(TipoPunto tipo, double tasaBase, DateTime inicio, double horas)
        {
            DateTime medio = inicio.AddHours(horas / 2);
            DateTime fin = inicio.AddHours(horas);
            return horas / 6 * (ModeloGeneracion.Tasa(tipo, tasaBase, inicio)
                              + 4 * ModeloGeneracion.Tasa(tipo, tasaBase, medio)
                              + ModeloGeneracion.Tasa(tipo, tasaBase, fin));
        }

        public static double LitrosGenerados(TipoPunto tipo, double tasaBase, DateTime desde, double horas)
        {
            if (horas <= 0) return 0;
            int n = Math.Max(1, (int)Math.Ceiling(horas / PasoHoras));
            double h = horas / n;
            double total = 0;
            for (int i = 0; i < n; i++)
                total += Simpson(tipo, tasaBase, desde.AddHours(i * h), h);
            return total;
        }

        public static double HorasParaLlenarse(Contenedor c, TipoPunto tipo, DateTime desde)
        {
            double libres = c.LitrosLibres;
            if (libres <= 0) return 0;

            double acumulado = 0;
            for (double t = 0; t < HorizonteHoras; t += PasoHoras)
            {
                double tramo = Simpson(tipo, c.TasaBaseLitrosHora, desde.AddHours(t), PasoHoras);
                if (tramo > 0 && acumulado + tramo >= libres)
                    return t + PasoHoras * (libres - acumulado) / tramo;
                acumulado += tramo;
            }
            return double.PositiveInfinity;
        }

        public static double HorasConTasaConstante(Contenedor c)
        {
            return c.TasaBaseLitrosHora <= 0 ? double.PositiveInfinity : c.LitrosLibres / c.TasaBaseLitrosHora;
        }

        public static double NivelFuturo(Contenedor c, TipoPunto tipo, DateTime desde, double horas)
        {
            return Math.Min(c.CapacidadLitros, c.NivelLitros + LitrosGenerados(tipo, c.TasaBaseLitrosHora, desde, horas));
        }
    }
}
