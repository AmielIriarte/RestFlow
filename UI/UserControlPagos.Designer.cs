namespace UI
{
    partial class UserControlPagos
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.DGVFacturas = new System.Windows.Forms.DataGridView();
            this.lblFacturaInfo = new MaterialSkin.Controls.MaterialLabel();
            this.lblMetodoPago = new MaterialSkin.Controls.MaterialLabel();
            this.comboMetodoPago = new MaterialSkin.Controls.MaterialComboBox();
            this.lblMonto = new MaterialSkin.Controls.MaterialLabel();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.btnValidar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.tabsPagos = new System.Windows.Forms.TabControl();
            this.tabPendientes = new System.Windows.Forms.TabPage();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.DGVHistorial = new System.Windows.Forms.DataGridView();
            this.lblDesdePago = new MaterialSkin.Controls.MaterialLabel();
            this.dtpPagoDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHastaPago = new MaterialSkin.Controls.MaterialLabel();
            this.dtpPagoHasta = new System.Windows.Forms.DateTimePicker();
            this.lblClientePago = new MaterialSkin.Controls.MaterialLabel();
            this.comboClientePago = new MaterialSkin.Controls.MaterialComboBox();
            this.btnFiltrarPagos = new MaterialSkin.Controls.MaterialButton();
            this.btnTodosPagos = new MaterialSkin.Controls.MaterialButton();
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4 = new UI.RestFlowUserControl();
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce = new UI.RestFlowUserControl();
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d = new UI.RestFlowUserControl();
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2 = new UI.RestFlowUserControl();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFacturas)).BeginInit();
            this.tabsPagos.SuspendLayout();
            this.tabPendientes.SuspendLayout();
            this.tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVHistorial)).BeginInit();
            this.SuspendLayout();
            // 
            // DGVFacturas
            // 
            this.DGVFacturas.AllowUserToAddRows = false;
            this.DGVFacturas.AllowUserToDeleteRows = false;
            this.DGVFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVFacturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGVFacturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.DGVFacturas.Location = new System.Drawing.Point(3, 3);
            this.DGVFacturas.MultiSelect = false;
            this.DGVFacturas.Name = "DGVFacturas";
            this.DGVFacturas.ReadOnly = true;
            this.DGVFacturas.RowHeadersWidth = 51;
            this.DGVFacturas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVFacturas.Size = new System.Drawing.Size(1114, 401);
            this.DGVFacturas.TabIndex = 1;
            this.DGVFacturas.SelectionChanged += new System.EventHandler(this.GridFacturas_SelectionChanged);
            // 
            // lblFacturaInfo
            // 
            this.lblFacturaInfo.AutoSize = true;
            this.lblFacturaInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblFacturaInfo.Depth = 0;
            this.lblFacturaInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFacturaInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFacturaInfo.Location = new System.Drawing.Point(37, 495);
            this.lblFacturaInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFacturaInfo.Name = "lblFacturaInfo";
            this.lblFacturaInfo.Size = new System.Drawing.Size(163, 19);
            this.lblFacturaInfo.TabIndex = 2;
            this.lblFacturaInfo.Text = "Seleccione una factura";
            // 
            // lblMetodoPago
            // 
            this.lblMetodoPago.AutoSize = true;
            this.lblMetodoPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMetodoPago.Depth = 0;
            this.lblMetodoPago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMetodoPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMetodoPago.Location = new System.Drawing.Point(34, 530);
            this.lblMetodoPago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMetodoPago.Name = "lblMetodoPago";
            this.lblMetodoPago.Size = new System.Drawing.Size(116, 19);
            this.lblMetodoPago.TabIndex = 3;
            this.lblMetodoPago.Text = "Método de pago";
            // 
            // comboMetodoPago
            // 
            this.comboMetodoPago.AutoResize = false;
            this.comboMetodoPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboMetodoPago.Depth = 0;
            this.comboMetodoPago.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboMetodoPago.DropDownHeight = 118;
            this.comboMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMetodoPago.DropDownWidth = 121;
            this.comboMetodoPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboMetodoPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboMetodoPago.FormattingEnabled = true;
            this.comboMetodoPago.IntegralHeight = false;
            this.comboMetodoPago.ItemHeight = 29;
            this.comboMetodoPago.Location = new System.Drawing.Point(37, 552);
            this.comboMetodoPago.MaxDropDownItems = 4;
            this.comboMetodoPago.MouseState = MaterialSkin.MouseState.OUT;
            this.comboMetodoPago.Name = "comboMetodoPago";
            this.comboMetodoPago.Size = new System.Drawing.Size(220, 35);
            this.comboMetodoPago.StartIndex = 0;
            this.comboMetodoPago.TabIndex = 4;
            this.comboMetodoPago.UseTallSize = false;
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMonto.Depth = 0;
            this.lblMonto.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMonto.Location = new System.Drawing.Point(287, 530);
            this.lblMonto.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(107, 19);
            this.lblMonto.TabIndex = 5;
            this.lblMonto.Text = "Monto recibido";
            // 
            // txtMonto
            // 
            this.txtMonto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtMonto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMonto.Location = new System.Drawing.Point(290, 558);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(150, 23);
            this.txtMonto.TabIndex = 6;
            // 
            // btnValidar
            // 
            this.btnValidar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnValidar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnValidar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnValidar.Depth = 0;
            this.btnValidar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnValidar.HighEmphasis = true;
            this.btnValidar.Icon = null;
            this.btnValidar.Location = new System.Drawing.Point(472, 548);
            this.btnValidar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnValidar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnValidar.Name = "btnValidar";
            this.btnValidar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnValidar.Size = new System.Drawing.Size(142, 36);
            this.btnValidar.TabIndex = 7;
            this.btnValidar.Text = "Registrar pago";
            this.btnValidar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnValidar.UseAccentColor = false;
            this.btnValidar.UseVisualStyleBackColor = false;
            this.btnValidar.Click += new System.EventHandler(this.BtnValidar_Click);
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
            this.btnLimpiar.Location = new System.Drawing.Point(633, 548);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(79, 36);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // tabsPagos
            // 
            this.tabsPagos.Controls.Add(this.tabPendientes);
            this.tabsPagos.Controls.Add(this.tabHistorial);
            this.tabsPagos.Location = new System.Drawing.Point(23, 45);
            this.tabsPagos.Name = "tabsPagos";
            this.tabsPagos.SelectedIndex = 0;
            this.tabsPagos.Size = new System.Drawing.Size(1245, 436);
            this.tabsPagos.TabIndex = 9;
            // 
            // tabPendientes
            // 
            this.tabPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPendientes.Controls.Add(this.DGVFacturas);
            this.tabPendientes.Location = new System.Drawing.Point(4, 25);
            this.tabPendientes.Name = "tabPendientes";
            this.tabPendientes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPendientes.Size = new System.Drawing.Size(1120, 407);
            this.tabPendientes.TabIndex = 0;
            this.tabPendientes.Text = "Pagos pendientes";
            // 
            // tabHistorial
            // 
            this.tabHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabHistorial.Controls.Add(this.DGVHistorial);
            this.tabHistorial.Controls.Add(this.lblDesdePago);
            this.tabHistorial.Controls.Add(this.dtpPagoDesde);
            this.tabHistorial.Controls.Add(this.lblHastaPago);
            this.tabHistorial.Controls.Add(this.dtpPagoHasta);
            this.tabHistorial.Controls.Add(this.lblClientePago);
            this.tabHistorial.Controls.Add(this.comboClientePago);
            this.tabHistorial.Controls.Add(this.btnFiltrarPagos);
            this.tabHistorial.Controls.Add(this.btnTodosPagos);
            this.tabHistorial.Location = new System.Drawing.Point(4, 25);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistorial.Size = new System.Drawing.Size(1237, 407);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Historial de pagos";
            // 
            // DGVHistorial
            // 
            this.DGVHistorial.AllowUserToAddRows = false;
            this.DGVHistorial.AllowUserToDeleteRows = false;
            this.DGVHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVHistorial.Location = new System.Drawing.Point(8, 52);
            this.DGVHistorial.Name = "DGVHistorial";
            this.DGVHistorial.ReadOnly = true;
            this.DGVHistorial.RowHeadersWidth = 51;
            this.DGVHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVHistorial.Size = new System.Drawing.Size(1221, 293);
            this.DGVHistorial.TabIndex = 0;
            // 
            // lblDesdePago
            // 
            this.lblDesdePago.AutoSize = true;
            this.lblDesdePago.Depth = 0;
            this.lblDesdePago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDesdePago.Location = new System.Drawing.Point(10, 17);
            this.lblDesdePago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDesdePago.Name = "lblDesdePago";
            this.lblDesdePago.Size = new System.Drawing.Size(45, 19);
            this.lblDesdePago.TabIndex = 1;
            this.lblDesdePago.Text = "Desde";
            // 
            // dtpPagoDesde
            // 
            this.dtpPagoDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPagoDesde.Location = new System.Drawing.Point(70, 15);
            this.dtpPagoDesde.Name = "dtpPagoDesde";
            this.dtpPagoDesde.Size = new System.Drawing.Size(120, 22);
            this.dtpPagoDesde.TabIndex = 2;
            this.dtpPagoDesde.ValueChanged += new System.EventHandler(this.dtpPagoDesde_ValueChanged);
            // 
            // lblHastaPago
            // 
            this.lblHastaPago.AutoSize = true;
            this.lblHastaPago.Depth = 0;
            this.lblHastaPago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHastaPago.Location = new System.Drawing.Point(210, 17);
            this.lblHastaPago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHastaPago.Name = "lblHastaPago";
            this.lblHastaPago.Size = new System.Drawing.Size(43, 19);
            this.lblHastaPago.TabIndex = 3;
            this.lblHastaPago.Text = "Hasta";
            // 
            // dtpPagoHasta
            // 
            this.dtpPagoHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPagoHasta.Location = new System.Drawing.Point(265, 15);
            this.dtpPagoHasta.Name = "dtpPagoHasta";
            this.dtpPagoHasta.Size = new System.Drawing.Size(120, 22);
            this.dtpPagoHasta.TabIndex = 4;
            this.dtpPagoHasta.ValueChanged += new System.EventHandler(this.dtpPagoHasta_ValueChanged);
            // 
            // lblClientePago
            // 
            this.lblClientePago.AutoSize = true;
            this.lblClientePago.Depth = 0;
            this.lblClientePago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClientePago.Location = new System.Drawing.Point(454, 16);
            this.lblClientePago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblClientePago.Name = "lblClientePago";
            this.lblClientePago.Size = new System.Drawing.Size(49, 19);
            this.lblClientePago.TabIndex = 5;
            this.lblClientePago.Text = "Cliente";
            // 
            // comboClientePago
            // 
            this.comboClientePago.AutoResize = false;
            this.comboClientePago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboClientePago.Depth = 0;
            this.comboClientePago.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboClientePago.DropDownHeight = 118;
            this.comboClientePago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboClientePago.DropDownWidth = 121;
            this.comboClientePago.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboClientePago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboClientePago.FormattingEnabled = true;
            this.comboClientePago.IntegralHeight = false;
            this.comboClientePago.ItemHeight = 29;
            this.comboClientePago.Location = new System.Drawing.Point(512, 7);
            this.comboClientePago.MaxDropDownItems = 4;
            this.comboClientePago.MouseState = MaterialSkin.MouseState.OUT;
            this.comboClientePago.Name = "comboClientePago";
            this.comboClientePago.Size = new System.Drawing.Size(343, 35);
            this.comboClientePago.StartIndex = 0;
            this.comboClientePago.TabIndex = 6;
            this.comboClientePago.UseTallSize = false;
            this.comboClientePago.SelectedIndexChanged += new System.EventHandler(this.comboClientePago_SelectedIndexChanged);
            // 
            // btnFiltrarPagos
            // 
            this.btnFiltrarPagos.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFiltrarPagos.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnFiltrarPagos.Depth = 0;
            this.btnFiltrarPagos.HighEmphasis = true;
            this.btnFiltrarPagos.Icon = null;
            this.btnFiltrarPagos.Location = new System.Drawing.Point(879, 7);
            this.btnFiltrarPagos.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnFiltrarPagos.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnFiltrarPagos.Name = "btnFiltrarPagos";
            this.btnFiltrarPagos.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnFiltrarPagos.Size = new System.Drawing.Size(79, 36);
            this.btnFiltrarPagos.TabIndex = 7;
            this.btnFiltrarPagos.Text = "Filtrar";
            this.btnFiltrarPagos.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFiltrarPagos.UseAccentColor = false;
            this.btnFiltrarPagos.UseVisualStyleBackColor = true;
            this.btnFiltrarPagos.Click += new System.EventHandler(this.BtnFiltrarPagos_Click);
            // 
            // btnTodosPagos
            // 
            this.btnTodosPagos.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTodosPagos.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTodosPagos.Depth = 0;
            this.btnTodosPagos.HighEmphasis = true;
            this.btnTodosPagos.Icon = null;
            this.btnTodosPagos.Location = new System.Drawing.Point(992, 5);
            this.btnTodosPagos.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTodosPagos.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTodosPagos.Name = "btnTodosPagos";
            this.btnTodosPagos.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTodosPagos.Size = new System.Drawing.Size(100, 36);
            this.btnTodosPagos.TabIndex = 8;
            this.btnTodosPagos.Text = "Ver todos";
            this.btnTodosPagos.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnTodosPagos.UseAccentColor = false;
            this.btnTodosPagos.UseVisualStyleBackColor = true;
            this.btnTodosPagos.Click += new System.EventHandler(this.BtnTodosPagos_Click);
            // 
            // object_0fe4592d_d976_4084_816b_5f0b33adaae4
            // 
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.Location = new System.Drawing.Point(19, 19);
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.Name = "object_0fe4592d_d976_4084_816b_5f0b33adaae4";
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.Size = new System.Drawing.Size(1188, 802);
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.TabIndex = 0;
            this.object_0fe4592d_d976_4084_816b_5f0b33adaae4.Visible = false;
            // 
            // object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce
            // 
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.Location = new System.Drawing.Point(19, 19);
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.Name = "object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce";
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.Size = new System.Drawing.Size(1188, 802);
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.TabIndex = 0;
            this.object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce.Visible = false;
            // 
            // object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d
            // 
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.Location = new System.Drawing.Point(19, 19);
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.Name = "object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d";
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.Size = new System.Drawing.Size(1188, 802);
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.TabIndex = 0;
            this.object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d.Visible = false;
            // 
            // object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2
            // 
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.Location = new System.Drawing.Point(19, 19);
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.Name = "object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2";
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.Size = new System.Drawing.Size(1188, 802);
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.TabIndex = 0;
            this.object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2.Visible = false;
            // 
            // UserControlPagos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnValidar);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.comboMetodoPago);
            this.Controls.Add(this.lblMetodoPago);
            this.Controls.Add(this.lblFacturaInfo);
            this.Controls.Add(this.tabsPagos);
            this.Name = "UserControlPagos";
            this.Size = new System.Drawing.Size(1324, 624);
            ((System.ComponentModel.ISupportInitialize)(this.DGVFacturas)).EndInit();
            this.tabsPagos.ResumeLayout(false);
            this.tabPendientes.ResumeLayout(false);
            this.tabHistorial.ResumeLayout(false);
            this.tabHistorial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DGVFacturas;
        private MaterialSkin.Controls.MaterialLabel lblFacturaInfo;
        private MaterialSkin.Controls.MaterialLabel lblMetodoPago;
        private MaterialSkin.Controls.MaterialComboBox comboMetodoPago;
        private MaterialSkin.Controls.MaterialLabel lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private MaterialSkin.Controls.MaterialButton btnValidar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private System.Windows.Forms.TabControl tabsPagos;
        private System.Windows.Forms.TabPage tabPendientes;
        private System.Windows.Forms.TabPage tabHistorial;
        private System.Windows.Forms.DataGridView DGVHistorial;
        private MaterialSkin.Controls.MaterialLabel lblDesdePago;
        private System.Windows.Forms.DateTimePicker dtpPagoDesde;
        private MaterialSkin.Controls.MaterialLabel lblHastaPago;
        private System.Windows.Forms.DateTimePicker dtpPagoHasta;
        private MaterialSkin.Controls.MaterialLabel lblClientePago;
        private MaterialSkin.Controls.MaterialComboBox comboClientePago;
        private MaterialSkin.Controls.MaterialButton btnFiltrarPagos;
        private MaterialSkin.Controls.MaterialButton btnTodosPagos;
        private RestFlowUserControl object_0fe4592d_d976_4084_816b_5f0b33adaae4;
        private RestFlowUserControl object_b51e5ac4_70aa_4c5d_b020_dd5941c02bce;
        private RestFlowUserControl object_3a1e86fa_5bdf_43f8_bdb6_389582a7bb4d;
        private RestFlowUserControl object_216c3122_b7d2_43db_9ab0_60b9fdbde9f2;
    }
}
