using System;

namespace ENTITIES
{
    public class Usuario
    {
        public Usuario() { }
        public int id { get; set; } 
        public string usuario { get; set; }
        public string password { get; set; } // Solo demo: en producción usar hash + salt
        public string nombre { get; set; }

        public override string ToString()
        {
            return $"{nombre} ({usuario})";
        }
    }
}
