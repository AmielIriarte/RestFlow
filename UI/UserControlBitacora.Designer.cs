namespace UI
{
    partial class UserControlBitacora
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
            this.lblAccion = new MaterialSkin.Controls.MaterialLabel();
            this.comboAccion = new MaterialSkin.Controls.MaterialComboBox();
            this.lblUsuario = new MaterialSkin.Controls.MaterialLabel();
            this.txtUsuarioId = new System.Windows.Forms.TextBox();
            this.lblDesde = new MaterialSkin.Controls.MaterialLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MaterialSkin.Controls.MaterialLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnExportar = new MaterialSkin.Controls.MaterialButton();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.gridBitacora = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridBitacora)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAccion
            // 
            this.lblAccion.AutoSize = true;
            this.lblAccion.Depth = 0;
            this.lblAccion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAccion.Location = new System.Drawing.Point(36, 48);
            this.lblAccion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblAccion.Name = "lblAccion";
            this.lblAccion.Size = new System.Drawing.Size(49, 19);
            this.lblAccion.TabIndex = 1;
            this.lblAccion.Text = "Acción";
            // 
            // comboAccion
            // 
            this.comboAccion.AutoResize = false;
            this.comboAccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboAccion.Depth = 0;
            this.comboAccion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboAccion.DropDownHeight = 118;
            this.comboAccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAccion.DropDownWidth = 180;
            this.comboAccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboAccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboAccion.FormattingEnabled = true;
            this.comboAccion.IntegralHeight = false;
            this.comboAccion.ItemHeight = 29;
            this.comboAccion.Location = new System.Drawing.Point(94, 38);
            this.comboAccion.MaxDropDownItems = 4;
            this.comboAccion.MouseState = MaterialSkin.MouseState.OUT;
            this.comboAccion.Name = "comboAccion";
            this.comboAccion.Size = new System.Drawing.Size(180, 35);
            this.comboAccion.StartIndex = 0;
            this.comboAccion.TabIndex = 2;
            this.comboAccion.UseTallSize = false;
            this.comboAccion.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Depth = 0;
            this.lblUsuario.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblUsuario.Location = new System.Drawing.Point(307, 48);
            this.lblUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(72, 19);
            this.lblUsuario.TabIndex = 3;
            this.lblUsuario.Text = "Id Usuario";
            // 
            // txtUsuarioId
            // 
            this.txtUsuarioId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtUsuarioId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuarioId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtUsuarioId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtUsuarioId.Location = new System.Drawing.Point(385, 44);
            this.txtUsuarioId.Name = "txtUsuarioId";
            this.txtUsuarioId.Size = new System.Drawing.Size(110, 23);
            this.txtUsuarioId.TabIndex = 4;
            this.txtUsuarioId.TextChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Depth = 0;
            this.lblDesde.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDesde.Location = new System.Drawing.Point(522, 48);
            this.lblDesde.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(45, 19);
            this.lblDesde.TabIndex = 5;
            this.lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(578, 46);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(130, 22);
            this.dtpDesde.TabIndex = 6;
            this.dtpDesde.ValueChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Depth = 0;
            this.lblHasta.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHasta.Location = new System.Drawing.Point(715, 48);
            this.lblHasta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(43, 19);
            this.lblHasta.TabIndex = 7;
            this.lblHasta.Text = "Hasta";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(767, 46);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(130, 22);
            this.dtpHasta.TabIndex = 8;
            this.dtpHasta.ValueChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(615, 92);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(130, 36);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.AutoSize = false;
            this.btnExportar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExportar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExportar.Depth = 0;
            this.btnExportar.HighEmphasis = true;
            this.btnExportar.Icon = null;
            this.btnExportar.Location = new System.Drawing.Point(767, 92);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnExportar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExportar.Size = new System.Drawing.Size(130, 36);
            this.btnExportar.TabIndex = 11;
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExportar.UseAccentColor = false;
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.BtnExportar_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTotal.Location = new System.Drawing.Point(36, 109);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(166, 19);
            this.lblTotal.TabIndex = 12;
            this.lblTotal.Text = "Eventos encontrados: 0";
            // 
            // gridBitacora
            // 
            this.gridBitacora.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridBitacora.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBitacora.Location = new System.Drawing.Point(20, 155);
            this.gridBitacora.Name = "gridBitacora";
            this.gridBitacora.ReadOnly = true;
            this.gridBitacora.RowHeadersWidth = 51;
            this.gridBitacora.Size = new System.Drawing.Size(904, 621);
            this.gridBitacora.TabIndex = 13;
            // 
            // UserControlBitacora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridBitacora);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.txtUsuarioId);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.comboAccion);
            this.Controls.Add(this.lblAccion);
            this.Name = "UserControlBitacora";
            this.Size = new System.Drawing.Size(956, 802);
            ((System.ComponentModel.ISupportInitialize)(this.gridBitacora)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel lblAccion;
        private MaterialSkin.Controls.MaterialComboBox comboAccion;
        private MaterialSkin.Controls.MaterialLabel lblUsuario;
        private System.Windows.Forms.TextBox txtUsuarioId;
        private MaterialSkin.Controls.MaterialLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MaterialSkin.Controls.MaterialLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnExportar;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.DataGridView gridBitacora;
    }
}
