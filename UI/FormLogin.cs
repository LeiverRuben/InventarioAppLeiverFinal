using System;
using System.Windows.Forms;
using SERVICES;
using ENTITIES;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly AuthService _authService;
        public Usuario UsuarioAutenticado { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            _authService = new AuthService();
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
            UsuarioAutenticado = u;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
