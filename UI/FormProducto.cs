using ENTITIES;
using SERVICES;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class FormProducto : Form
    {
        public Producto Producto { get; private set; }
        private readonly CategoriaService _categoriaService;
        private List<Categoria> _categorias;

        // Nuevo
        public FormProducto(CategoriaService categoriaService)
        {
            InitializeComponent();
            _categoriaService = categoriaService;
            _categorias = _categoriaService.GetAllAsync().Result;
            LoadCategorias();
        }

        // Editar
        public FormProducto(Producto producto, CategoriaService categoriaService) : this(categoriaService)
        {
            Producto = producto;
            txtNombre.Text = producto.nombre;
            txtPrecio.Text = producto.precio.ToString();
            txtStock.Text = producto.stock.ToString();
            if (producto.categoria != null)
                cbCategoria.SelectedItem = _categorias.Find(c => c.id == producto.categoria.id);
        }

        private void LoadCategorias()
        {
            cbCategoria.DisplayMember = "nombre";
            cbCategoria.ValueMember = "id";
            cbCategoria.DataSource = null;
            cbCategoria.DataSource = _categorias;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text?.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Nombre requerido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtPrecio.Text, out double precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Stock inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var categoria = cbCategoria.SelectedItem as Categoria;

            if (Producto == null) Producto = new Producto();

            Producto.nombre = nombre;
            Producto.precio = precio;
            Producto.stock = stock;
            Producto.categoria = categoria;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private async void btnAddCategoria_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCategoria())
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var nueva = frm.Categoria;
                if (nueva == null) return;
                // Agregar a servicio y recargar combo (usar await)
                await _categoriaService.CreateAsync(nueva);
                var updated = await _categoriaService.GetAllAsync();
                _categorias = updated;
                // resetear datasource para forzar refresh
                cbCategoria.DataSource = null;
                cbCategoria.DisplayMember = "nombre";
                cbCategoria.ValueMember = "id";
                cbCategoria.DataSource = _categorias;
                cbCategoria.SelectedItem = _categorias.Find(c => c.id == nueva.id);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
