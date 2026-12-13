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
            this.DGVFacturas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVFacturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.DGVFacturas.Location = new System.Drawing.Point(13, 12);
            this.DGVFacturas.MultiSelect = false;
            this.DGVFacturas.Name = "DGVFacturas";
            this.DGVFacturas.ReadOnly = true;
            this.DGVFacturas.RowHeadersWidth = 51;
            this.DGVFacturas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVFacturas.Size = new System.Drawing.Size(1166, 379);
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
            this.lblFacturaInfo.Location = new System.Drawing.Point(86, 509);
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
            this.lblMetodoPago.Location = new System.Drawing.Point(88, 541);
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
            this.comboMetodoPago.Location = new System.Drawing.Point(86, 563);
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
            this.lblMonto.Location = new System.Drawing.Point(340, 541);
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
            this.txtMonto.Location = new System.Drawing.Point(339, 569);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(167, 23);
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
            this.btnValidar.Location = new System.Drawing.Point(650, 563);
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
            this.btnLimpiar.Location = new System.Drawing.Point(544, 563);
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
            this.tabsPagos.Size = new System.Drawing.Size(1207, 436);
            this.tabsPagos.TabIndex = 9;
            // 
            // tabPendientes
            // 
            this.tabPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPendientes.Controls.Add(this.DGVFacturas);
            this.tabPendientes.Location = new System.Drawing.Point(4, 25);
            this.tabPendientes.Name = "tabPendientes";
            this.tabPendientes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPendientes.Size = new System.Drawing.Size(1199, 407);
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
            this.tabHistorial.Location = new System.Drawing.Point(4, 25);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistorial.Size = new System.Drawing.Size(1199, 407);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Historial de pagos";
            // 
            // DGVHistorial
            // 
            this.DGVHistorial.AllowUserToAddRows = false;
            this.DGVHistorial.AllowUserToDeleteRows = false;
            this.DGVHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVHistorial.Location = new System.Drawing.Point(13, 52);
            this.DGVHistorial.Name = "DGVHistorial";
            this.DGVHistorial.ReadOnly = true;
            this.DGVHistorial.RowHeadersWidth = 51;
            this.DGVHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVHistorial.Size = new System.Drawing.Size(1166, 341);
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
            this.dtpPagoDesde.Location = new System.Drawing.Point(62, 15);
            this.dtpPagoDesde.Name = "dtpPagoDesde";
            this.dtpPagoDesde.Size = new System.Drawing.Size(115, 22);
            this.dtpPagoDesde.TabIndex = 2;
            this.dtpPagoDesde.ValueChanged += new System.EventHandler(this.dtpPagoDesde_ValueChanged);
            // 
            // lblHastaPago
            // 
            this.lblHastaPago.AutoSize = true;
            this.lblHastaPago.Depth = 0;
            this.lblHastaPago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHastaPago.Location = new System.Drawing.Point(192, 17);
            this.lblHastaPago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHastaPago.Name = "lblHastaPago";
            this.lblHastaPago.Size = new System.Drawing.Size(43, 19);
            this.lblHastaPago.TabIndex = 3;
            this.lblHastaPago.Text = "Hasta";
            // 
            // dtpPagoHasta
            // 
            this.dtpPagoHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPagoHasta.Location = new System.Drawing.Point(241, 15);
            this.dtpPagoHasta.Name = "dtpPagoHasta";
            this.dtpPagoHasta.Size = new System.Drawing.Size(115, 22);
            this.dtpPagoHasta.TabIndex = 4;
            this.dtpPagoHasta.ValueChanged += new System.EventHandler(this.dtpPagoHasta_ValueChanged);
            // 
            // lblClientePago
            // 
            this.lblClientePago.AutoSize = true;
            this.lblClientePago.Depth = 0;
            this.lblClientePago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClientePago.Location = new System.Drawing.Point(371, 17);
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
            this.comboClientePago.Location = new System.Drawing.Point(426, 8);
            this.comboClientePago.MaxDropDownItems = 4;
            this.comboClientePago.MouseState = MaterialSkin.MouseState.OUT;
            this.comboClientePago.Name = "comboClientePago";
            this.comboClientePago.Size = new System.Drawing.Size(482, 35);
            this.comboClientePago.StartIndex = 0;
            this.comboClientePago.TabIndex = 6;
            this.comboClientePago.UseTallSize = false;
            this.comboClientePago.SelectedIndexChanged += new System.EventHandler(this.comboClientePago_SelectedIndexChanged);
            // 
            // UserControlPagos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnValidar);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.comboMetodoPago);
            this.Controls.Add(this.lblMetodoPago);
            this.Controls.Add(this.lblFacturaInfo);
            this.Controls.Add(this.tabsPagos);
            this.Name = "UserControlPagos";
            this.Size = new System.Drawing.Size(1248, 745);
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
    }
}
