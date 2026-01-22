using ENTITIES;
using SERVICES;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormCategoria : Form
    {
        public Categoria Categoria { get; private set; }

        public FormCategoria()
        {
            InitializeComponent();
        }

        public FormCategoria(Categoria categoria) : this()
        {
            Categoria = categoria;
            if (categoria != null)
            {
                txtNombre.Text = categoria.nombre;
                txtDescripcion.Text = categoria.descripcion;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text?.Trim();
            var descripcion = txtDescripcion.Text?.Trim();
            // Validaciones más estrictas
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length < 3)
            {
                MessageBox.Show("Nombre requerido y debe tener al menos 3 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrWhiteSpace(descripcion) && descripcion.Length > 250)
            {
                MessageBox.Show("Descripción demasiado larga (max 250 caracteres).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // (validación ya realizada arriba)

            if (Categoria == null) Categoria = new Categoria();
            Categoria.nombre = nombre;
            Categoria.descripcion = txtDescripcion.Text?.Trim();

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
