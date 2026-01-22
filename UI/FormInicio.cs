using ENTITIES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }
        private void CargarDatos()
        {
            using (var f = new FormProducto(_categoriaService))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await _categoriaService.UpdateAsync(f.Categoria);
                    await CargarCategoriasAsync();
                }
            }
        }
        private void FormInicio_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
}
}
