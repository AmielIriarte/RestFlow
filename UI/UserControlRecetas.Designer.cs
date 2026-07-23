namespace UI
{
    partial class UserControlRecetas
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
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblNombreItem = new MaterialSkin.Controls.MaterialLabel();
            this.comboItemMenu = new System.Windows.Forms.ComboBox();
            this.lblInsumo = new MaterialSkin.Controls.MaterialLabel();
            this.comboInsumo = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new MaterialSkin.Controls.MaterialLabel();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarDetalle = new MaterialSkin.Controls.MaterialButton();
            this.btnQuitarDetalle = new MaterialSkin.Controls.MaterialButton();
            this.btnRegistrar = new MaterialSkin.Controls.MaterialButton();
            this.btnModificar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.gridDetalle = new System.Windows.Forms.DataGridView();
            this.gridRecetas = new System.Windows.Forms.DataGridView();
            this.lblDetalle = new MaterialSkin.Controls.MaterialLabel();
            this.lblRecetas = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecetas)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Location = new System.Drawing.Point(20, 24);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(141, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Gestión de recetas";
            //
            // lblNombreItem
            //
            this.lblNombreItem.AutoSize = true;
            this.lblNombreItem.Depth = 0;
            this.lblNombreItem.Location = new System.Drawing.Point(20, 68);
            this.lblNombreItem.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombreItem.Name = "lblNombreItem";
            this.lblNombreItem.Size = new System.Drawing.Size(98, 19);
            this.lblNombreItem.TabIndex = 1;
            this.lblNombreItem.Text = "Item / Plato";
            //
            // comboItemMenu
            //
            this.comboItemMenu.BackColor = System.Drawing.Color.White;
            this.comboItemMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboItemMenu.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboItemMenu.FormattingEnabled = true;
            this.comboItemMenu.Location = new System.Drawing.Point(20, 92);
            this.comboItemMenu.Name = "comboItemMenu";
            this.comboItemMenu.Size = new System.Drawing.Size(350, 25);
            this.comboItemMenu.TabIndex = 2;
            //
            // lblInsumo
            //
            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Depth = 0;
            this.lblInsumo.Location = new System.Drawing.Point(390, 68);
            this.lblInsumo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInsumo.Name = "lblInsumo";
            this.lblInsumo.Size = new System.Drawing.Size(56, 19);
            this.lblInsumo.TabIndex = 3;
            this.lblInsumo.Text = "Insumo";
            //
            // comboInsumo
            //
            this.comboInsumo.BackColor = System.Drawing.Color.White;
            this.comboInsumo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboInsumo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboInsumo.FormattingEnabled = true;
            this.comboInsumo.Location = new System.Drawing.Point(390, 92);
            this.comboInsumo.Name = "comboInsumo";
            this.comboInsumo.Size = new System.Drawing.Size(320, 25);
            this.comboInsumo.TabIndex = 4;
            //
            // lblCantidad
            //
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Depth = 0;
            this.lblCantidad.Location = new System.Drawing.Point(730, 68);
            this.lblCantidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(65, 19);
            this.lblCantidad.TabIndex = 5;
            this.lblCantidad.Text = "Cantidad";
            //
            // numCantidad
            //
            this.numCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numCantidad.Location = new System.Drawing.Point(730, 92);
            this.numCantidad.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(80, 24);
            this.numCantidad.TabIndex = 6;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAgregarDetalle
            //
            this.btnAgregarDetalle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarDetalle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarDetalle.Depth = 0;
            this.btnAgregarDetalle.HighEmphasis = true;
            this.btnAgregarDetalle.Icon = null;
            this.btnAgregarDetalle.Location = new System.Drawing.Point(830, 86);
            this.btnAgregarDetalle.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAgregarDetalle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarDetalle.Size = new System.Drawing.Size(88, 36);
            this.btnAgregarDetalle.TabIndex = 7;
            this.btnAgregarDetalle.Text = "Agregar";
            this.btnAgregarDetalle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarDetalle.UseAccentColor = false;
            this.btnAgregarDetalle.UseVisualStyleBackColor = true;
            this.btnAgregarDetalle.Click += new System.EventHandler(this.BtnAgregarDetalle_Click);
            //
            // btnQuitarDetalle
            //
            this.btnQuitarDetalle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarDetalle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarDetalle.Depth = 0;
            this.btnQuitarDetalle.HighEmphasis = true;
            this.btnQuitarDetalle.Icon = null;
            this.btnQuitarDetalle.Location = new System.Drawing.Point(950, 86);
            this.btnQuitarDetalle.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnQuitarDetalle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarDetalle.Name = "btnQuitarDetalle";
            this.btnQuitarDetalle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarDetalle.Size = new System.Drawing.Size(77, 36);
            this.btnQuitarDetalle.TabIndex = 8;
            this.btnQuitarDetalle.Text = "Quitar";
            this.btnQuitarDetalle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarDetalle.UseAccentColor = false;
            this.btnQuitarDetalle.UseVisualStyleBackColor = true;
            this.btnQuitarDetalle.Click += new System.EventHandler(this.BtnQuitarDetalle_Click);
            //
            // btnRegistrar
            //
            this.btnRegistrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegistrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegistrar.Depth = 0;
            this.btnRegistrar.HighEmphasis = true;
            this.btnRegistrar.Icon = null;
            this.btnRegistrar.Location = new System.Drawing.Point(20, 314);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegistrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegistrar.Size = new System.Drawing.Size(99, 36);
            this.btnRegistrar.TabIndex = 11;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegistrar.UseAccentColor = false;
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            //
            // btnModificar
            //
            this.btnModificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificar.Depth = 0;
            this.btnModificar.HighEmphasis = true;
            this.btnModificar.Icon = null;
            this.btnModificar.Location = new System.Drawing.Point(130, 314);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnModificar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnModificar.Size = new System.Drawing.Size(99, 36);
            this.btnModificar.TabIndex = 12;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificar.UseAccentColor = false;
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEliminar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEliminar.Depth = 0;
            this.btnEliminar.HighEmphasis = true;
            this.btnEliminar.Icon = null;
            this.btnEliminar.Location = new System.Drawing.Point(240, 314);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminar.Size = new System.Drawing.Size(88, 36);
            this.btnEliminar.TabIndex = 13;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminar.UseAccentColor = false;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(340, 314);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(79, 36);
            this.btnLimpiar.TabIndex = 14;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            //
            // gridDetalle
            //
            this.gridDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.Location = new System.Drawing.Point(20, 160);
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersWidth = 51;
            this.gridDetalle.Size = new System.Drawing.Size(1340, 140);
            this.gridDetalle.TabIndex = 10;
            //
            // gridRecetas
            //
            this.gridRecetas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridRecetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRecetas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridRecetas.Location = new System.Drawing.Point(20, 390);
            this.gridRecetas.Name = "gridRecetas";
            this.gridRecetas.ReadOnly = true;
            this.gridRecetas.RowHeadersWidth = 51;
            this.gridRecetas.Size = new System.Drawing.Size(1340, 362);
            this.gridRecetas.TabIndex = 16;
            this.gridRecetas.SelectionChanged += new System.EventHandler(this.GridRecetas_SelectionChanged);
            //
            // lblDetalle
            //
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Depth = 0;
            this.lblDetalle.Location = new System.Drawing.Point(20, 136);
            this.lblDetalle.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(118, 19);
            this.lblDetalle.TabIndex = 9;
            this.lblDetalle.Text = "Detalle de receta";
            //
            // lblRecetas
            //
            this.lblRecetas.AutoSize = true;
            this.lblRecetas.Depth = 0;
            this.lblRecetas.Location = new System.Drawing.Point(20, 366);
            this.lblRecetas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblRecetas.Name = "lblRecetas";
            this.lblRecetas.Size = new System.Drawing.Size(122, 19);
            this.lblRecetas.TabIndex = 15;
            this.lblRecetas.Text = "Recetas cargadas";
            //
            // UserControlRecetas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblRecetas);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.gridRecetas);
            this.Controls.Add(this.gridDetalle);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnQuitarDetalle);
            this.Controls.Add(this.btnAgregarDetalle);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.comboInsumo);
            this.Controls.Add(this.lblInsumo);
            this.Controls.Add(this.comboItemMenu);
            this.Controls.Add(this.lblNombreItem);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlRecetas";
            this.Size = new System.Drawing.Size(1400, 802);
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecetas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblNombreItem;
        private System.Windows.Forms.ComboBox comboItemMenu;
        private MaterialSkin.Controls.MaterialLabel lblInsumo;
        private System.Windows.Forms.ComboBox comboInsumo;
        private MaterialSkin.Controls.MaterialLabel lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private MaterialSkin.Controls.MaterialButton btnAgregarDetalle;
        private MaterialSkin.Controls.MaterialButton btnQuitarDetalle;
        private MaterialSkin.Controls.MaterialButton btnRegistrar;
        private MaterialSkin.Controls.MaterialButton btnModificar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private System.Windows.Forms.DataGridView gridDetalle;
        private System.Windows.Forms.DataGridView gridRecetas;
        private MaterialSkin.Controls.MaterialLabel lblDetalle;
        private MaterialSkin.Controls.MaterialLabel lblRecetas;
    }
}
