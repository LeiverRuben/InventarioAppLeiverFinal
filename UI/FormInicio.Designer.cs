using System.Windows.Forms;

namespace UI
{
    partial class FormInicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.productoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnProdNuevo = new System.Windows.Forms.Button();
            this.btnProdEditar = new System.Windows.Forms.Button();
            this.btnProdEliminar = new System.Windows.Forms.Button();
            this.btnProdRefrescar = new System.Windows.Forms.Button();
            this.btnCatNuevo = new System.Windows.Forms.Button();
            this.btnUserNuevo = new System.Windows.Forms.Button();
            this.dgvCategorias = new System.Windows.Forms.DataGridView();
            this.btnCatEditar = new System.Windows.Forms.Button();
            this.btnCatEliminar = new System.Windows.Forms.Button();
            this.btnCatRefrescar = new System.Windows.Forms.Button();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.btnUserEditar = new System.Windows.Forms.Button();
            this.btnUserEliminar = new System.Windows.Forms.Button();
            this.btnUserRefrescar = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageProductos = new System.Windows.Forms.TabPage();
            this.toolStripProducts = new System.Windows.Forms.ToolStrip();
            this.tsbProdNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbProdEditar = new System.Windows.Forms.ToolStripButton();
            this.tsbProdEliminar = new System.Windows.Forms.ToolStripButton();
            this.tsbProdRefrescar = new System.Windows.Forms.ToolStripButton();
            this.tabPageCategorias = new System.Windows.Forms.TabPage();
            this.toolStripCategories = new System.Windows.Forms.ToolStrip();
            this.tsbCatNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbCatEditar = new System.Windows.Forms.ToolStripButton();
            this.tsbCatEliminar = new System.Windows.Forms.ToolStripButton();
            this.tsbCatRefrescar = new System.Windows.Forms.ToolStripButton();
            this.tabPageUsuarios = new System.Windows.Forms.TabPage();
            this.toolStripUsers = new System.Windows.Forms.ToolStrip();
            this.tsbUserNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbUserEditar = new System.Windows.Forms.ToolStripButton();
            this.tsbUserEliminar = new System.Windows.Forms.ToolStripButton();
            this.tsbUserRefrescar = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.tabControlMain.SuspendLayout();
            this.tabPageProductos.SuspendLayout();
            this.toolStripProducts.SuspendLayout();
            this.tabPageCategorias.SuspendLayout();
            this.toolStripCategories.SuspendLayout();
            this.tabPageUsuarios.SuspendLayout();
            this.toolStripUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProductos
            // 
            this.dgvProductos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(8, 32);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.RowHeadersWidth = 51;
            this.dgvProductos.RowTemplate.Height = 24;
            this.dgvProductos.Size = new System.Drawing.Size(770, 360);
            this.dgvProductos.TabIndex = 0;
            this.dgvProductos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellDoubleClick);
            // 
            // productoBindingSource
            // 
            this.productoBindingSource.DataSource = typeof(ENTITIES.Producto);
            // 
            // btnProdNuevo
            // 
            this.btnProdNuevo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProdNuevo.Location = new System.Drawing.Point(560, 6);
            this.btnProdNuevo.Name = "btnProdNuevo";
            this.btnProdNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnProdNuevo.TabIndex = 1;
            this.btnProdNuevo.Text = "Nuevo Producto";
            this.btnProdNuevo.UseVisualStyleBackColor = true;
            this.btnProdNuevo.Visible = false;
            // 
            // btnProdEditar
            // 
            this.btnProdEditar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProdEditar.Location = new System.Drawing.Point(640, 6);
            this.btnProdEditar.Name = "btnProdEditar";
            this.btnProdEditar.Size = new System.Drawing.Size(75, 23);
            this.btnProdEditar.TabIndex = 2;
            this.btnProdEditar.Text = "Editar Producto";
            this.btnProdEditar.UseVisualStyleBackColor = true;
            this.btnProdEditar.Visible = false;
            // 
            // btnProdEliminar
            // 
            this.btnProdEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProdEliminar.Location = new System.Drawing.Point(560, 38);
            this.btnProdEliminar.Name = "btnProdEliminar";
            this.btnProdEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnProdEliminar.TabIndex = 3;
            this.btnProdEliminar.Text = "Eliminar Producto";
            this.btnProdEliminar.UseVisualStyleBackColor = true;
            this.btnProdEliminar.Visible = false;
            // 
            // btnProdRefrescar
            // 
            this.btnProdRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProdRefrescar.Location = new System.Drawing.Point(640, 38);
            this.btnProdRefrescar.Name = "btnProdRefrescar";
            this.btnProdRefrescar.Size = new System.Drawing.Size(75, 23);
            this.btnProdRefrescar.TabIndex = 4;
            this.btnProdRefrescar.Text = "Refrescar Productos";
            this.btnProdRefrescar.UseVisualStyleBackColor = true;
            this.btnProdRefrescar.Visible = false;
            // 
            // btnCatNuevo
            // 
            this.btnCatNuevo.Location = new System.Drawing.Point(560, 6);
            this.btnCatNuevo.Name = "btnCatNuevo";
            this.btnCatNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnCatNuevo.TabIndex = 5;
            this.btnCatNuevo.Text = "Nueva Categoría";
            this.btnCatNuevo.UseVisualStyleBackColor = true;
            this.btnCatNuevo.Visible = false;
            // 
            // btnUserNuevo
            // 
            this.btnUserNuevo.Location = new System.Drawing.Point(560, 6);
            this.btnUserNuevo.Name = "btnUserNuevo";
            this.btnUserNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnUserNuevo.TabIndex = 6;
            this.btnUserNuevo.Text = "Usuarios";
            this.btnUserNuevo.UseVisualStyleBackColor = true;
            this.btnUserNuevo.Visible = false;
            // 
            // dgvCategorias
            // 
            this.dgvCategorias.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCategorias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategorias.Location = new System.Drawing.Point(8, 32);
            this.dgvCategorias.Name = "dgvCategorias";
            this.dgvCategorias.RowHeadersWidth = 51;
            this.dgvCategorias.RowTemplate.Height = 24;
            this.dgvCategorias.Size = new System.Drawing.Size(770, 360);
            this.dgvCategorias.TabIndex = 7;
            this.dgvCategorias.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategorias_CellDoubleClick);
            // 
            // btnCatEditar
            // 
            this.btnCatEditar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCatEditar.Location = new System.Drawing.Point(640, 6);
            this.btnCatEditar.Name = "btnCatEditar";
            this.btnCatEditar.Size = new System.Drawing.Size(75, 23);
            this.btnCatEditar.TabIndex = 8;
            this.btnCatEditar.Text = "Editar Categoría";
            this.btnCatEditar.UseVisualStyleBackColor = true;
            // 
            // btnCatEliminar
            // 
            this.btnCatEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCatEliminar.Location = new System.Drawing.Point(560, 38);
            this.btnCatEliminar.Name = "btnCatEliminar";
            this.btnCatEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnCatEliminar.TabIndex = 9;
            this.btnCatEliminar.Text = "Eliminar Categoría";
            this.btnCatEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCatRefrescar
            // 
            this.btnCatRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCatRefrescar.Location = new System.Drawing.Point(640, 38);
            this.btnCatRefrescar.Name = "btnCatRefrescar";
            this.btnCatRefrescar.Size = new System.Drawing.Size(75, 23);
            this.btnCatRefrescar.TabIndex = 10;
            this.btnCatRefrescar.Text = "Refrescar Categorías";
            this.btnCatRefrescar.UseVisualStyleBackColor = true;
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Location = new System.Drawing.Point(8, 32);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowHeadersWidth = 51;
            this.dgvUsuarios.RowTemplate.Height = 24;
            this.dgvUsuarios.Size = new System.Drawing.Size(770, 360);
            this.dgvUsuarios.TabIndex = 11;
            this.dgvUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellDoubleClick);
            // 
            // btnUserEditar
            // 
            this.btnUserEditar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUserEditar.Location = new System.Drawing.Point(640, 6);
            this.btnUserEditar.Name = "btnUserEditar";
            this.btnUserEditar.Size = new System.Drawing.Size(75, 23);
            this.btnUserEditar.TabIndex = 12;
            this.btnUserEditar.Text = "Editar Usuario";
            this.btnUserEditar.UseVisualStyleBackColor = true;
            // 
            // btnUserEliminar
            // 
            this.btnUserEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUserEliminar.Location = new System.Drawing.Point(560, 38);
            this.btnUserEliminar.Name = "btnUserEliminar";
            this.btnUserEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnUserEliminar.TabIndex = 13;
            this.btnUserEliminar.Text = "Eliminar Usuario";
            this.btnUserEliminar.UseVisualStyleBackColor = true;
            // 
            // btnUserRefrescar
            // 
            this.btnUserRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUserRefrescar.Location = new System.Drawing.Point(640, 38);
            this.btnUserRefrescar.Name = "btnUserRefrescar";
            this.btnUserRefrescar.Size = new System.Drawing.Size(75, 23);
            this.btnUserRefrescar.TabIndex = 14;
            this.btnUserRefrescar.Text = "Refrescar Usuarios";
            this.btnUserRefrescar.UseVisualStyleBackColor = true;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageProductos);
            this.tabControlMain.Controls.Add(this.tabPageCategorias);
            this.tabControlMain.Controls.Add(this.tabPageUsuarios);
            this.tabControlMain.Location = new System.Drawing.Point(8, 8);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(794, 500);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPageProductos
            // 
            this.tabPageProductos.Controls.Add(this.toolStripProducts);
            this.tabPageProductos.Controls.Add(this.dgvProductos);
            this.tabPageProductos.Location = new System.Drawing.Point(4, 25);
            this.tabPageProductos.Name = "tabPageProductos";
            this.tabPageProductos.Size = new System.Drawing.Size(786, 471);
            this.tabPageProductos.TabIndex = 0;
            // 
            // toolStripProducts
            // 
            this.toolStripProducts.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbProdNuevo,
            this.tsbProdEditar,
            this.tsbProdEliminar,
            this.tsbProdRefrescar});
            this.toolStripProducts.Location = new System.Drawing.Point(0, 0);
            this.toolStripProducts.Name = "toolStripProducts";
            this.toolStripProducts.Size = new System.Drawing.Size(786, 27);
            this.toolStripProducts.TabIndex = 20;
            this.toolStripProducts.Text = "toolStripProducts";
            // 
            // tsbProdNuevo
            // 
            this.tsbProdNuevo.Name = "tsbProdNuevo";
            this.tsbProdNuevo.Size = new System.Drawing.Size(56, 24);
            this.tsbProdNuevo.Text = "Nuevo";
            this.tsbProdNuevo.Click += new System.EventHandler(this.BtnProdNuevo_Click);
            // 
            // tsbProdEditar
            // 
            this.tsbProdEditar.Name = "tsbProdEditar";
            this.tsbProdEditar.Size = new System.Drawing.Size(52, 24);
            this.tsbProdEditar.Text = "Editar";
            this.tsbProdEditar.Click += new System.EventHandler(this.BtnProdEditar_Click);
            // 
            // tsbProdEliminar
            // 
            this.tsbProdEliminar.Name = "tsbProdEliminar";
            this.tsbProdEliminar.Size = new System.Drawing.Size(67, 24);
            this.tsbProdEliminar.Text = "Eliminar";
            this.tsbProdEliminar.Click += new System.EventHandler(this.BtnProdEliminar_Click);
            // 
            // tsbProdRefrescar
            // 
            this.tsbProdRefrescar.Name = "tsbProdRefrescar";
            this.tsbProdRefrescar.Size = new System.Drawing.Size(74, 24);
            this.tsbProdRefrescar.Text = "Refrescar";
            this.tsbProdRefrescar.Click += new System.EventHandler(this.BtnProdRefrescar_Click);
            // 
            // tabPageCategorias
            // 
            this.tabPageCategorias.Controls.Add(this.toolStripCategories);
            this.tabPageCategorias.Controls.Add(this.dgvCategorias);
            this.tabPageCategorias.Location = new System.Drawing.Point(4, 25);
            this.tabPageCategorias.Name = "tabPageCategorias";
            this.tabPageCategorias.Size = new System.Drawing.Size(786, 471);
            this.tabPageCategorias.TabIndex = 1;
            // 
            // toolStripCategories
            // 
            this.toolStripCategories.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripCategories.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbCatNuevo,
            this.tsbCatEditar,
            this.tsbCatEliminar,
            this.tsbCatRefrescar});
            this.toolStripCategories.Location = new System.Drawing.Point(0, 0);
            this.toolStripCategories.Name = "toolStripCategories";
            this.toolStripCategories.Size = new System.Drawing.Size(786, 27);
            this.toolStripCategories.TabIndex = 21;
            this.toolStripCategories.Text = "toolStripCategories";
            // 
            // tsbCatNuevo
            // 
            this.tsbCatNuevo.Name = "tsbCatNuevo";
            this.tsbCatNuevo.Size = new System.Drawing.Size(56, 24);
            this.tsbCatNuevo.Text = "Nuevo";
            this.tsbCatNuevo.Click += new System.EventHandler(this.BtnCatNuevo_Click);
            // 
            // tsbCatEditar
            // 
            this.tsbCatEditar.Name = "tsbCatEditar";
            this.tsbCatEditar.Size = new System.Drawing.Size(52, 24);
            this.tsbCatEditar.Text = "Editar";
            this.tsbCatEditar.Click += new System.EventHandler(this.BtnCatEditar_Click);
            // 
            // tsbCatEliminar
            // 
            this.tsbCatEliminar.Name = "tsbCatEliminar";
            this.tsbCatEliminar.Size = new System.Drawing.Size(67, 24);
            this.tsbCatEliminar.Text = "Eliminar";
            this.tsbCatEliminar.Click += new System.EventHandler(this.BtnCatEliminar_Click);
            // 
            // tsbCatRefrescar
            // 
            this.tsbCatRefrescar.Name = "tsbCatRefrescar";
            this.tsbCatRefrescar.Size = new System.Drawing.Size(74, 24);
            this.tsbCatRefrescar.Text = "Refrescar";
            this.tsbCatRefrescar.Click += new System.EventHandler(this.BtnCatRefrescar_Click);
            // 
            // tabPageUsuarios
            // 
            this.tabPageUsuarios.Controls.Add(this.toolStripUsers);
            this.tabPageUsuarios.Controls.Add(this.dgvUsuarios);
            this.tabPageUsuarios.Location = new System.Drawing.Point(4, 25);
            this.tabPageUsuarios.Name = "tabPageUsuarios";
            this.tabPageUsuarios.Size = new System.Drawing.Size(786, 471);
            this.tabPageUsuarios.TabIndex = 2;
            // 
            // toolStripUsers
            // 
            this.toolStripUsers.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripUsers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbUserNuevo,
            this.tsbUserEditar,
            this.tsbUserEliminar,
            this.tsbUserRefrescar});
            this.toolStripUsers.Location = new System.Drawing.Point(0, 0);
            this.toolStripUsers.Name = "toolStripUsers";
            this.toolStripUsers.Size = new System.Drawing.Size(786, 27);
            this.toolStripUsers.TabIndex = 22;
            this.toolStripUsers.Text = "toolStripUsers";
            // 
            // tsbUserNuevo
            // 
            this.tsbUserNuevo.Name = "tsbUserNuevo";
            this.tsbUserNuevo.Size = new System.Drawing.Size(56, 24);
            this.tsbUserNuevo.Text = "Nuevo";
            this.tsbUserNuevo.Click += new System.EventHandler(this.BtnUserNuevo_Click);
            // 
            // tsbUserEditar
            // 
            this.tsbUserEditar.Name = "tsbUserEditar";
            this.tsbUserEditar.Size = new System.Drawing.Size(52, 24);
            this.tsbUserEditar.Text = "Editar";
            this.tsbUserEditar.Click += new System.EventHandler(this.BtnUserEditar_Click);
            // 
            // tsbUserEliminar
            // 
            this.tsbUserEliminar.Name = "tsbUserEliminar";
            this.tsbUserEliminar.Size = new System.Drawing.Size(67, 24);
            this.tsbUserEliminar.Text = "Eliminar";
            this.tsbUserEliminar.Click += new System.EventHandler(this.BtnUserEliminar_Click);
            // 
            // tsbUserRefrescar
            // 
            this.tsbUserRefrescar.Name = "tsbUserRefrescar";
            this.tsbUserRefrescar.Size = new System.Drawing.Size(74, 24);
            this.tsbUserRefrescar.Text = "Refrescar";
            this.tsbUserRefrescar.Click += new System.EventHandler(this.BtnUserRefrescar_Click);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(843, 520);
            this.Controls.Add(this.tabControlMain);
            this.Name = "FormInicio";
            this.Text = "InventarioApp";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.tabControlMain.ResumeLayout(false);
            this.tabPageProductos.ResumeLayout(false);
            this.tabPageProductos.PerformLayout();
            this.toolStripProducts.ResumeLayout(false);
            this.toolStripProducts.PerformLayout();
            this.tabPageCategorias.ResumeLayout(false);
            this.tabPageCategorias.PerformLayout();
            this.toolStripCategories.ResumeLayout(false);
            this.toolStripCategories.PerformLayout();
            this.tabPageUsuarios.ResumeLayout(false);
            this.tabPageUsuarios.PerformLayout();
            this.toolStripUsers.ResumeLayout(false);
            this.toolStripUsers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource productoBindingSource;
        private System.Windows.Forms.DataGridView dgvProductos;
        private Button btnProdNuevo;
        private Button btnProdEditar;
        private Button btnProdEliminar;
        private Button btnProdRefrescar;
        private Button btnCatNuevo;
        private Button btnUserNuevo;
        private System.Windows.Forms.DataGridView dgvCategorias;
        private Button btnCatEditar;
        private Button btnCatEliminar;
        private Button btnCatRefrescar;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private Button btnUserEditar;
        private Button btnUserEliminar;
        private Button btnUserRefrescar;
        private TabControl tabControlMain;
        private TabPage tabPageProductos;
        private TabPage tabPageCategorias;
        private TabPage tabPageUsuarios;
        private ToolStrip toolStripProducts;
        private ToolStripButton tsbProdNuevo;
        private ToolStripButton tsbProdEditar;
        private ToolStripButton tsbProdEliminar;
        private ToolStripButton tsbProdRefrescar;
        private ToolStrip toolStripCategories;
        private ToolStripButton tsbCatNuevo;
        private ToolStripButton tsbCatEditar;
        private ToolStripButton tsbCatEliminar;
        private ToolStripButton tsbCatRefrescar;
        private ToolStrip toolStripUsers;
        private ToolStripButton tsbUserNuevo;
        private ToolStripButton tsbUserEditar;
        private ToolStripButton tsbUserEliminar;
        private ToolStripButton tsbUserRefrescar;
    }
}