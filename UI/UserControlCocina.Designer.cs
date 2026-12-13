namespace UI
{
    partial class UserControlCocina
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
            this.DGVPedidos = new System.Windows.Forms.DataGridView();
            this.lblPedido = new MaterialSkin.Controls.MaterialLabel();
            this.DGVDetalle = new System.Windows.Forms.DataGridView();
            this.btnPreparacion = new MaterialSkin.Controls.MaterialButton();
            this.btnListo = new MaterialSkin.Controls.MaterialButton();
            this.groupBoxControles = new System.Windows.Forms.GroupBox();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalle)).BeginInit();
            this.groupBoxControles.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVPedidos
            // 
            this.DGVPedidos.AllowUserToAddRows = false;
            this.DGVPedidos.AllowUserToDeleteRows = false;
            this.DGVPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.DGVPedidos.Location = new System.Drawing.Point(20, 116);
            this.DGVPedidos.MultiSelect = false;
            this.DGVPedidos.Name = "DGVPedidos";
            this.DGVPedidos.ReadOnly = true;
            this.DGVPedidos.RowHeadersWidth = 51;
            this.DGVPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVPedidos.Size = new System.Drawing.Size(847, 244);
            this.DGVPedidos.TabIndex = 1;
            this.DGVPedidos.SelectionChanged += new System.EventHandler(this.GridPedidos_SelectionChanged);
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblPedido.Depth = 0;
            this.lblPedido.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPedido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPedido.Location = new System.Drawing.Point(20, 375);
            this.lblPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(286, 19);
            this.lblPedido.TabIndex = 2;
            this.lblPedido.Text = "Detalle de pedido seleccionado: ninguno";
            // 
            // DGVDetalle
            // 
            this.DGVDetalle.AllowUserToAddRows = false;
            this.DGVDetalle.AllowUserToDeleteRows = false;
            this.DGVDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDetalle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.DGVDetalle.Location = new System.Drawing.Point(20, 398);
            this.DGVDetalle.MultiSelect = false;
            this.DGVDetalle.Name = "DGVDetalle";
            this.DGVDetalle.ReadOnly = true;
            this.DGVDetalle.RowHeadersWidth = 51;
            this.DGVDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDetalle.Size = new System.Drawing.Size(847, 242);
            this.DGVDetalle.TabIndex = 3;
            // 
            // btnPreparacion
            // 
            this.btnPreparacion.AutoSize = false;
            this.btnPreparacion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPreparacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnPreparacion.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPreparacion.Depth = 0;
            this.btnPreparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPreparacion.HighEmphasis = true;
            this.btnPreparacion.Icon = null;
            this.btnPreparacion.Location = new System.Drawing.Point(24, 24);
            this.btnPreparacion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPreparacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPreparacion.Name = "btnPreparacion";
            this.btnPreparacion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPreparacion.Size = new System.Drawing.Size(149, 36);
            this.btnPreparacion.TabIndex = 5;
            this.btnPreparacion.Text = "Preparar Pedido";
            this.btnPreparacion.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPreparacion.UseAccentColor = false;
            this.btnPreparacion.UseVisualStyleBackColor = false;
            this.btnPreparacion.Click += new System.EventHandler(this.BtnPreparacion_Click);
            // 
            // btnListo
            // 
            this.btnListo.AutoSize = false;
            this.btnListo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnListo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnListo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnListo.Depth = 0;
            this.btnListo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnListo.HighEmphasis = true;
            this.btnListo.Icon = null;
            this.btnListo.Location = new System.Drawing.Point(196, 24);
            this.btnListo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnListo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnListo.Name = "btnListo";
            this.btnListo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnListo.Size = new System.Drawing.Size(149, 36);
            this.btnListo.TabIndex = 6;
            this.btnListo.Text = "Finalizar pedido";
            this.btnListo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnListo.UseAccentColor = false;
            this.btnListo.UseVisualStyleBackColor = false;
            this.btnListo.Click += new System.EventHandler(this.BtnListo_Click);
            // 
            // groupBoxControles
            // 
            this.groupBoxControles.Controls.Add(this.btnListo);
            this.groupBoxControles.Controls.Add(this.btnPreparacion);
            this.groupBoxControles.Location = new System.Drawing.Point(20, 19);
            this.groupBoxControles.Name = "groupBoxControles";
            this.groupBoxControles.Size = new System.Drawing.Size(370, 73);
            this.groupBoxControles.TabIndex = 7;
            this.groupBoxControles.TabStop = false;
            this.groupBoxControles.Text = "Opciones";
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.Location = new System.Drawing.Point(20, 95);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(58, 19);
            this.materialLabel1.TabIndex = 8;
            this.materialLabel1.Text = "Pedidos";
            // 
            // UserControlCocina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.materialLabel1);
            this.Controls.Add(this.groupBoxControles);
            this.Controls.Add(this.DGVDetalle);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.DGVPedidos);
            this.Name = "UserControlCocina";
            this.Size = new System.Drawing.Size(894, 675);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalle)).EndInit();
            this.groupBoxControles.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DGVPedidos;
        private MaterialSkin.Controls.MaterialLabel lblPedido;
        private System.Windows.Forms.DataGridView DGVDetalle;
        private MaterialSkin.Controls.MaterialButton btnPreparacion;
        private MaterialSkin.Controls.MaterialButton btnListo;
        private System.Windows.Forms.GroupBox groupBoxControles;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
    }
}
