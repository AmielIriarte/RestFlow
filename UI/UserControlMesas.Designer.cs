namespace UI
{
    partial class UserControlMesas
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
            this.numCapacidad = new System.Windows.Forms.NumericUpDown();
            this.comboHabilitacion = new MaterialSkin.Controls.MaterialComboBox();
            this.comboFiltroEstado = new MaterialSkin.Controls.MaterialComboBox();
            this.DGVMesas = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new MaterialSkin.Controls.MaterialButton();
            this.btnModificar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.lblCapacidad = new MaterialSkin.Controls.MaterialLabel();
            this.lblHabilitacion = new MaterialSkin.Controls.MaterialLabel();
            this.lblFiltroEstado = new MaterialSkin.Controls.MaterialLabel();
            this.lblComentarios = new MaterialSkin.Controls.MaterialLabel();
            this.txtComentarios = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.comboFiltroHabilitacion = new MaterialSkin.Controls.MaterialComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVMesas)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // numCapacidad
            // 
            this.numCapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numCapacidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numCapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numCapacidad.Location = new System.Drawing.Point(123, 59);
            this.numCapacidad.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numCapacidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCapacidad.Name = "numCapacidad";
            this.numCapacidad.Size = new System.Drawing.Size(100, 23);
            this.numCapacidad.TabIndex = 1;
            this.numCapacidad.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // comboHabilitacion
            // 
            this.comboHabilitacion.AutoResize = false;
            this.comboHabilitacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboHabilitacion.Depth = 0;
            this.comboHabilitacion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboHabilitacion.DropDownHeight = 118;
            this.comboHabilitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHabilitacion.DropDownWidth = 121;
            this.comboHabilitacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboHabilitacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboHabilitacion.FormattingEnabled = true;
            this.comboHabilitacion.IntegralHeight = false;
            this.comboHabilitacion.ItemHeight = 29;
            this.comboHabilitacion.Location = new System.Drawing.Point(350, 59);
            this.comboHabilitacion.MaxDropDownItems = 4;
            this.comboHabilitacion.MouseState = MaterialSkin.MouseState.OUT;
            this.comboHabilitacion.Name = "comboHabilitacion";
            this.comboHabilitacion.Size = new System.Drawing.Size(140, 35);
            this.comboHabilitacion.StartIndex = 0;
            this.comboHabilitacion.TabIndex = 2;
            this.comboHabilitacion.UseTallSize = false;
            // 
            // comboFiltroEstado
            // 
            this.comboFiltroEstado.AutoResize = false;
            this.comboFiltroEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboFiltroEstado.Depth = 0;
            this.comboFiltroEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboFiltroEstado.DropDownHeight = 118;
            this.comboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroEstado.DropDownWidth = 121;
            this.comboFiltroEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboFiltroEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboFiltroEstado.FormattingEnabled = true;
            this.comboFiltroEstado.IntegralHeight = false;
            this.comboFiltroEstado.ItemHeight = 29;
            this.comboFiltroEstado.Location = new System.Drawing.Point(81, 18);
            this.comboFiltroEstado.MaxDropDownItems = 4;
            this.comboFiltroEstado.MouseState = MaterialSkin.MouseState.OUT;
            this.comboFiltroEstado.Name = "comboFiltroEstado";
            this.comboFiltroEstado.Size = new System.Drawing.Size(160, 35);
            this.comboFiltroEstado.StartIndex = 0;
            this.comboFiltroEstado.TabIndex = 7;
            this.comboFiltroEstado.UseTallSize = false;
            this.comboFiltroEstado.SelectedIndexChanged += new System.EventHandler(this.comboFiltroEstado_SelectedIndexChanged);
            // 
            // gridMesas
            // 
            this.DGVMesas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVMesas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.DGVMesas.Location = new System.Drawing.Point(20, 205);
            this.DGVMesas.Name = "gridMesas";
            this.DGVMesas.ReadOnly = true;
            this.DGVMesas.RowHeadersWidth = 51;
            this.DGVMesas.Size = new System.Drawing.Size(924, 560);
            this.DGVMesas.TabIndex = 9;
            this.DGVMesas.SelectionChanged += new System.EventHandler(this.GridMesas_SelectionChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.AutoSize = false;
            this.btnRegistrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRegistrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegistrar.Depth = 0;
            this.btnRegistrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRegistrar.HighEmphasis = true;
            this.btnRegistrar.Icon = null;
            this.btnRegistrar.Location = new System.Drawing.Point(33, 136);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegistrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegistrar.Size = new System.Drawing.Size(99, 36);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegistrar.UseAccentColor = false;
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.AutoSize = false;
            this.btnModificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnModificar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificar.Depth = 0;
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnModificar.HighEmphasis = true;
            this.btnModificar.Icon = null;
            this.btnModificar.Location = new System.Drawing.Point(156, 136);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnModificar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnModificar.Size = new System.Drawing.Size(99, 36);
            this.btnModificar.TabIndex = 5;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificar.UseAccentColor = false;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(278, 136);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(93, 36);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblCapacidad.Depth = 0;
            this.lblCapacidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCapacidad.Location = new System.Drawing.Point(33, 61);
            this.lblCapacidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(77, 19);
            this.lblCapacidad.TabIndex = 11;
            this.lblCapacidad.Text = "Capacidad";
            // 
            // lblHabilitacion
            // 
            this.lblHabilitacion.AutoSize = true;
            this.lblHabilitacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblHabilitacion.Depth = 0;
            this.lblHabilitacion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHabilitacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblHabilitacion.Location = new System.Drawing.Point(255, 61);
            this.lblHabilitacion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHabilitacion.Name = "lblHabilitacion";
            this.lblHabilitacion.Size = new System.Drawing.Size(86, 19);
            this.lblHabilitacion.TabIndex = 12;
            this.lblHabilitacion.Text = "Habilitación";
            // 
            // lblFiltroEstado
            // 
            this.lblFiltroEstado.AutoSize = true;
            this.lblFiltroEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblFiltroEstado.Depth = 0;
            this.lblFiltroEstado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFiltroEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFiltroEstado.Location = new System.Drawing.Point(25, 28);
            this.lblFiltroEstado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFiltroEstado.Name = "lblFiltroEstado";
            this.lblFiltroEstado.Size = new System.Drawing.Size(50, 19);
            this.lblFiltroEstado.TabIndex = 14;
            this.lblFiltroEstado.Text = "Estado";
            // 
            // lblComentarios
            // 
            this.lblComentarios.AutoSize = true;
            this.lblComentarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblComentarios.Depth = 0;
            this.lblComentarios.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblComentarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblComentarios.Location = new System.Drawing.Point(516, 60);
            this.lblComentarios.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblComentarios.Name = "lblComentarios";
            this.lblComentarios.Size = new System.Drawing.Size(91, 19);
            this.lblComentarios.TabIndex = 13;
            this.lblComentarios.Text = "Comentarios";
            // 
            // txtComentarios
            // 
            this.txtComentarios.BackColor = System.Drawing.Color.White;
            this.txtComentarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtComentarios.Location = new System.Drawing.Point(626, 58);
            this.txtComentarios.MaxLength = 500;
            this.txtComentarios.Multiline = true;
            this.txtComentarios.Name = "txtComentarios";
            this.txtComentarios.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComentarios.Size = new System.Drawing.Size(294, 24);
            this.txtComentarios.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.materialLabel1);
            this.groupBox1.Controls.Add(this.comboFiltroHabilitacion);
            this.groupBox1.Controls.Add(this.lblFiltroEstado);
            this.groupBox1.Controls.Add(this.comboFiltroEstado);
            this.groupBox1.Location = new System.Drawing.Point(412, 125);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(532, 61);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filtros";
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.Location = new System.Drawing.Point(264, 28);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(86, 19);
            this.materialLabel1.TabIndex = 18;
            this.materialLabel1.Text = "Habilitacion";
            // 
            // comboFiltroHabilitacion
            // 
            this.comboFiltroHabilitacion.AutoResize = false;
            this.comboFiltroHabilitacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboFiltroHabilitacion.Depth = 0;
            this.comboFiltroHabilitacion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboFiltroHabilitacion.DropDownHeight = 118;
            this.comboFiltroHabilitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroHabilitacion.DropDownWidth = 121;
            this.comboFiltroHabilitacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboFiltroHabilitacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboFiltroHabilitacion.FormattingEnabled = true;
            this.comboFiltroHabilitacion.IntegralHeight = false;
            this.comboFiltroHabilitacion.ItemHeight = 29;
            this.comboFiltroHabilitacion.Location = new System.Drawing.Point(356, 17);
            this.comboFiltroHabilitacion.MaxDropDownItems = 4;
            this.comboFiltroHabilitacion.MouseState = MaterialSkin.MouseState.OUT;
            this.comboFiltroHabilitacion.Name = "comboFiltroHabilitacion";
            this.comboFiltroHabilitacion.Size = new System.Drawing.Size(160, 35);
            this.comboFiltroHabilitacion.StartIndex = 0;
            this.comboFiltroHabilitacion.TabIndex = 17;
            this.comboFiltroHabilitacion.UseTallSize = false;
            this.comboFiltroHabilitacion.SelectedIndexChanged += new System.EventHandler(this.comboFiltroHabilitacion_SelectedIndexChanged);
            // 
            // UserControlMesas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtComentarios);
            this.Controls.Add(this.lblComentarios);
            this.Controls.Add(this.lblHabilitacion);
            this.Controls.Add(this.lblCapacidad);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.DGVMesas);
            this.Controls.Add(this.comboHabilitacion);
            this.Controls.Add(this.numCapacidad);
            this.Name = "UserControlMesas";
            this.Size = new System.Drawing.Size(987, 802);
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVMesas)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numCapacidad;
        private MaterialSkin.Controls.MaterialComboBox comboHabilitacion;
        private MaterialSkin.Controls.MaterialComboBox comboFiltroEstado;
        private System.Windows.Forms.DataGridView DGVMesas;
        private MaterialSkin.Controls.MaterialButton btnRegistrar;
        private MaterialSkin.Controls.MaterialButton btnModificar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialLabel lblCapacidad;
        private MaterialSkin.Controls.MaterialLabel lblHabilitacion;
        private MaterialSkin.Controls.MaterialLabel lblFiltroEstado;
        private MaterialSkin.Controls.MaterialLabel lblComentarios;
        private System.Windows.Forms.TextBox txtComentarios;
        private System.Windows.Forms.GroupBox groupBox1;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialComboBox comboFiltroHabilitacion;
    }
}
