using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENTITIES;

namespace SERVICES
{
    public class CategoriaService : IRepository<Categoria>
    {
        private readonly List<Categoria> _store;

        public CategoriaService()
        {
            _store = new List<Categoria>
            {
                new Categoria { id = 1, nombre = "Accesorios", descripcion = "Accesorios tecnologicos" },
                new Categoria { id = 2, nombre = "Electronica", descripcion = "Dispositivos electronicos" }
            };
        }

        public Task<Categoria> CreateAsync(Categoria item)
        {
            item.id = _store.Any() ? _store.Max(x => x.id) + 1 : 1;
            _store.Add(item);
            return Task.FromResult(item);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var it = _store.FirstOrDefault(x => x.id == id);
            if (it == null) return Task.FromResult(false);
            _store.Remove(it);
            return Task.FromResult(true);
        }

        public Task<List<Categoria>> GetAllAsync()
        {
            return Task.FromResult(_store.ToList());
        }

        public Task<Categoria> GetByIdAsync(int id)
        {
            var it = _store.FirstOrDefault(x => x.id == id);
            return Task.FromResult(it);
        }

        public Task<Categoria> UpdateAsync(Categoria item)
        {
            var it = _store.FirstOrDefault(x => x.id == item.id);
            if (it == null) return Task.FromResult<Categoria>(null);
            it.nombre = item.nombre;
            it.descripcion = item.descripcion;
            return Task.FromResult(it);
        }
    }
}
