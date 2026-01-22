using ENTITIES;
using SERVICES;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly AuthService _authService;
        public Usuario UsuarioAutenticado { get; private set; }

        // Ahora recibe AuthService para permitir compartir token
        public FormLogin(AuthService authService)
        {
            InitializeComponent();
            _authService = authService ?? new AuthService();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            var usuario = txtUsuario.Text.Trim();
            var password = txtPassword.Text;
            var u = await _authService.AuthenticateAsync(usuario, password);
            if (u == null)
            {
                lblMensaje.Text = "Usuario o contraseña incorrecta";
                return;
            }

            // Guardar usuario autenticado y asignar un token mock (ajusta para token real)
            UsuarioAutenticado = u;
            _authService.Token = $"mock-token-{u.usuario}";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
