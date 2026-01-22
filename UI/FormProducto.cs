using System;
using System.Linq;
using System.Windows.Forms;
using SERVICES;
using ENTITIES;
using System.Threading.Tasks;

namespace UI
{
    public class FormProducto : Form
    {
        private TextBox txtNombre;
        private NumericUpDown nudPrecio;
        private NumericUpDown nudStock;
        private ComboBox cbCategoria;
        private Button btnOk;
        private Button btnCancel;

        private readonly CategoriaService _categoriaService;
        public Producto Producto { get; private set; }

        public FormProducto(CategoriaService categoriaService, Producto producto = null)
        {
            _categoriaService = categoriaService ?? new CategoriaService();
            Producto = producto != null ? CloneProducto(producto) : new Producto();
            InitializeComponent();
            Load += async (s, e) => await CargarCategoriasAsync();

            if (producto != null)
            {
                txtNombre.Text = producto.nombre;
                nudPrecio.Value = Convert.ToDecimal(producto.precio);
                nudStock.Value = producto.stock;
            }
        }

        private Producto CloneProducto(Producto p)
        {
            return new Producto
            {
                id = p.id,
                nombre = p.nombre,
                precio = p.precio,
                stock = p.stock,
                categoria = p.categoria
            };
        }

        private void InitializeComponent()
        {
            this.txtNombre = new TextBox { Left = 120, Top = 20, Width = 240 };
            this.nudPrecio = new NumericUpDown { Left = 120, Top = 60, Width = 120, DecimalPlaces = 2, Maximum = 1000000 };
            this.nudStock = new NumericUpDown { Left = 120, Top = 100, Width = 120, Maximum = 1000000 };
            this.cbCategoria = new ComboBox { Left = 120, Top = 140, Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            this.btnOk = new Button { Text = "Aceptar", Left = 200, Width = 80, Top = 190, DialogResult = DialogResult.OK };
            this.btnCancel = new Button { Text = "Cancelar", Left = 290, Width = 80, Top = 190, DialogResult = DialogResult.Cancel };

            this.Controls.Add(new Label { Text = "Nombre", Left = 20, Top = 22 });
            this.Controls.Add(txtNombre);
            this.Controls.Add(new Label { Text = "Precio", Left = 20, Top = 62 });
            this.Controls.Add(nudPrecio);
            this.Controls.Add(new Label { Text = "Stock", Left = 20, Top = 102 });
            this.Controls.Add(nudStock);
            this.Controls.Add(new Label { Text = "Categoría", Left = 20, Top = 142 });
            this.Controls.Add(cbCategoria);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.ClientSize = new System.Drawing.Size(400, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            btnOk.Click += BtnOk_Click;
        }

        private async Task CargarCategoriasAsync()
        {
            var lista = await _categoriaService.GetAllAsync();
            cbCategoria.DataSource = lista.ToList();
            cbCategoria.DisplayMember = "nombre";
            cbCategoria.ValueMember = "id";

            if (Producto?.categoria != null)
            {
                cbCategoria.SelectedItem = lista.FirstOrDefault(c => c.id == Producto.categoria.id);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Producto.nombre = txtNombre.Text.Trim();
            Producto.precio = Convert.ToDouble(nudPrecio.Value);
            Producto.stock = Convert.ToInt32(nudStock.Value);
            Producto.categoria = cbCategoria.SelectedItem as Categoria;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}