using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENTITIES;

namespace SERVICES
{
    public class ProductoService : IRepository<Producto>
    {
        private readonly List<Producto> _store;

        public ProductoService(CategoriaService categoriaService = null)
        {
            var catService = categoriaService ?? new CategoriaService();
            var cat = catService.GetByIdAsync(1).Result ?? catService.GetAllAsync().Result.FirstOrDefault();

            _store = new List<Producto>
            {
                new Producto { id = 1, nombre = "Producto 1", precio = 100.0, stock = 10, categoria = cat },
                new Producto { id = 2, nombre = "Producto 2", precio = 200.0, stock = 5, categoria = cat },
                new Producto { id = 3, nombre = "Producto 3", precio = 300.0, stock = 2, categoria = cat }
            };
        }

        public Task<Producto> CreateAsync(Producto item)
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

        public Task<List<Producto>> GetAllAsync()
        {
            return Task.FromResult(_store.Select(p => p).ToList());
        }

        public Task<Producto> GetByIdAsync(int id)
        {
            var it = _store.FirstOrDefault(x => x.id == id);
            return Task.FromResult(it);
        }

        public Task<Producto> UpdateAsync(Producto item)
        {
            var it = _store.FirstOrDefault(x => x.id == item.id);
            if (it == null) return Task.FromResult<Producto>(null);
            it.nombre = item.nombre;
            it.precio = item.precio;
            it.stock = item.stock;
            it.categoria = item.categoria;
            return Task.FromResult(it);
        }
    }
}
