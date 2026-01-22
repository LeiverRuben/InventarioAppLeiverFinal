using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ENTITIES;
using Newtonsoft.Json;

namespace SERVICES
{
    public class APIService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public APIService(AuthService authService = null)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:3000/api/");
            _authService = authService;
        }

        private void AddAuthHeader()
        {
            if (_authService != null && !string.IsNullOrWhiteSpace(_authService.Token))
            {
                if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                    _httpClient.DefaultRequestHeaders.Remove("Authorization");
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _authService.Token);
            }
        }

        public async Task<List<Producto>> GetAllProductsAsync()
        {
            AddAuthHeader();
            var resp = await _httpClient.GetAsync("productos/listar");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Producto>>(json);
            return lista ?? new List<Producto>();
        }

        // backward-compatible
        public Task<List<Producto>> getAllProduct()
        {
            return GetAllProductsAsync();
        }

        public async Task<Producto> GetProductAsync(int id)
        {
            AddAuthHeader();
            var resp = await _httpClient.GetAsync($"productos/{id}");
            if (!resp.IsSuccessStatusCode) return null;
            var json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Producto>(json);
        }

        public async Task<Producto> CreateProductAsync(Producto producto)
        {
            AddAuthHeader();
            var payload = new
            {
                nombre = producto.nombre,
                precio = producto.precio,
                stock = producto.stock,
                categoriaId = producto.categoria?.id
            };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await _httpClient.PostAsync("productos/crear", content);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Producto>(json);
        }

        public async Task<Producto> UpdateProductAsync(Producto producto)
        {
            AddAuthHeader();
            var payload = new
            {
                nombre = producto.nombre,
                precio = producto.precio,
                stock = producto.stock,
                categoriaId = producto.categoria?.id
            };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await _httpClient.PutAsync($"productos/actualizar/{producto.id}", content);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Producto>(json);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            AddAuthHeader();
            var resp = await _httpClient.DeleteAsync($"productos/eliminar/{id}");
            return resp.IsSuccessStatusCode;
        }
    }
}
