namespace EcoResiduos.DynamicStructure
{
    public class Arista
    {
        public long Destino { get; }
        public double Peso { get; }

        public Arista(long destino, double peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }

    public class ResultadoDijkstra
    {
        public long Origen { get; }
        public Dictionary<long, double> Distancias { get; }
        public Dictionary<long, long> Previos { get; }

        public ResultadoDijkstra(long origen, Dictionary<long, double> distancias, Dictionary<long, long> previos)
        {
            Origen = origen;
            Distancias = distancias;
            Previos = previos;
        }

        public double DistanciaA(long nodo)
        {
            if (Distancias.ContainsKey(nodo))
            {
                return Distancias[nodo];
            }
            return double.PositiveInfinity;
        }
    }

    public class Grafo
    {
        private readonly Dictionary<long, Lista<Arista>> _adyacencia = new Dictionary<long, Lista<Arista>>();

        public void AgregarNodo(long id)
        {
            if (!_adyacencia.ContainsKey(id))
                _adyacencia[id] = new Lista<Arista>();
        }

        public void AgregarArista(long a, long b, double peso)
        {
            if (peso < 0) throw new ArgumentException("La distancia de una vía no puede ser negativa.");
            AgregarNodo(a);
            AgregarNodo(b);
            _adyacencia[a].Add(new Arista(b, peso));
            _adyacencia[b].Add(new Arista(a, peso));
        }

        public bool ContieneNodo(long id)
        {
            return _adyacencia.ContainsKey(id);
        }

        public ResultadoDijkstra Dijkstra(long origen)
        {
            if (!ContieneNodo(origen))
                throw new ArgumentException($"El punto {origen} no existe en el grafo.");

            var distancias = new Dictionary<long, double>();
            var previos = new Dictionary<long, long>();
            foreach (long nodo in _adyacencia.Keys)
                distancias[nodo] = double.PositiveInfinity;
            distancias[origen] = 0;

            var cola = new ColaPrioridad<long>();
            cola.Encolar(origen, 0);

            while (!cola.IsEmpty)
            {
                long u = cola.Desencolar(out double distU);
                if (distU > distancias[u]) continue;

                foreach (Arista arista in _adyacencia[u])
                {
                    double nueva = distU + arista.Peso;
                    if (nueva < distancias[arista.Destino])
                    {
                        distancias[arista.Destino] = nueva;
                        previos[arista.Destino] = u;
                        cola.Encolar(arista.Destino, nueva);
                    }
                }
            }
            return new ResultadoDijkstra(origen, distancias, previos);
        }

        public static Lista<long> ReconstruirCamino(ResultadoDijkstra resultado, long destino)
        {
            var camino = new Lista<long>();
            if (double.IsInfinity(resultado.DistanciaA(destino))) return camino;

            var pila = new Stack<long>();
            long actual = destino;
            pila.Push(actual);
            while (actual != resultado.Origen)
            {
                actual = resultado.Previos[actual];
                pila.Push(actual);
            }
            while (pila.Count > 0)
                camino.Add(pila.Pop());
            return camino;
        }
    }
}
