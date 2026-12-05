using EcoResiduos.Domain;
using EcoResiduos.DynamicStructure;
using EcoResiduos.Exceptions;
using EcoResiduos.Infraestructure;

namespace EcoResiduos.Services
{
    public class ServicioVias
    {
        private readonly Contexto _ctx;

        public ServicioVias(Contexto contexto)
        {
            _ctx = contexto;
        }

        public double DistanciaEuclidiana(long origenId, long destinoId)
        {
            PuntoRecoleccion a = _ctx.Puntos.GetById(origenId) ?? throw new ValidacionException($"No existe el punto {origenId}.");
            PuntoRecoleccion b = _ctx.Puntos.GetById(destinoId) ?? throw new ValidacionException($"No existe el punto {destinoId}.");
            return Math.Round(Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)), 2);
        }

        public int RecalcularDistancias()
        {
            int cambiadas = 0;
            foreach (Via v in _ctx.Vias.GetAll())
            {
                double distancia = DistanciaEuclidiana(v.OrigenId, v.DestinoId);
                if (Math.Abs(distancia - v.DistanciaMetros) > 0.005)
                {
                    v.DistanciaMetros = distancia;
                    _ctx.Vias.Update(v);
                    cambiadas++;
                }
            }
            return cambiadas;
        }

        public Via Preparar(long id, long origenId, long destinoId, double distancia)
        {
            if (id <= 0) throw new ValidacionException("El Id debe ser mayor que cero.");
            if (!_ctx.Puntos.Exist(origenId) || !_ctx.Puntos.Exist(destinoId))
                throw new ValidacionException("Seleccione un origen y un destino que existan.");
            if (origenId == destinoId)
                throw new ValidacionException("El origen y el destino no pueden ser el mismo punto.");
            if (distancia < 0)
                throw new ValidacionException("La distancia no puede ser negativa.");

            foreach (Via v in _ctx.Vias.GetAll())
            {
                bool mismoPar = (v.OrigenId == origenId && v.DestinoId == destinoId)
                             || (v.OrigenId == destinoId && v.DestinoId == origenId);
                if (mismoPar && v.Id != id)
                    throw new ValidacionException($"Ya existe la vía {v.Id} entre esos dos puntos.");
            }

            return new Via
            {
                Id = id,
                OrigenId = origenId,
                DestinoId = destinoId,
                DistanciaMetros = distancia > 0 ? distancia : DistanciaEuclidiana(origenId, destinoId)
            };
        }

        public List<string> PuntosInalcanzables()
        {
            Grafo grafo = _ctx.ConstruirGrafo();
            ResultadoDijkstra desdeAcopio = grafo.Dijkstra(_ctx.ObtenerAcopio().Id);
            var aislados = new List<string>();
            foreach (PuntoRecoleccion p in _ctx.Puntos.GetAll())
                if (p.TieneContenedores && double.IsInfinity(desdeAcopio.DistanciaA(p.Id)))
                    aislados.Add(p.Nombre);
            return aislados;
        }
    }
}
