using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SERVICES;
using ENTITIES;

namespace UI
{
    public partial class FormInicio : Form
    {
        private readonly CategoriaService _categoriaService;
        private readonly ProductoService _productoService;

        public FormInicio()
        {
            InitializeComponent();

            _categoriaService = new CategoriaService();
            _producto_service_initializer();

            // asignar eventos (si el diseñador no los asigna)
            btnProdNuevo.Click += BtnProdNuevo_Click;
            btnProdEditar.Click += BtnProdEditar_Click;
            btnProdEliminar.Click += BtnProdEliminar_Click;
            btnProdRefrescar.Click += BtnProdRefrescar_Click;

            btnCatNuevo.Click += BtnCatNuevo_Click;
            btnCatEditar.Click += BtnCatEditar_Click;
            btnCatEliminar.Click += BtnCatEliminar_Click;
            btnCatRefrescar.Click += BtnCatRefrescar_Click;

            this.Load += FormInicio_Load;
        }

        // inicializa producto service usando la misma instancia de categoria
        private void _producto_service_initializer()
        {
            _productoService = new ProductoService(_categoriaService);
        }

        private async void FormInicio_Load(object sender, EventArgs e)
        {
            await CargarTodoAsync();
        }

        private async Task CargarTodoAsync()
        {
            await CargarProductosAsync();
            await CargarCategoriasAsync();
        }

        private async Task CargarProductosAsync()
        {
            var lista = await _productoService.GetAllAsync();
            dgvProductos.DataSource = lista.Select(p => new
            {
                p.id,
                p.nombre,
                p.precio,
                p.stock,
                Categoria = p.categoria?.nombre
            }).ToList();
        }

        private async Task CargarCategoriasAsync()
        {
            var lista = await _categoriaService.GetAllAsync();
            dgvCategorias.DataSource = lista.Select(c => new
            {
                c.id,
                c.nombre,
                c.descripcion
            }).ToList();
        }

        // Productos: Nuevo
        private async void BtnProdNuevo_Click(object sender, EventArgs e)
        {
            using (var f = new FormProducto(_categoriaService))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await _productoService.CreateAsync(f.Producto);
                    await CargarProductosAsync();
                }
            }
        }

        // Productos: Editar
        private async void BtnProdEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["id"].Value);
            var prod = await _productoService.GetByIdAsync(id);
            if (prod == null) return;

            using (var f = new FormProducto(_categoriaService, prod))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await _productoService.UpdateAsync(f.Producto);
                    await CargarProductosAsync();
                }
            }
        }

        // Productos: Eliminar
        private async void BtnProdEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["id"].Value);
            var ok = MessageBox.Show("¿Eliminar producto seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            await _productoService.DeleteAsync(id);
            await CargarProductosAsync();
        }

        private async void BtnProdRefrescar_Click(object sender, EventArgs e) => await CargarProductosAsync();

        // Categorias: Nuevo
        private async void BtnCatNuevo_Click(object sender, EventArgs e)
        {
            using (var f = new FormCategoria())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await _categoriaService.CreateAsync(f.Categoria);
                    await CargarCategoriasAsync();
                }
            }
        }

        // Categorias: Editar
        private async void BtnCatEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["id"].Value);
            var cat = await _categoria_service_getbyid(id);
            if (cat == null) return;

            using (var f = new FormCategoria(cat))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await _categoriaService.UpdateAsync(f.Categoria);
                    await CargarCategoriasAsync();
                }
            }
        }

        // Categorias: Eliminar
        private async void BtnCatEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["id"].Value);
            var ok = MessageBox.Show("¿Eliminar categoría seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            await _categoriaService.DeleteAsync(id);
            await CargarCategoriasAsync();
        }

        private async void BtnCatRefrescar_Click(object sender, EventArgs e) => await CargarCategoriasAsync();

        // Helper para evitar warnings si cambia el nombre del método original
        private Task<Categoria> _categoria_service_getbyid(int id) => _categoriaService.GetByIdAsync(id);
    }
}