using System.Collections.Generic;
using System.Threading.Tasks;
using ENTITIES;
using System;

namespace SERVICES
{
    public class ProductoService : IRepository<Producto>
    {
        private readonly APIService _apiService;
        private readonly List<Producto> _fallbackStore;

        // Constructor que acepta un APIService (para inyección / test)
        public ProductoService(APIService apiService = null)
        {
            _apiService = apiService ?? new APIService();
            // Fallback local mínimo por si falla la API
            _fallbackStore = new List<Producto>();
        }

        public async Task<Producto> CreateAsync(Producto item)
        {
            try
            {
                var created = await _apiService.CreateProductAsync(item);
                return created;
            }
            catch
            {
                // Fallback local
                item.id = _fallbackStore.Count > 0 ? _fallbackStore[_fallbackStore.Count - 1].id + 1 : 1;
                _fallbackStore.Add(item);
                return await Task.FromResult(item);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                return await _apiService.DeleteProductAsync(id);
            }
            catch
            {
                var it = _fallbackStore.Find(x => x.id == id);
                if (it == null) return await Task.FromResult(false);
                _fallbackStore.Remove(it);
                return await Task.FromResult(true);
            }
        }

        public async Task<List<Producto>> GetAllAsync()
        {
            try
            {
                return await _apiService.GetAllProductsAsync();
            }
            catch
            {
                return await Task.FromResult(new List<Producto>(_fallbackStore));
            }
        }

        public async Task<Producto> GetByIdAsync(int id)
        {
            try
            {
                return await _apiService.GetProductAsync(id);
            }
            catch
            {
                var it = _fallbackStore.Find(x => x.id == id);
                return await Task.FromResult(it);
            }
        }

        public async Task<Producto> UpdateAsync(Producto item)
        {
            try
            {
                return await _apiService.UpdateProductAsync(item);
            }
            catch
            {
                var it = _fallbackStore.Find(x => x.id == item.id);
                if (it == null) return await Task.FromResult<Producto>(null);
                it.nombre = item.nombre;
                it.precio = item.precio;
                it.stock = item.stock;
                it.categoria = item.categoria;
                return await Task.FromResult(it);
            }
        }
    }
}