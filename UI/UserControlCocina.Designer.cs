namespace UI
{
    partial class UserControlCocina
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
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.lblPedido = new MaterialSkin.Controls.MaterialLabel();
            this.gridDetalle = new System.Windows.Forms.DataGridView();
            this.btnActualizar = new MaterialSkin.Controls.MaterialButton();
            this.btnPreparacion = new MaterialSkin.Controls.MaterialButton();
            this.btnListo = new MaterialSkin.Controls.MaterialButton();
            this.btnCompletar = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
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
            this.lblTitulo.Size = new System.Drawing.Size(129, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestion de Cocina";
            // 
            // gridPedidos
            // 
            this.gridPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridPedidos.AllowUserToAddRows = false;
            this.gridPedidos.AllowUserToDeleteRows = false;
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridPedidos.Location = new System.Drawing.Point(20, 120);
            this.gridPedidos.MultiSelect = false;
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersWidth = 51;
            this.gridPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPedidos.Size = new System.Drawing.Size(1340, 250);
            this.gridPedidos.TabIndex = 1;
            this.gridPedidos.SelectionChanged += new System.EventHandler(this.GridPedidos_SelectionChanged);
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblPedido.Depth = 0;
            this.lblPedido.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPedido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPedido.Location = new System.Drawing.Point(20, 390);
            this.lblPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(213, 19);
            this.lblPedido.TabIndex = 2;
            this.lblPedido.Text = "Pedido seleccionado: ninguno";
            // 
            // gridDetalle
            // 
            this.gridDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.Location = new System.Drawing.Point(20, 425);
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersWidth = 51;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(1340, 330);
            this.gridDetalle.TabIndex = 3;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnActualizar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnActualizar.Depth = 0;
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnActualizar.HighEmphasis = true;
            this.btnActualizar.Icon = null;
            this.btnActualizar.Location = new System.Drawing.Point(825, 68);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnActualizar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnActualizar.Size = new System.Drawing.Size(109, 36);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnActualizar.UseAccentColor = false;
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);
            // 
            // btnPreparacion
            // 
            this.btnPreparacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreparacion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPreparacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnPreparacion.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPreparacion.Depth = 0;
            this.btnPreparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPreparacion.HighEmphasis = true;
            this.btnPreparacion.Icon = null;
            this.btnPreparacion.Location = new System.Drawing.Point(950, 68);
            this.btnPreparacion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPreparacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPreparacion.Name = "btnPreparacion";
            this.btnPreparacion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPreparacion.Size = new System.Drawing.Size(95, 36);
            this.btnPreparacion.TabIndex = 5;
            this.btnPreparacion.Text = "Preparar";
            this.btnPreparacion.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPreparacion.UseAccentColor = false;
            this.btnPreparacion.UseVisualStyleBackColor = false;
            this.btnPreparacion.Click += new System.EventHandler(this.BtnPreparacion_Click);
            // 
            // btnListo
            // 
            this.btnListo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnListo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnListo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnListo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnListo.Depth = 0;
            this.btnListo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnListo.HighEmphasis = true;
            this.btnListo.Icon = null;
            this.btnListo.Location = new System.Drawing.Point(1060, 68);
            this.btnListo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnListo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnListo.Name = "btnListo";
            this.btnListo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnListo.Size = new System.Drawing.Size(125, 36);
            this.btnListo.TabIndex = 6;
            this.btnListo.Text = "Marcar listo";
            this.btnListo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnListo.UseAccentColor = false;
            this.btnListo.UseVisualStyleBackColor = false;
            this.btnListo.Click += new System.EventHandler(this.BtnListo_Click);
            // 
            // btnCompletar
            // 
            this.btnCompletar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompletar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCompletar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCompletar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCompletar.Depth = 0;
            this.btnCompletar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCompletar.HighEmphasis = true;
            this.btnCompletar.Icon = null;
            this.btnCompletar.Location = new System.Drawing.Point(1215, 68);
            this.btnCompletar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCompletar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCompletar.Name = "btnCompletar";
            this.btnCompletar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCompletar.Size = new System.Drawing.Size(108, 36);
            this.btnCompletar.TabIndex = 7;
            this.btnCompletar.Text = "Completar";
            this.btnCompletar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCompletar.UseAccentColor = false;
            this.btnCompletar.UseVisualStyleBackColor = false;
            this.btnCompletar.Click += new System.EventHandler(this.BtnCompletar_Click);
            // 
            // FormCocina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.btnCompletar);
            this.Controls.Add(this.btnListo);
            this.Controls.Add(this.btnPreparacion);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.gridDetalle);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.gridPedidos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlCocina";
                        this.Text = "Gestion de Cocina";
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private System.Windows.Forms.DataGridView gridPedidos;
        private MaterialSkin.Controls.MaterialLabel lblPedido;
        private System.Windows.Forms.DataGridView gridDetalle;
        private MaterialSkin.Controls.MaterialButton btnActualizar;
        private MaterialSkin.Controls.MaterialButton btnPreparacion;
        private MaterialSkin.Controls.MaterialButton btnListo;
        private MaterialSkin.Controls.MaterialButton btnCompletar;
    }
}


