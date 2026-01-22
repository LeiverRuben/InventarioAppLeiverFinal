using SERVICES;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ENTITIES;

namespace UI
{
    public partial class FormInicio : Form
    {
        private CategoriaService _categoriaService;
        private ProductoService _productoService;
        private APIService _apiService;
        private AuthService _authService;

        public FormInicio()
        {
            InitializeComponent();
            this.Load += FormInicio_Load;
        }

        // Nueva sobrecarga: recibir AuthService (inyección simple)
        public FormInicio(AuthService authService) : this()
        {
            _authService = authService;
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;
        }

        private void EnsureRuntimeInitialized()
        {
            if (IsInDesignMode()) return;
            if (_categoriaService != null && _productoService != null) return;

            // Usar la instancia de AuthService si fue proporcionada; si no, crear una nueva
            if (_authService == null) _authService = new AuthService();
            _apiService = new APIService(_authService);

            _categoriaService = new CategoriaService();
            _productoService = new ProductoService(_apiService);

            // Suscribir eventos solo si los controles existen (evita NRE en diseñador)
            try
            {
                // Productos
                if (btnProdEliminar != null) btnProdEliminar.Click += BtnProdEliminar_Click;
                if (btnProdRefrescar != null) btnProdRefrescar.Click += BtnProdRefrescar_Click;
                if (btnProdNuevo != null) btnProdNuevo.Click += BtnProdNuevo_Click;
                if (btnProdEditar != null) btnProdEditar.Click += BtnProdEditar_Click;
                // Categorias
                if (btnCatNuevo != null) btnCatNuevo.Click += BtnCatNuevo_Click;
                if (btnCatEditar != null) btnCatEditar.Click += BtnCatEditar_Click;
                if (btnCatEliminar != null) btnCatEliminar.Click += BtnCatEliminar_Click;
                if (btnCatRefrescar != null) btnCatRefrescar.Click += BtnCatRefrescar_Click;
                // Usuarios
                if (btnUserNuevo != null) btnUserNuevo.Click += BtnUserNuevo_Click;
                if (btnUserEditar != null) btnUserEditar.Click += BtnUserEditar_Click;
                if (btnUserEliminar != null) btnUserEliminar.Click += BtnUserEliminar_Click;
                if (btnUserRefrescar != null) btnUserRefrescar.Click += BtnUserRefrescar_Click;
            }
            catch
            {
                // Silenciar errores en diseño
            }
        }

        private async void FormInicio_Load(object sender, EventArgs e)
        {
            EnsureRuntimeInitialized();
            if (IsInDesignMode()) return;

            try
            {
                await CargarTodoAsync();
                // cargar categorias y usuarios al inicio
                await CargarCategoriasAsync();
                await CargarUsuariosAsync();
                // Suscribir handlers adicionales
                InitializeExtraHandlers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inicializando datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarTodoAsync()
        {
            await CargarProductosAsync();
        }

        private async Task CargarProductosAsync()
        {
            if (_productoService == null || dgvProductos == null) return;

            var lista = await _productoService.GetAllAsync();
            var data = lista.Select(p => new
            {
                id = p.id,
                nombre = p.nombre,
                precio = p.precio,
                stock = p.stock,
                categoria = p.categoria?.nombre
            }).ToList();

            // Reset datasource/columns to avoid duplicate columns
            dgvProductos.DataSource = null;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.Columns.Clear();
            var colId = new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "id", HeaderText = "Id", DataPropertyName = "id" };
            colId.Visible = false;
            dgvProductos.Columns.Add(colId);
            dgvProductos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "nombre", HeaderText = "Nombre", DataPropertyName = "nombre" });
            dgvProductos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "precio", HeaderText = "Precio", DataPropertyName = "precio" });
            dgvProductos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "stock", HeaderText = "Stock", DataPropertyName = "stock" });
            dgvProductos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "categoria", HeaderText = "Categoría", DataPropertyName = "categoria" });
            dgvProductos.DataSource = data;
        }

        private async Task CargarCategoriasAsync()
        {
            if (_categoriaService == null || dgvCategorias == null) return;
            var lista = await _categoriaService.GetAllAsync();
            var data = lista.Select(c => new { id = c.id, nombre = c.nombre, descripcion = c.descripcion }).ToList();

            // Evitar columnas duplicadas: resetear datasource y columnas antes de crear columnas programáticas
            dgvCategorias.DataSource = null;
            dgvCategorias.AutoGenerateColumns = false;
            dgvCategorias.Columns.Clear();

            var colId = new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "id", HeaderText = "Id", DataPropertyName = "id" };
            colId.Visible = false;
            dgvCategorias.Columns.Add(colId);
            dgvCategorias.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "nombre", HeaderText = "Nombre", DataPropertyName = "nombre" });
            dgvCategorias.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "descripcion", HeaderText = "Descripción", DataPropertyName = "descripcion" });

            dgvCategorias.DataSource = data;
        }

        private async Task CargarUsuariosAsync()
        {
            if (_authService == null || dgvUsuarios == null) return;
            var lista = await _authService.GetAllAsync();
            var data = lista.Select(u => new { id = u.id, usuario = u.usuario, nombre = u.nombre }).ToList();

            // Evitar columnas duplicadas: resetear datasource y desactivar auto-generate
            dgvUsuarios.DataSource = null;
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();

            var colId = new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "id", HeaderText = "Id", DataPropertyName = "id" };
            colId.Visible = false;
            dgvUsuarios.Columns.Add(colId);
            dgvUsuarios.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "usuario", HeaderText = "Usuario", DataPropertyName = "usuario" });
            dgvUsuarios.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "nombre", HeaderText = "Nombre", DataPropertyName = "nombre" });

            dgvUsuarios.DataSource = data;
        }

        // Double click handlers para editar desde grids
        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BtnProdEditar_Click(sender, EventArgs.Empty);
        }

        private void dgvCategorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BtnCatEditar_Click(sender, EventArgs.Empty);
        }

        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BtnUserEditar_Click(sender, EventArgs.Empty);
        }

        // Productos: Nuevo
        private async void BtnProdNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormProducto(_categoriaService))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var nuevo = frm.Producto;
                if (nuevo == null) return;
                await _productoService.CreateAsync(nuevo);
                await CargarProductosAsync();
            }
        }

        // Categorias: Editar
        private async void BtnCatEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias?.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["id"].Value);
            var cat = await _categoriaService.GetByIdAsync(id);
            if (cat == null) return;
            using (var frm = new FormCategoria(cat))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var actualizado = frm.Categoria;
                if (actualizado == null) return;
                await _categoriaService.UpdateAsync(actualizado);
                await CargarCategoriasAsync();
            }
        }

        // Categorias: Eliminar
        private async void BtnCatEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias?.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["id"].Value);
            var ok = MessageBox.Show("¿Eliminar categoría seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            await _categoriaService.DeleteAsync(id);
            await CargarCategoriasAsync();
        }

        private async void BtnCatRefrescar_Click(object sender, EventArgs e) => await CargarCategoriasAsync();

        // Usuarios: Editar
        private async void BtnUserEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios?.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["id"].Value);
            var lista = await _authService.GetAllAsync();
            var u = lista.FirstOrDefault(x => x.id == id);
            if (u == null) return;
            using (var frm = new FormUsuarios(u))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var actualizado = frm.Usuario;
                if (actualizado == null) return;
                // En mock, no hay Update, así que eliminamos y registramos nuevo o reemplazamos por id
                // Implementación simple: no cambia el id en AuthService mock
                await _authService.RegisterAsync(actualizado);
                await CargarUsuariosAsync();
            }
        }

        // Usuarios: Eliminar
        private async void BtnUserEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios?.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["id"].Value);
            var ok = MessageBox.Show("¿Eliminar usuario seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            // AuthService mock no tiene DeleteAsync, aviso al usuario
            MessageBox.Show("El servicio de autenticación mock no soporta eliminación.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarUsuariosAsync();
        }

        private async void BtnUserRefrescar_Click(object sender, EventArgs e) => await CargarUsuariosAsync();

        // Productos: Editar
        private async void BtnProdEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos?.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["id"].Value);
            var prod = await _productoService.GetByIdAsync(id);
            if (prod == null) return;
            using (var frm = new FormProducto(prod, _categoriaService))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var actualizado = frm.Producto;
                if (actualizado == null) return;
                await _productoService.UpdateAsync(actualizado);
                await CargarProductosAsync();
            }
        }

        // Productos: Eliminar
        private async void BtnProdEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos?.CurrentRow == null) return;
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
            using (var frm = new FormCategoria())
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var nuevo = frm.Categoria;
                if (nuevo == null) return;
                await _categoriaService.CreateAsync(nuevo);
                // No recargamos productos explícitamente, pero podrían depender de categorias
            }
        }

        // Usuarios: Nuevo (registro)
        private async void BtnUserNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormUsuarios())
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                var u = frm.Usuario;
                if (u == null) return;
                // Usar AuthService para registrar
                if (_auth_service_register_available())
                {
                    await _authService.RegisterAsync(u);
                    MessageBox.Show("Usuario registrado (mock).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("AuthService no disponible.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool _auth_service_register_available()
        {
            return _authService != null;
        }
        
        // Suscribir eventos adicionales después de Initialize
        private void InitializeExtraHandlers()
        {
            try
            {
                if (btnCatEditar != null) btnCatEditar.Click += BtnCatEditar_Click;
                if (btnCatEliminar != null) btnCatEliminar.Click += BtnCatEliminar_Click;
                if (btnCatRefrescar != null) btnCatRefrescar.Click += BtnCatRefrescar_Click;
                if (btnUserEditar != null) btnUserEditar.Click += BtnUserEditar_Click;
                if (btnUserEliminar != null) btnUserEliminar.Click += BtnUserEliminar_Click;
                if (btnUserRefrescar != null) btnUserRefrescar.Click += BtnUserRefrescar_Click;
            }
            catch { }
        }
    }
}
