using EcoResiduos.Domain;
using EcoResiduos.DynamicStructure;
using EcoResiduos.Exceptions;
using EcoResiduos.Services.Calculo;

namespace EcoResiduos.Services
{
    public class ItemPrioridad
    {
        public int Posicion { get; set; }
        public Contenedor Contenedor { get; set; } = null!;
        public PuntoRecoleccion Punto { get; set; } = null!;
        public double HorasParaLlenarse { get; set; }
        public double Urgencia { get; set; }
        public bool Obligatorio { get; set; }
        public bool EnRuta { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }

    public static class ServicioPrioridad
    {
        private const double PenalizacionObligatorio = 1000000;

        public const string MotivoObligatorio = "Más del 80 %";

        public static Lista<ItemPrioridad> Priorizar(IEnumerable<Contenedor> contenedores,
                                                     Func<long, PuntoRecoleccion?> buscarPunto,
                                                     DateTime reloj)
        {
            List<ItemPrioridad> items = new List<ItemPrioridad>();
            foreach (Contenedor c in contenedores)
            {
                PuntoRecoleccion? punto = buscarPunto(c.PuntoId);
                if (punto == null)
                    throw new DatosInvalidosException($"El contenedor {c.Id} está en el punto {c.PuntoId}, que no existe.");

                double horas = Prediccion.HorasParaLlenarse(c, punto.Tipo, reloj);
                double urgencia = horas;
                if (c.Tipo == TipoResiduo.Organico) urgencia = horas / 2;

                bool obligatorio = c.Porcentaje >= ConstantesModelo.UmbralObligatorio * 100;
                bool seLlenaPronto = urgencia <= ConstantesModelo.HorizonteRutaHoras;
                bool zonaSocial = punto.EsZonaComun && c.Porcentaje >= ConstantesModelo.UmbralZonaSocial * 100;

                ItemPrioridad item = new ItemPrioridad();
                item.Contenedor = c;
                item.Punto = punto;
                item.HorasParaLlenarse = horas;
                item.Urgencia = urgencia;
                item.Obligatorio = obligatorio;
                item.EnRuta = obligatorio || seLlenaPronto || zonaSocial;

                if (obligatorio)
                    item.Motivo = $"{MotivoObligatorio} (va sí o sí)";
                else if (seLlenaPronto && horas > ConstantesModelo.HorizonteRutaHoras)
                    item.Motivo = $"Orgánico, se llena en {Horas(horas)}";
                else if (seLlenaPronto)
                    item.Motivo = $"Se llena pronto (en {Horas(horas)})";
                else if (zonaSocial)
                    item.Motivo = "Zona social (pasa del 30 %)";
                else
                    item.Motivo = "Puede esperar";

                items.Add(item);
            }

            List<long> paradas = new List<long>();
            foreach (ItemPrioridad item in items)
                if (item.EnRuta && !paradas.Contains(item.Punto.Id)) paradas.Add(item.Punto.Id);

            foreach (ItemPrioridad item in items)
            {
                if (item.EnRuta || !paradas.Contains(item.Punto.Id)) continue;
                if (item.Contenedor.Porcentaje < ConstantesModelo.UmbralAprovecharViaje * 100) continue;
                item.EnRuta = true;
                item.Motivo = "Aprovecha el viaje (pasa del 40 %)";
            }

            ColaPrioridad<ItemPrioridad> cola = new ColaPrioridad<ItemPrioridad>();
            foreach (ItemPrioridad item in items)
            {
                double prioridad = item.Urgencia;
                if (item.Obligatorio) prioridad = item.Urgencia - PenalizacionObligatorio;
                cola.Encolar(item, prioridad);
            }

            Lista<ItemPrioridad> resultado = new Lista<ItemPrioridad>();
            int posicion = 1;
            while (!cola.IsEmpty)
            {
                ItemPrioridad item = cola.Desencolar();
                item.Posicion = posicion;
                posicion++;
                resultado.Add(item);
            }
            return resultado;
        }

        private static string Horas(double horas)
        {
            if (horas < 1) return "menos de 1 h";
            return horas.ToString("0") + " h";
        }

        public static List<long> PuntosEnRuta(Lista<ItemPrioridad> prioridad)
        {
            List<long> puntos = new List<long>();
            foreach (ItemPrioridad item in prioridad)
                if (item.EnRuta && !puntos.Contains(item.Punto.Id))
                    puntos.Add(item.Punto.Id);
            return puntos;
        }

        public static int ContenedoresEnRuta(Lista<ItemPrioridad> prioridad)
        {
            int n = 0;
            foreach (ItemPrioridad item in prioridad)
                if (item.EnRuta) n++;
            return n;
        }

        public static List<Contenedor> ContenedoresEnRutaDe(Lista<ItemPrioridad> prioridad, long puntoId)
        {
            List<Contenedor> lista = new List<Contenedor>();
            foreach (ItemPrioridad item in prioridad)
                if (item.EnRuta && item.Punto.Id == puntoId)
                    lista.Add(item.Contenedor);
            return lista;
        }
    }
}
