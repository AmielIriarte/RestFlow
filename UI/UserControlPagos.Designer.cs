namespace UI
{
    partial class UserControlPagos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.gridFacturas = new System.Windows.Forms.DataGridView();
            this.lblFacturaInfo = new MaterialSkin.Controls.MaterialLabel();
            this.lblMetodoPago = new MaterialSkin.Controls.MaterialLabel();
            this.comboMetodoPago = new MaterialSkin.Controls.MaterialComboBox();
            this.lblMonto = new MaterialSkin.Controls.MaterialLabel();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.btnValidar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacturas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 73);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(125, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestion de Pagos";
            // 
            // gridFacturas
            // 
            this.gridFacturas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridFacturas.AllowUserToAddRows = false;
            this.gridFacturas.AllowUserToDeleteRows = false;
            this.gridFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridFacturas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridFacturas.Location = new System.Drawing.Point(20, 120);
            this.gridFacturas.MultiSelect = false;
            this.gridFacturas.Name = "gridFacturas";
            this.gridFacturas.ReadOnly = true;
            this.gridFacturas.RowHeadersWidth = 51;
            this.gridFacturas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridFacturas.Size = new System.Drawing.Size(1340, 310);
            this.gridFacturas.TabIndex = 1;
            this.gridFacturas.SelectionChanged += new System.EventHandler(this.GridFacturas_SelectionChanged);
            // 
            // lblFacturaInfo
            // 
            this.lblFacturaInfo.AutoSize = true;
            this.lblFacturaInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblFacturaInfo.Depth = 0;
            this.lblFacturaInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFacturaInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFacturaInfo.Location = new System.Drawing.Point(20, 450);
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
            this.lblMetodoPago.Location = new System.Drawing.Point(22, 500);
            this.lblMetodoPago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMetodoPago.Name = "lblMetodoPago";
            this.lblMetodoPago.Size = new System.Drawing.Size(116, 19);
            this.lblMetodoPago.TabIndex = 3;
            this.lblMetodoPago.Text = "Metodo de pago";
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
            this.comboMetodoPago.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboMetodoPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboMetodoPago.FormattingEnabled = true;
            this.comboMetodoPago.IntegralHeight = false;
            this.comboMetodoPago.ItemHeight = 29;
            this.comboMetodoPago.Location = new System.Drawing.Point(25, 520);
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
            this.lblMonto.Location = new System.Drawing.Point(275, 500);
            this.lblMonto.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(107, 19);
            this.lblMonto.TabIndex = 5;
            this.lblMonto.Text = "Monto recibido";
            // 
            // txtMonto
            // 
            this.txtMonto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtMonto.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMonto.Location = new System.Drawing.Point(278, 520);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(150, 24);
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
            this.btnValidar.Location = new System.Drawing.Point(460, 513);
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
            this.btnLimpiar.Location = new System.Drawing.Point(610, 513);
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
            // FormPagos
            // 
                        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnValidar);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.comboMetodoPago);
            this.Controls.Add(this.lblMetodoPago);
            this.Controls.Add(this.lblFacturaInfo);
            this.Controls.Add(this.gridFacturas);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlPagos";
                        this.Text = "Gestion de Pagos";
            ((System.ComponentModel.ISupportInitialize)(this.gridFacturas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private System.Windows.Forms.DataGridView gridFacturas;
        private MaterialSkin.Controls.MaterialLabel lblFacturaInfo;
        private MaterialSkin.Controls.MaterialLabel lblMetodoPago;
        private MaterialSkin.Controls.MaterialComboBox comboMetodoPago;
        private MaterialSkin.Controls.MaterialLabel lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private MaterialSkin.Controls.MaterialButton btnValidar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
    }
}


