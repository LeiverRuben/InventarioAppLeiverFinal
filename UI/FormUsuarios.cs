using ENTITIES;
using SERVICES;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormUsuarios : Form
    {
        public Usuario Usuario { get; private set; }

        public FormUsuarios()
        {
            InitializeComponent();
        }

        public FormUsuarios(Usuario usuario) : this()
        {
            Usuario = usuario;
            if (usuario != null)
            {
                txtUsuario.Text = usuario.usuario;
                txtNombre.Text = usuario.nombre;
                txtPassword.Text = usuario.password;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var usuarioTxt = txtUsuario.Text?.Trim();
            var nombre = txtNombre.Text?.Trim();
            var password = txtPassword.Text;

            // Validaciones más estrictas
            if (string.IsNullOrWhiteSpace(usuarioTxt) || usuarioTxt.Length < 3)
            {
                MessageBox.Show("Usuario requerido y debe tener al menos 3 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                MessageBox.Show("Contraseña requerida y debe tener al menos 6 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrWhiteSpace(nombre) && nombre.Length > 100)
            {
                MessageBox.Show("Nombre demasiado largo (max 100 caracteres).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Usuario == null) Usuario = new Usuario();
            Usuario.usuario = usuarioTxt;
            Usuario.nombre = nombre;
            Usuario.password = password;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
