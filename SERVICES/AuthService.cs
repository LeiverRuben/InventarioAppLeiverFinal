using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ENTITIES;
using Newtonsoft.Json;

namespace SERVICES
{
    public class AuthService
    {
        private readonly List<Usuario> _users;

        // Token (opcional) para llamadas a API protegidas
        public string Token { get; set; }

        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _users = new List<Usuario>
            {
                new Usuario { id = 1, usuario = "admin", password = "admin", nombre = "Administrador" }
            };

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:3000/api/")
            };
        }

        /// <summary>
        /// Intenta autenticar contra la API (/auth/login). Si falla la llamada, intenta el mock local.
        /// En caso de éxito asigna <see cref="Token"/> si el servidor devuelve un token.
        /// </summary>
        public async Task<Usuario> AuthenticateAsync(string usuario, string password)
        {
            try
            {
                var payload = new { email = usuario, password = password };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var resp = await _httpClient.PostAsync("auth/login", content);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    try
                    {
                        var obj = JsonConvert.DeserializeObject<dynamic>(json);
                        string token = null;
                        try { token = obj.token; } catch { }
                        try { if (string.IsNullOrEmpty(token)) token = obj.accessToken; } catch { }
                        try { if (string.IsNullOrEmpty(token)) token = obj.jwt; } catch { }
                        if (!string.IsNullOrEmpty(token)) Token = token;

                        Usuario user = null;
                        try
                        {
                            if (obj.user != null)
                            {
                                user = JsonConvert.DeserializeObject<Usuario>(Convert.ToString(obj.user));
                            }
                        }
                        catch { }

                        if (user == null)
                        {
                            user = new Usuario { usuario = usuario, nombre = usuario };
                        }

                        return user;
                    }
                    catch
                    {
                        // ignore parse errors
                    }
                }
            }
            catch
            {
                // Ignorar errores de red y usar fallback mock
            }

            // Fallback local (mock)
            var u = _users.FirstOrDefault(x => x.usuario == usuario && x.password == password);
            return await Task.FromResult(u);
        }

        public async Task<Usuario> RegisterAsync(Usuario usuario)
        {
            // Intentar registrar contra API si está disponible
            try
            {
                var payload = new { nombre = usuario.nombre, email = usuario.usuario, password = usuario.password };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var resp = await _httpClient.PostAsync("auth/register", content);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    try
                    {
                        var created = JsonConvert.DeserializeObject<Usuario>(json);
                        if (created != null)
                        {
                            // asignar token si viene
                            try
                            {
                                var obj = JsonConvert.DeserializeObject<dynamic>(json);
                                string token = null;
                                try { token = obj.token; } catch { }
                                try { if (string.IsNullOrEmpty(token)) token = obj.accessToken; } catch { }
                                if (!string.IsNullOrEmpty(token)) Token = token;
                            }
                            catch { }

                            return created;
                        }
                    }
                    catch { }
                }
            }
            catch
            {
                // ignorar errores de red y usar fallback local
            }

            // Fallback local (mock)
            usuario.id = _users.Any() ? _users.Max(x => x.id) + 1 : 1;
            _users.Add(usuario);
            return await Task.FromResult(usuario);
        }

        public Task<List<Usuario>> GetAllAsync()
        {
            return Task.FromResult(_users.ToList());
        }
    }
}
