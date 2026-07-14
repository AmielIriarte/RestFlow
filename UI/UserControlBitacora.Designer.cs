namespace UI
{
    partial class UserControlBitacora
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
            this.lblAccion = new MaterialSkin.Controls.MaterialLabel();
            this.comboAccion = new MaterialSkin.Controls.MaterialComboBox();
            this.lblUsuario = new MaterialSkin.Controls.MaterialLabel();
            this.txtUsuarioId = new MaterialSkin.Controls.MaterialTextBox2();
            this.lblDesde = new MaterialSkin.Controls.MaterialLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MaterialSkin.Controls.MaterialLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnExportar = new MaterialSkin.Controls.MaterialButton();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.gridBitacora = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridBitacora)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Location = new System.Drawing.Point(20, 22);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(152, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Consulta de bitácora";
            // 
            // lblAccion
            // 
            this.lblAccion.AutoSize = true;
            this.lblAccion.Depth = 0;
            this.lblAccion.Location = new System.Drawing.Point(20, 70);
            this.lblAccion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblAccion.Name = "lblAccion";
            this.lblAccion.Size = new System.Drawing.Size(52, 19);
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
            this.comboAccion.Location = new System.Drawing.Point(78, 60);
            this.comboAccion.MaxDropDownItems = 4;
            this.comboAccion.MouseState = MaterialSkin.MouseState.OUT;
            this.comboAccion.Name = "comboAccion";
            this.comboAccion.Size = new System.Drawing.Size(180, 35);
            this.comboAccion.StartIndex = 0;
            this.comboAccion.TabIndex = 2;
            this.comboAccion.UseTallSize = false;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Depth = 0;
            this.lblUsuario.Location = new System.Drawing.Point(288, 70);
            this.lblUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(58, 19);
            this.lblUsuario.TabIndex = 3;
            this.lblUsuario.Text = "Id Usuario";
            // 
            // txtUsuarioId
            // 
            this.txtUsuarioId.AnimateReadOnly = false;
            this.txtUsuarioId.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtUsuarioId.Depth = 0;
            this.txtUsuarioId.HideSelection = true;
            this.txtUsuarioId.Hint = "";
            this.txtUsuarioId.LeadingIcon = null;
            this.txtUsuarioId.Location = new System.Drawing.Point(352, 53);
            this.txtUsuarioId.MaxLength = 32767;
            this.txtUsuarioId.MouseState = MaterialSkin.MouseState.OUT;
            this.txtUsuarioId.Name = "txtUsuarioId";
            this.txtUsuarioId.PasswordChar = '\0';
            this.txtUsuarioId.PrefixSuffixText = null;
            this.txtUsuarioId.ReadOnly = false;
            this.txtUsuarioId.SelectedText = "";
            this.txtUsuarioId.SelectionLength = 0;
            this.txtUsuarioId.SelectionStart = 0;
            this.txtUsuarioId.ShortcutsEnabled = true;
            this.txtUsuarioId.Size = new System.Drawing.Size(110, 48);
            this.txtUsuarioId.TabIndex = 4;
            this.txtUsuarioId.TabStop = true;
            this.txtUsuarioId.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUsuarioId.TrailingIcon = null;
            this.txtUsuarioId.UseSystemPasswordChar = false;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Depth = 0;
            this.lblDesde.Location = new System.Drawing.Point(492, 70);
            this.lblDesde.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(49, 19);
            this.lblDesde.TabIndex = 5;
            this.lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(548, 68);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(130, 22);
            this.dtpDesde.TabIndex = 6;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Depth = 0;
            this.lblHasta.Location = new System.Drawing.Point(708, 70);
            this.lblHasta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(45, 19);
            this.lblHasta.TabIndex = 7;
            this.lblHasta.Text = "Hasta";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(760, 68);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(130, 22);
            this.dtpHasta.TabIndex = 8;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFiltrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnFiltrar.Depth = 0;
            this.btnFiltrar.HighEmphasis = true;
            this.btnFiltrar.Icon = null;
            this.btnFiltrar.Location = new System.Drawing.Point(20, 105);
            this.btnFiltrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnFiltrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnFiltrar.Size = new System.Drawing.Size(76, 36);
            this.btnFiltrar.TabIndex = 9;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFiltrar.UseAccentColor = false;
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.BtnFiltrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(116, 105);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(83, 36);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExportar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExportar.Depth = 0;
            this.btnExportar.HighEmphasis = true;
            this.btnExportar.Icon = null;
            this.btnExportar.Location = new System.Drawing.Point(219, 105);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnExportar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExportar.Size = new System.Drawing.Size(91, 36);
            this.btnExportar.TabIndex = 11;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExportar.UseAccentColor = false;
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.BtnExportar_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.Location = new System.Drawing.Point(330, 114);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(161, 19);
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
            this.gridBitacora.Size = new System.Drawing.Size(1348, 621);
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
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.txtUsuarioId);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.comboAccion);
            this.Controls.Add(this.lblAccion);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlBitacora";
            this.Size = new System.Drawing.Size(1400, 802);
            ((System.ComponentModel.ISupportInitialize)(this.gridBitacora)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblAccion;
        private MaterialSkin.Controls.MaterialComboBox comboAccion;
        private MaterialSkin.Controls.MaterialLabel lblUsuario;
        private MaterialSkin.Controls.MaterialTextBox2 txtUsuarioId;
        private MaterialSkin.Controls.MaterialLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MaterialSkin.Controls.MaterialLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MaterialSkin.Controls.MaterialButton btnFiltrar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnExportar;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private System.Windows.Forms.DataGridView gridBitacora;
    }
}
