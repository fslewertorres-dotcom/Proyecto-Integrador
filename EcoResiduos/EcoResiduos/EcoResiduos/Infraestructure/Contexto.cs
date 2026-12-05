using EcoResiduos.Contracts;
using EcoResiduos.Domain;
using EcoResiduos.DynamicStructure;
using EcoResiduos.Exceptions;

namespace EcoResiduos.Infraestructure
{
    public sealed class Contexto
    {
        private static Contexto? _instancia;
        public static Contexto Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new Contexto(Path.Combine(AppContext.BaseDirectory, "Data"));
                return _instancia;
            }
        }

        public string CarpetaDatos { get; }
        public Repository<Usuario, long> Usuarios { get; }
        public Repository<PuntoRecoleccion, long> Puntos { get; }
        public Repository<Contenedor, long> Contenedores { get; }
        public Repository<Via, long> Vias { get; }
        public Repository<Recoleccion, long> Recolecciones { get; }

        public DateTime Reloj { get; set; }

        private readonly string _rutaReloj;

        private Contexto(string carpeta)
        {
            CarpetaDatos = carpeta;
            Directory.CreateDirectory(carpeta);
            Usuarios = new Repository<Usuario, long>(Ruta("usuarios.txt"), "# Id;Rol;NombreUsuario;NombreCompleto;HashSHA256");
            Puntos = new Repository<PuntoRecoleccion, long>(Ruta("puntos.txt"), "# Id;Nombre;Tipo;X(m);Y(m);CasasAtendidas");
            Contenedores = new Repository<Contenedor, long>(Ruta("contenedores.txt"), "# Id;PuntoId;TipoResiduo;CapacidadLitros;NivelLitros;TasaBaseLitrosHora");
            Vias = new Repository<Via, long>(Ruta("vias.txt"), "# Id;OrigenId;DestinoId;DistanciaMetros");
            Recolecciones = new Repository<Recoleccion, long>(Ruta("recolecciones.txt"), "# Id;ContenedorId;Fecha;Litros;OperarioId");
            _rutaReloj = Ruta("reloj.txt");
            Reloj = LeerReloj();
        }

        private string Ruta(string archivo)
        {
            return Path.Combine(CarpetaDatos, archivo);
        }

        private DateTime LeerReloj()
        {
            try
            {
                if (File.Exists(_rutaReloj))
                {
                    foreach (string linea in File.ReadLines(_rutaReloj))
                    {
                        if (!string.IsNullOrWhiteSpace(linea))
                        {
                            return Formato.LeerFecha(linea);
                        }
                    }
                }
            }
            catch (FormatException)
            {
            }
            return DateTime.Today.AddHours(7);
        }

        public Task GuardarRelojAsync()
        {
            return File.WriteAllTextAsync(_rutaReloj, Formato.Fecha(Reloj) + Environment.NewLine);
        }

        public async Task GuardarTodoAsync()
        {
            await Task.WhenAll(
                Usuarios.CommitAsync(),
                Puntos.CommitAsync(),
                Contenedores.CommitAsync(),
                Vias.CommitAsync(),
                Recolecciones.CommitAsync(),
                GuardarRelojAsync());
        }

        public void GuardarTodo()
        {
            Usuarios.Commit();
            Puntos.Commit();
            Contenedores.Commit();
            Vias.Commit();
            Recolecciones.Commit();
            File.WriteAllText(_rutaReloj, Formato.Fecha(Reloj) + Environment.NewLine);
        }

        public Grafo ConstruirGrafo()
        {
            var grafo = new Grafo();
            foreach (PuntoRecoleccion p in Puntos.GetAll())
                grafo.AgregarNodo(p.Id);

            foreach (Via v in Vias.GetAll())
            {
                if (!Puntos.Exist(v.OrigenId) || !Puntos.Exist(v.DestinoId))
                    throw new DatosInvalidosException($"La vía {v.Id} conecta un punto que no existe ({v.OrigenId} - {v.DestinoId}).");
                grafo.AgregarArista(v.OrigenId, v.DestinoId, v.DistanciaMetros);
            }
            return grafo;
        }

        public PuntoRecoleccion ObtenerAcopio()
        {
            foreach (PuntoRecoleccion p in Puntos.GetAll())
            {
                if (p.Tipo == TipoPunto.Acopio)
                {
                    return p;
                }
            }
            throw new DatosInvalidosException("No hay ningún punto de tipo Acopio en puntos.txt.");
        }

        public Lista<Contenedor> ContenedoresDe(long puntoId)
        {
            var resultado = new Lista<Contenedor>();
            foreach (Contenedor c in Contenedores.GetAll())
                if (c.PuntoId == puntoId) resultado.Add(c);
            return resultado;
        }

        public string Describir(Contenedor c)
        {
            PuntoRecoleccion? p = Puntos.GetById(c.PuntoId);
            string punto;
            if (p == null)
                punto = "Punto " + c.PuntoId;
            else
                punto = p.Nombre;
            return punto + " · " + Formato.Nombre(c.Tipo);
        }

        public static long SiguienteId<T>(Lista<T> lista) where T : IEntity<long>
        {
            long mayor = 0;
            foreach (T e in lista)
                if (e.Id > mayor) mayor = e.Id;
            return mayor + 1;
        }
    }
}
