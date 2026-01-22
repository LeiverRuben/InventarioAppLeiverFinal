using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENTITIES;

namespace SERVICES
{
    public class AuthService
    {
        private readonly List<Usuario> _users;

        public AuthService()
        {
            _users = new List<Usuario>
            {
                new Usuario { id = 1, usuario = "admin", password = "admin", nombre = "Administrador" }
            };
        }

        public Task<Usuario> AuthenticateAsync(string usuario, string password)
        {
            var u = _users.FirstOrDefault(x => x.usuario == usuario && x.password == password);
            return Task.FromResult(u);
        }

        public Task<Usuario> RegisterAsync(Usuario usuario)
        {
            usuario.id = _users.Any() ? _users.Max(x => x.id) + 1 : 1;
            _users.Add(usuario);
            return Task.FromResult(usuario);
        }

        public Task<List<Usuario>> GetAllAsync()
        {
            return Task.FromResult(_users.ToList());
        }
    }
}
