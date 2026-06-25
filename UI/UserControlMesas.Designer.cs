namespace UI
{
    partial class UserControlMesas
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
            this.numNroMesa = new System.Windows.Forms.NumericUpDown();
            this.numCapacidad = new System.Windows.Forms.NumericUpDown();
            this.comboEstado = new MaterialSkin.Controls.MaterialComboBox();
            this.gridMesas = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new MaterialSkin.Controls.MaterialButton();
            this.btnModificar = new MaterialSkin.Controls.MaterialButton();
            this.btnOcupar = new MaterialSkin.Controls.MaterialButton();
            this.btnLiberar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.lblNroMesa = new MaterialSkin.Controls.MaterialLabel();
            this.lblCapacidad = new MaterialSkin.Controls.MaterialLabel();
            this.lblEstado = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numNroMesa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMesas)).BeginInit();
            this.SuspendLayout();
            // 
            // numNroMesa
            // 
            this.numNroMesa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numNroMesa.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numNroMesa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numNroMesa.Location = new System.Drawing.Point(110, 74);
            this.numNroMesa.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNroMesa.Name = "numNroMesa";
            this.numNroMesa.Size = new System.Drawing.Size(100, 24);
            this.numNroMesa.TabIndex = 0;
            this.numNroMesa.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numCapacidad
            // 
            this.numCapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numCapacidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numCapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numCapacidad.Location = new System.Drawing.Point(110, 108);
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
            this.numCapacidad.Size = new System.Drawing.Size(100, 24);
            this.numCapacidad.TabIndex = 1;
            this.numCapacidad.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // comboEstado
            // 
            this.comboEstado.AutoResize = false;
            this.comboEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboEstado.Depth = 0;
            this.comboEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboEstado.DropDownHeight = 118;
            this.comboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEstado.DropDownWidth = 121;
            this.comboEstado.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboEstado.FormattingEnabled = true;
            this.comboEstado.IntegralHeight = false;
            this.comboEstado.ItemHeight = 29;
            this.comboEstado.Location = new System.Drawing.Point(380, 74);
            this.comboEstado.MaxDropDownItems = 4;
            this.comboEstado.MouseState = MaterialSkin.MouseState.OUT;
            this.comboEstado.Name = "comboEstado";
            this.comboEstado.Size = new System.Drawing.Size(120, 35);
            this.comboEstado.StartIndex = 0;
            this.comboEstado.TabIndex = 2;
            this.comboEstado.UseTallSize = false;
            // 
            // gridMesas
            // 
            this.gridMesas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridMesas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMesas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMesas.Location = new System.Drawing.Point(20, 194);
            this.gridMesas.Name = "gridMesas";
            this.gridMesas.ReadOnly = true;
            this.gridMesas.RowHeadersWidth = 51;
            this.gridMesas.Size = new System.Drawing.Size(1340, 560);
            this.gridMesas.TabIndex = 8;
            this.gridMesas.SelectionChanged += new System.EventHandler(this.GridMesas_SelectionChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRegistrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegistrar.Depth = 0;
            this.btnRegistrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRegistrar.HighEmphasis = true;
            this.btnRegistrar.Icon = null;
            this.btnRegistrar.Location = new System.Drawing.Point(20, 146);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegistrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegistrar.Size = new System.Drawing.Size(99, 36);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegistrar.UseAccentColor = false;
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnModificar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificar.Depth = 0;
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnModificar.HighEmphasis = true;
            this.btnModificar.Icon = null;
            this.btnModificar.Location = new System.Drawing.Point(120, 146);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnModificar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnModificar.Size = new System.Drawing.Size(99, 36);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificar.UseAccentColor = false;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnOcupar
            // 
            this.btnOcupar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOcupar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnOcupar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOcupar.Depth = 0;
            this.btnOcupar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnOcupar.HighEmphasis = true;
            this.btnOcupar.Icon = null;
            this.btnOcupar.Location = new System.Drawing.Point(220, 146);
            this.btnOcupar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnOcupar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOcupar.Name = "btnOcupar";
            this.btnOcupar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOcupar.Size = new System.Drawing.Size(79, 36);
            this.btnOcupar.TabIndex = 5;
            this.btnOcupar.Text = "Ocupar";
            this.btnOcupar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOcupar.UseAccentColor = false;
            this.btnOcupar.UseVisualStyleBackColor = false;
            this.btnOcupar.Click += new System.EventHandler(this.BtnOcupar_Click);
            // 
            // btnLiberar
            // 
            this.btnLiberar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLiberar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLiberar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLiberar.Depth = 0;
            this.btnLiberar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLiberar.HighEmphasis = true;
            this.btnLiberar.Icon = null;
            this.btnLiberar.Location = new System.Drawing.Point(320, 146);
            this.btnLiberar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLiberar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLiberar.Name = "btnLiberar";
            this.btnLiberar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLiberar.Size = new System.Drawing.Size(79, 36);
            this.btnLiberar.TabIndex = 6;
            this.btnLiberar.Text = "Liberar";
            this.btnLiberar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLiberar.UseAccentColor = false;
            this.btnLiberar.UseVisualStyleBackColor = false;
            this.btnLiberar.Click += new System.EventHandler(this.BtnLiberar_Click);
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
            this.btnLimpiar.Location = new System.Drawing.Point(420, 146);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(79, 36);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // lblNroMesa
            // 
            this.lblNroMesa.AutoSize = true;
            this.lblNroMesa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblNroMesa.Depth = 0;
            this.lblNroMesa.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNroMesa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblNroMesa.Location = new System.Drawing.Point(20, 76);
            this.lblNroMesa.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNroMesa.Name = "lblNroMesa";
            this.lblNroMesa.Size = new System.Drawing.Size(69, 19);
            this.lblNroMesa.TabIndex = 9;
            this.lblNroMesa.Text = "Nro Mesa";
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblCapacidad.Depth = 0;
            this.lblCapacidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCapacidad.Location = new System.Drawing.Point(20, 111);
            this.lblCapacidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(77, 19);
            this.lblCapacidad.TabIndex = 10;
            this.lblCapacidad.Text = "Capacidad";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblEstado.Depth = 0;
            this.lblEstado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblEstado.Location = new System.Drawing.Point(330, 76);
            this.lblEstado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(50, 19);
            this.lblEstado.TabIndex = 11;
            this.lblEstado.Text = "Estado";
            // 
            // FormMesas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblCapacidad);
            this.Controls.Add(this.lblNroMesa);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnLiberar);
            this.Controls.Add(this.btnOcupar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.gridMesas);
            this.Controls.Add(this.comboEstado);
            this.Controls.Add(this.numCapacidad);
            this.Controls.Add(this.numNroMesa);
            this.Name = "UserControlMesas";
                        this.Text = "Gestión de Mesas";
            ((System.ComponentModel.ISupportInitialize)(this.numNroMesa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMesas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.NumericUpDown numNroMesa;
        private System.Windows.Forms.NumericUpDown numCapacidad;
        private MaterialSkin.Controls.MaterialComboBox comboEstado;
        private System.Windows.Forms.DataGridView gridMesas;
        private MaterialSkin.Controls.MaterialButton btnRegistrar;
        private MaterialSkin.Controls.MaterialButton btnModificar;
        private MaterialSkin.Controls.MaterialButton btnOcupar;
        private MaterialSkin.Controls.MaterialButton btnLiberar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialLabel lblNroMesa;
        private MaterialSkin.Controls.MaterialLabel lblCapacidad;
        private MaterialSkin.Controls.MaterialLabel lblEstado;
    }
}



