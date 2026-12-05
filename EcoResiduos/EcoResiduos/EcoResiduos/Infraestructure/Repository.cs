using EcoResiduos.Contracts;
using EcoResiduos.DynamicStructure;
using EcoResiduos.Exceptions;
using EcoResiduos.Persistence;

namespace EcoResiduos.Infraestructure
{
    
   
    public class Repository<T, E> : IRepository<T, E>, IUnitOfWork
        where T : class, IFactory<T>, IEntity<E>, ISerialize<T>
        where E : notnull
    {
        private readonly Lista<T> _cache;
        private readonly Dictionary<E, T> _indice = new Dictionary<E, T>();
        private readonly DataStore<T> _store;

        public Repository(string path, string? encabezado = null)
        {
            _store = new DataStore<T>(path, encabezado);
            _cache = _store.LoadAll();
            foreach (T entidad in _cache)
            {
                if (_indice.ContainsKey(entidad.Id))
                    throw new DatosInvalidosException($"El archivo {Path.GetFileName(path)} tiene el Id {entidad.Id} repetido.");
                _indice[entidad.Id] = entidad;
            }
        }

        public int Count
        {
            get { return _cache.Count; }
        }

        /// <summary>
        /// Contador de cambios: sube cada vez que se agrega, actualiza o elimina un registro.
        /// El mapa lo usa para saber si los datos cambiaron mientras estaba en otra ventana.
        /// </summary>
        public int Version { get; private set; }

        public void Add(T entity)
        {
            if (_indice.ContainsKey(entity.Id))
                throw new ValidacionException($"Ya existe un registro con el Id {entity.Id}.");
            _cache.Add(entity);
            _indice[entity.Id] = entity;
            Version++;
        }

        public void Update(T entity)
        {
            // Búsqueda lineal de la posición del registro con ese Id
            int posicion = -1;
            int i = 0;
            foreach (T dato in _cache)
            {
                if (dato.Id.Equals(entity.Id))
                {
                    posicion = i;
                    break;
                }
                i++;
            }
            if (posicion == -1)
                throw new ValidacionException($"No existe un registro con el Id {entity.Id}.");
            _cache.Set(posicion, entity);
            _indice[entity.Id] = entity;
            Version++;
        }

        public void Delete(E id)
        {
            if (!_indice.ContainsKey(id))
                throw new ValidacionException($"No existe un registro con el Id {id}.");
            _cache.Delete(_indice[id]);
            _indice.Remove(id);
            Version++;
        }

        public bool Exist(E id)
        {
            return _indice.ContainsKey(id);
        }

        public T? GetById(E id)
        {
            if (_indice.ContainsKey(id))
            {
                return _indice[id];
            }
            return null;
        }

        public Lista<T> GetAll()
        {
            return _cache;
        }

        public void Commit()
        {
            _store.SaveAll(_cache);
        }

        public Task CommitAsync()
        {
            return _store.SaveAllAsync(_cache);
        }
    }
}
