using System;
using System.Windows.Forms;
using ENTITIES;

namespace UI
{
    public class FormCategoria : Form
    {
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private Button btnOk;
        private Button btnCancel;

        public Categoria Categoria { get; private set; }

        public FormCategoria(Categoria categoria = null)
        {
            Categoria = categoria ?? new Categoria();
            InitializeComponent();

            if (categoria != null)
            {
                txtNombre.Text = categoria.nombre;
                txtDescripcion.Text = categoria.descripcion;
            }
        }

        private void InitializeComponent()
        {
            this.txtNombre = new TextBox { Left = 120, Top = 20, Width = 260 };
            this.txtDescripcion = new TextBox { Left = 120, Top = 60, Width = 260, Height = 80, Multiline = true };
            this.btnOk = new Button { Text = "Aceptar", Left = 200, Width = 80, Top = 160, DialogResult = DialogResult.OK };
            this.btnCancel = new Button { Text = "Cancelar", Left = 290, Width = 80, Top = 160, DialogResult = DialogResult.Cancel };

            this.Controls.Add(new Label { Text = "Nombre", Left = 20, Top = 24 });
            this.Controls.Add(txtNombre);
            this.Controls.Add(new Label { Text = "Descripción", Left = 20, Top = 64 });
            this.Controls.Add(txtDescripcion);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.ClientSize = new System.Drawing.Size(420, 210);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            btnOk.Click += BtnOk_Click;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Categoria.nombre = txtNombre.Text.Trim();
            Categoria.descripcion = txtDescripcion.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}