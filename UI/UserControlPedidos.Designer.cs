namespace UI
{
    partial class UserControlPedidos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.lblPedidoSeleccionado = new MaterialSkin.Controls.MaterialLabel();
            this.btnEnPreparacion = new MaterialSkin.Controls.MaterialButton();
            this.btnListo = new MaterialSkin.Controls.MaterialButton();
            this.btnCompletar = new MaterialSkin.Controls.MaterialButton();
            this.btnCancelar = new MaterialSkin.Controls.MaterialButton();
            this.grpNuevoPedido = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.btnCrearPedido = new MaterialSkin.Controls.MaterialButton();
            this.btnQuitarItem = new MaterialSkin.Controls.MaterialButton();
            this.gridDetalle = new System.Windows.Forms.DataGridView();
            this.btnAgregarItem = new MaterialSkin.Controls.MaterialButton();
            this.numTiempo = new System.Windows.Forms.NumericUpDown();
            this.lblTiempo = new MaterialSkin.Controls.MaterialLabel();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblCantidad = new MaterialSkin.Controls.MaterialLabel();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new MaterialSkin.Controls.MaterialLabel();
            this.comboItem = new System.Windows.Forms.ComboBox();
            this.lblItem = new MaterialSkin.Controls.MaterialLabel();
            this.comboCliente = new MaterialSkin.Controls.MaterialComboBox();
            this.lblCliente = new MaterialSkin.Controls.MaterialLabel();
            this.comboMesa = new MaterialSkin.Controls.MaterialComboBox();
            this.lblMesa = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            this.grpNuevoPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTiempo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 74);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(137, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestion de Pedidos";
            // 
            // gridPedidos
            // 
            this.gridPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridPedidos.AllowUserToAddRows = false;
            this.gridPedidos.AllowUserToDeleteRows = false;
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridPedidos.Location = new System.Drawing.Point(20, 114);
            this.gridPedidos.MultiSelect = false;
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersWidth = 51;
            this.gridPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPedidos.Size = new System.Drawing.Size(1340, 220);
            this.gridPedidos.TabIndex = 1;
            this.gridPedidos.SelectionChanged += new System.EventHandler(this.GridPedidos_SelectionChanged);
            // 
            // lblPedidoSeleccionado
            // 
            this.lblPedidoSeleccionado.AutoSize = true;
            this.lblPedidoSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblPedidoSeleccionado.Depth = 0;
            this.lblPedidoSeleccionado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPedidoSeleccionado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPedidoSeleccionado.Location = new System.Drawing.Point(20, 349);
            this.lblPedidoSeleccionado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedidoSeleccionado.Name = "lblPedidoSeleccionado";
            this.lblPedidoSeleccionado.Size = new System.Drawing.Size(213, 19);
            this.lblPedidoSeleccionado.TabIndex = 2;
            this.lblPedidoSeleccionado.Text = "Pedido seleccionado: ninguno";
            // 
            // btnEnPreparacion
            // 
            this.btnEnPreparacion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEnPreparacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnEnPreparacion.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEnPreparacion.Depth = 0;
            this.btnEnPreparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnPreparacion.HighEmphasis = true;
            this.btnEnPreparacion.Icon = null;
            this.btnEnPreparacion.Location = new System.Drawing.Point(350, 341);
            this.btnEnPreparacion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEnPreparacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEnPreparacion.Name = "btnEnPreparacion";
            this.btnEnPreparacion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEnPreparacion.Size = new System.Drawing.Size(143, 36);
            this.btnEnPreparacion.TabIndex = 3;
            this.btnEnPreparacion.Text = "En Preparacion";
            this.btnEnPreparacion.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEnPreparacion.UseAccentColor = false;
            this.btnEnPreparacion.UseVisualStyleBackColor = false;
            this.btnEnPreparacion.Click += new System.EventHandler(this.BtnEnPreparacion_Click);
            // 
            // btnListo
            // 
            this.btnListo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnListo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnListo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnListo.Depth = 0;
            this.btnListo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnListo.HighEmphasis = true;
            this.btnListo.Icon = null;
            this.btnListo.Location = new System.Drawing.Point(490, 341);
            this.btnListo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnListo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnListo.Name = "btnListo";
            this.btnListo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnListo.Size = new System.Drawing.Size(64, 36);
            this.btnListo.TabIndex = 4;
            this.btnListo.Text = "Listo";
            this.btnListo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnListo.UseAccentColor = false;
            this.btnListo.UseVisualStyleBackColor = false;
            this.btnListo.Click += new System.EventHandler(this.BtnListo_Click);
            // 
            // btnCompletar
            // 
            this.btnCompletar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCompletar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCompletar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCompletar.Depth = 0;
            this.btnCompletar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCompletar.HighEmphasis = true;
            this.btnCompletar.Icon = null;
            this.btnCompletar.Location = new System.Drawing.Point(595, 341);
            this.btnCompletar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCompletar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCompletar.Name = "btnCompletar";
            this.btnCompletar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCompletar.Size = new System.Drawing.Size(108, 36);
            this.btnCompletar.TabIndex = 5;
            this.btnCompletar.Text = "Completar";
            this.btnCompletar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCompletar.UseAccentColor = false;
            this.btnCompletar.UseVisualStyleBackColor = false;
            this.btnCompletar.Click += new System.EventHandler(this.BtnCompletar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCancelar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCancelar.Depth = 0;
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCancelar.HighEmphasis = true;
            this.btnCancelar.Icon = null;
            this.btnCancelar.Location = new System.Drawing.Point(715, 341);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCancelar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCancelar.Size = new System.Drawing.Size(96, 36);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCancelar.UseAccentColor = false;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // grpNuevoPedido
            // 
            this.grpNuevoPedido.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNuevoPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.grpNuevoPedido.Controls.Add(this.btnLimpiar);
            this.grpNuevoPedido.Controls.Add(this.lblTotal);
            this.grpNuevoPedido.Controls.Add(this.btnCrearPedido);
            this.grpNuevoPedido.Controls.Add(this.btnQuitarItem);
            this.grpNuevoPedido.Controls.Add(this.gridDetalle);
            this.grpNuevoPedido.Controls.Add(this.btnAgregarItem);
            this.grpNuevoPedido.Controls.Add(this.numTiempo);
            this.grpNuevoPedido.Controls.Add(this.lblTiempo);
            this.grpNuevoPedido.Controls.Add(this.numCantidad);
            this.grpNuevoPedido.Controls.Add(this.lblCantidad);
            this.grpNuevoPedido.Controls.Add(this.txtPrecio);
            this.grpNuevoPedido.Controls.Add(this.lblPrecio);
            this.grpNuevoPedido.Controls.Add(this.comboItem);
            this.grpNuevoPedido.Controls.Add(this.lblItem);
            this.grpNuevoPedido.Controls.Add(this.comboCliente);
            this.grpNuevoPedido.Controls.Add(this.lblCliente);
            this.grpNuevoPedido.Controls.Add(this.comboMesa);
            this.grpNuevoPedido.Controls.Add(this.lblMesa);
            this.grpNuevoPedido.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grpNuevoPedido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.grpNuevoPedido.Location = new System.Drawing.Point(20, 389);
            this.grpNuevoPedido.Name = "grpNuevoPedido";
            this.grpNuevoPedido.Size = new System.Drawing.Size(1340, 330);
            this.grpNuevoPedido.TabIndex = 7;
            this.grpNuevoPedido.TabStop = false;
            this.grpNuevoPedido.Text = "Nuevo pedido";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(800, 280);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(79, 36);
            this.btnLimpiar.TabIndex = 17;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblTotal.Depth = 0;
            this.lblTotal.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTotal.Location = new System.Drawing.Point(620, 285);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(86, 19);
            this.lblTotal.TabIndex = 16;
            this.lblTotal.Text = "Total: $0.00";
            // 
            // btnCrearPedido
            // 
            this.btnCrearPedido.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCrearPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCrearPedido.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCrearPedido.Depth = 0;
            this.btnCrearPedido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCrearPedido.HighEmphasis = true;
            this.btnCrearPedido.Icon = null;
            this.btnCrearPedido.Location = new System.Drawing.Point(470, 280);
            this.btnCrearPedido.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearPedido.Name = "btnCrearPedido";
            this.btnCrearPedido.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearPedido.Size = new System.Drawing.Size(123, 36);
            this.btnCrearPedido.TabIndex = 15;
            this.btnCrearPedido.Text = "Crear pedido";
            this.btnCrearPedido.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrearPedido.UseAccentColor = false;
            this.btnCrearPedido.UseVisualStyleBackColor = false;
            this.btnCrearPedido.Click += new System.EventHandler(this.BtnCrearPedido_Click);
            // 
            // btnQuitarItem
            // 
            this.btnQuitarItem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarItem.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarItem.Depth = 0;
            this.btnQuitarItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnQuitarItem.HighEmphasis = true;
            this.btnQuitarItem.Icon = null;
            this.btnQuitarItem.Location = new System.Drawing.Point(335, 280);
            this.btnQuitarItem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnQuitarItem.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarItem.Name = "btnQuitarItem";
            this.btnQuitarItem.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarItem.Size = new System.Drawing.Size(111, 36);
            this.btnQuitarItem.TabIndex = 14;
            this.btnQuitarItem.Text = "Quitar item";
            this.btnQuitarItem.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarItem.UseAccentColor = false;
            this.btnQuitarItem.UseVisualStyleBackColor = false;
            this.btnQuitarItem.Click += new System.EventHandler(this.BtnQuitarItem_Click);
            // 
            // gridDetalle
            // 
            this.gridDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDetalle.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridDetalle.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.Location = new System.Drawing.Point(15, 125);
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersWidth = 51;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(1310, 145);
            this.gridDetalle.TabIndex = 13;
            // 
            // btnAgregarItem
            // 
            this.btnAgregarItem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnAgregarItem.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarItem.Depth = 0;
            this.btnAgregarItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAgregarItem.HighEmphasis = true;
            this.btnAgregarItem.Icon = null;
            this.btnAgregarItem.Location = new System.Drawing.Point(765, 74);
            this.btnAgregarItem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAgregarItem.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarItem.Name = "btnAgregarItem";
            this.btnAgregarItem.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarItem.Size = new System.Drawing.Size(126, 36);
            this.btnAgregarItem.TabIndex = 12;
            this.btnAgregarItem.Text = "Agregar item";
            this.btnAgregarItem.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarItem.UseAccentColor = false;
            this.btnAgregarItem.UseVisualStyleBackColor = false;
            this.btnAgregarItem.Click += new System.EventHandler(this.BtnAgregarItem_Click);
            // 
            // numTiempo
            // 
            this.numTiempo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numTiempo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numTiempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numTiempo.Location = new System.Drawing.Point(675, 78);
            this.numTiempo.Maximum = new decimal(new int[] {
            240,
            0,
            0,
            0});
            this.numTiempo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTiempo.Name = "numTiempo";
            this.numTiempo.Size = new System.Drawing.Size(70, 24);
            this.numTiempo.TabIndex = 11;
            this.numTiempo.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblTiempo.Depth = 0;
            this.lblTiempo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTiempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTiempo.Location = new System.Drawing.Point(672, 55);
            this.lblTiempo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(71, 19);
            this.lblTiempo.TabIndex = 10;
            this.lblTiempo.Text = "Min. prep.";
            // 
            // numCantidad
            // 
            this.numCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numCantidad.Location = new System.Drawing.Point(585, 78);
            this.numCantidad.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(65, 24);
            this.numCantidad.TabIndex = 9;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblCantidad.Depth = 0;
            this.lblCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCantidad.Location = new System.Drawing.Point(582, 55);
            this.lblCantidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(65, 19);
            this.lblCantidad.TabIndex = 8;
            this.lblCantidad.Text = "Cantidad";
            // 
            // txtPrecio
            // 
            this.txtPrecio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtPrecio.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPrecio.Location = new System.Drawing.Point(465, 78);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 24);
            this.txtPrecio.TabIndex = 7;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblPrecio.Depth = 0;
            this.lblPrecio.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPrecio.Location = new System.Drawing.Point(462, 55);
            this.lblPrecio.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(45, 19);
            this.lblPrecio.TabIndex = 6;
            this.lblPrecio.Text = "Precio";
            // 
            // comboItem
            // 
            this.comboItem.BackColor = System.Drawing.Color.White;
            this.comboItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboItem.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboItem.FormattingEnabled = true;
            this.comboItem.Location = new System.Drawing.Point(15, 77);
            this.comboItem.Name = "comboItem";
            this.comboItem.Size = new System.Drawing.Size(430, 25);
            this.comboItem.TabIndex = 5;
            this.comboItem.SelectedIndexChanged += new System.EventHandler(this.ComboItem_SelectedIndexChanged);
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblItem.Depth = 0;
            this.lblItem.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblItem.Location = new System.Drawing.Point(12, 55);
            this.lblItem.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(32, 19);
            this.lblItem.TabIndex = 4;
            this.lblItem.Text = "Item";
            // 
            // comboCliente
            // 
            this.comboCliente.AutoResize = false;
            this.comboCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboCliente.Depth = 0;
            this.comboCliente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboCliente.DropDownHeight = 174;
            this.comboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCliente.DropDownWidth = 121;
            this.comboCliente.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboCliente.FormattingEnabled = true;
            this.comboCliente.IntegralHeight = false;
            this.comboCliente.ItemHeight = 43;
            this.comboCliente.Location = new System.Drawing.Point(235, 25);
            this.comboCliente.MaxDropDownItems = 4;
            this.comboCliente.MouseState = MaterialSkin.MouseState.OUT;
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(230, 49);
            this.comboCliente.StartIndex = 0;
            this.comboCliente.TabIndex = 3;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblCliente.Depth = 0;
            this.lblCliente.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCliente.Location = new System.Drawing.Point(180, 28);
            this.lblCliente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(49, 19);
            this.lblCliente.TabIndex = 2;
            this.lblCliente.Text = "Cliente";
            // 
            // comboMesa
            // 
            this.comboMesa.AutoResize = false;
            this.comboMesa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboMesa.Depth = 0;
            this.comboMesa.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboMesa.DropDownHeight = 174;
            this.comboMesa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMesa.DropDownWidth = 121;
            this.comboMesa.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboMesa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboMesa.FormattingEnabled = true;
            this.comboMesa.IntegralHeight = false;
            this.comboMesa.ItemHeight = 43;
            this.comboMesa.Location = new System.Drawing.Point(65, 25);
            this.comboMesa.MaxDropDownItems = 4;
            this.comboMesa.MouseState = MaterialSkin.MouseState.OUT;
            this.comboMesa.Name = "comboMesa";
            this.comboMesa.Size = new System.Drawing.Size(100, 49);
            this.comboMesa.StartIndex = 0;
            this.comboMesa.TabIndex = 1;
            // 
            // lblMesa
            // 
            this.lblMesa.AutoSize = true;
            this.lblMesa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMesa.Depth = 0;
            this.lblMesa.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMesa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMesa.Location = new System.Drawing.Point(12, 28);
            this.lblMesa.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMesa.Name = "lblMesa";
            this.lblMesa.Size = new System.Drawing.Size(40, 19);
            this.lblMesa.TabIndex = 0;
            this.lblMesa.Text = "Mesa";
            // 
            // FormPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.grpNuevoPedido);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnCompletar);
            this.Controls.Add(this.btnListo);
            this.Controls.Add(this.btnEnPreparacion);
            this.Controls.Add(this.lblPedidoSeleccionado);
            this.Controls.Add(this.gridPedidos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlPedidos";
                        this.Text = "Gestion de Pedidos";
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            this.grpNuevoPedido.ResumeLayout(false);
            this.grpNuevoPedido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTiempo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private System.Windows.Forms.DataGridView gridPedidos;
        private MaterialSkin.Controls.MaterialLabel lblPedidoSeleccionado;
        private MaterialSkin.Controls.MaterialButton btnEnPreparacion;
        private MaterialSkin.Controls.MaterialButton btnListo;
        private MaterialSkin.Controls.MaterialButton btnCompletar;
        private MaterialSkin.Controls.MaterialButton btnCancelar;
        private System.Windows.Forms.GroupBox grpNuevoPedido;
        private MaterialSkin.Controls.MaterialComboBox comboMesa;
        private MaterialSkin.Controls.MaterialLabel lblMesa;
        private MaterialSkin.Controls.MaterialComboBox comboCliente;
        private MaterialSkin.Controls.MaterialLabel lblCliente;
        private System.Windows.Forms.ComboBox comboItem;
        private MaterialSkin.Controls.MaterialLabel lblItem;
        private System.Windows.Forms.TextBox txtPrecio;
        private MaterialSkin.Controls.MaterialLabel lblPrecio;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private MaterialSkin.Controls.MaterialLabel lblCantidad;
        private System.Windows.Forms.NumericUpDown numTiempo;
        private MaterialSkin.Controls.MaterialLabel lblTiempo;
        private MaterialSkin.Controls.MaterialButton btnAgregarItem;
        private System.Windows.Forms.DataGridView gridDetalle;
        private MaterialSkin.Controls.MaterialButton btnQuitarItem;
        private MaterialSkin.Controls.MaterialButton btnCrearPedido;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
    }
}


