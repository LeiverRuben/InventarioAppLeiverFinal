using System;
using System.Windows.Forms;
using SERVICES;

namespace UI
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var authService = new AuthService();

            // Mostrar formulario de login antes de iniciar la app
            using (var login = new FormLogin(authService))
            {
                var dr = login.ShowDialog();
                if (dr != DialogResult.OK)
                {
                    // Si el usuario cancela o falla el login, salir
                    return;
                }
            }

            // Iniciar la aplicación pasando la instancia de AuthService autenticada
            Application.Run(new FormInicio(authService));
        }
    }
}
