namespace UI
{
    partial class UserControlReservas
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
            this.comboClientes = new MaterialSkin.Controls.MaterialComboBox();
            this.comboMesas = new MaterialSkin.Controls.MaterialComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.numPersonas = new System.Windows.Forms.NumericUpDown();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.DGVReservas = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new MaterialSkin.Controls.MaterialButton();
            this.btnModificar = new MaterialSkin.Controls.MaterialButton();
            this.btnCancelar = new MaterialSkin.Controls.MaterialButton();
            this.btnConfirmar = new MaterialSkin.Controls.MaterialButton();
            this.lblCliente = new MaterialSkin.Controls.MaterialLabel();
            this.lblMesa = new MaterialSkin.Controls.MaterialLabel();
            this.lblFecha = new MaterialSkin.Controls.MaterialLabel();
            this.lblPersonas = new MaterialSkin.Controls.MaterialLabel();
            this.lblObs = new MaterialSkin.Controls.MaterialLabel();
            this.lblDisponibilidad = new MaterialSkin.Controls.MaterialLabel();
            this.lblReservas = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numPersonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVReservas)).BeginInit();
            this.SuspendLayout();
            // 
            // comboClientes
            // 
            this.comboClientes.AutoResize = false;
            this.comboClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboClientes.Depth = 0;
            this.comboClientes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboClientes.DropDownHeight = 118;
            this.comboClientes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboClientes.DropDownWidth = 121;
            this.comboClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboClientes.FormattingEnabled = true;
            this.comboClientes.IntegralHeight = false;
            this.comboClientes.ItemHeight = 29;
            this.comboClientes.Location = new System.Drawing.Point(147, 24);
            this.comboClientes.MaxDropDownItems = 4;
            this.comboClientes.MouseState = MaterialSkin.MouseState.OUT;
            this.comboClientes.Name = "comboClientes";
            this.comboClientes.Size = new System.Drawing.Size(327, 35);
            this.comboClientes.StartIndex = 0;
            this.comboClientes.TabIndex = 0;
            this.comboClientes.UseTallSize = false;
            // 
            // comboMesas
            // 
            this.comboMesas.AutoResize = false;
            this.comboMesas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboMesas.Depth = 0;
            this.comboMesas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboMesas.DropDownHeight = 118;
            this.comboMesas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMesas.DropDownWidth = 121;
            this.comboMesas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboMesas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboMesas.FormattingEnabled = true;
            this.comboMesas.IntegralHeight = false;
            this.comboMesas.ItemHeight = 29;
            this.comboMesas.Location = new System.Drawing.Point(147, 74);
            this.comboMesas.MaxDropDownItems = 4;
            this.comboMesas.MouseState = MaterialSkin.MouseState.OUT;
            this.comboMesas.Name = "comboMesas";
            this.comboMesas.Size = new System.Drawing.Size(327, 35);
            this.comboMesas.StartIndex = 0;
            this.comboMesas.TabIndex = 1;
            this.comboMesas.UseTallSize = false;
            // 
            // dtpFecha
            // 
            this.dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.Location = new System.Drawing.Point(572, 78);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.ShowUpDown = true;
            this.dtpFecha.Size = new System.Drawing.Size(200, 22);
            this.dtpFecha.TabIndex = 2;
            this.dtpFecha.ValueChanged += new System.EventHandler(this.FiltroDisponibilidad_Changed);
            // 
            // numPersonas
            // 
            this.numPersonas.Location = new System.Drawing.Point(559, 30);
            this.numPersonas.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numPersonas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPersonas.Name = "numPersonas";
            this.numPersonas.Size = new System.Drawing.Size(80, 22);
            this.numPersonas.TabIndex = 3;
            this.numPersonas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPersonas.ValueChanged += new System.EventHandler(this.FiltroDisponibilidad_Changed);
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(147, 126);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(628, 22);
            this.txtObservaciones.TabIndex = 4;
            // 
            // DGVReservas
            // 
            this.DGVReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVReservas.Location = new System.Drawing.Point(33, 264);
            this.DGVReservas.Name = "DGVReservas";
            this.DGVReservas.ReadOnly = true;
            this.DGVReservas.RowHeadersWidth = 51;
            this.DGVReservas.Size = new System.Drawing.Size(867, 412);
            this.DGVReservas.TabIndex = 10;
            this.DGVReservas.SelectionChanged += new System.EventHandler(this.DGVReservas_SelectionChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.AutoSize = false;
            this.btnRegistrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegistrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegistrar.Depth = 0;
            this.btnRegistrar.HighEmphasis = true;
            this.btnRegistrar.Icon = null;
            this.btnRegistrar.Location = new System.Drawing.Point(32, 167);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegistrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegistrar.Size = new System.Drawing.Size(99, 36);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegistrar.UseAccentColor = false;
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.AutoSize = false;
            this.btnModificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificar.Depth = 0;
            this.btnModificar.HighEmphasis = true;
            this.btnModificar.Icon = null;
            this.btnModificar.Location = new System.Drawing.Point(151, 167);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnModificar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnModificar.Size = new System.Drawing.Size(99, 36);
            this.btnModificar.TabIndex = 6;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificar.UseAccentColor = false;
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.AutoSize = false;
            this.btnCancelar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancelar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCancelar.Depth = 0;
            this.btnCancelar.HighEmphasis = true;
            this.btnCancelar.Icon = null;
            this.btnCancelar.Location = new System.Drawing.Point(269, 167);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCancelar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCancelar.Size = new System.Drawing.Size(96, 36);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCancelar.UseAccentColor = false;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.AutoSize = false;
            this.btnConfirmar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConfirmar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnConfirmar.Depth = 0;
            this.btnConfirmar.HighEmphasis = true;
            this.btnConfirmar.Icon = null;
            this.btnConfirmar.Location = new System.Drawing.Point(386, 167);
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnConfirmar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnConfirmar.Size = new System.Drawing.Size(105, 36);
            this.btnConfirmar.TabIndex = 8;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnConfirmar.UseAccentColor = false;
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.BtnConfirmar_Click);
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Depth = 0;
            this.lblCliente.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCliente.Location = new System.Drawing.Point(83, 34);
            this.lblCliente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(49, 19);
            this.lblCliente.TabIndex = 11;
            this.lblCliente.Text = "Cliente";
            // 
            // lblMesa
            // 
            this.lblMesa.AutoSize = true;
            this.lblMesa.Depth = 0;
            this.lblMesa.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMesa.Location = new System.Drawing.Point(92, 79);
            this.lblMesa.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMesa.Name = "lblMesa";
            this.lblMesa.Size = new System.Drawing.Size(40, 19);
            this.lblMesa.TabIndex = 12;
            this.lblMesa.Text = "Mesa";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Depth = 0;
            this.lblFecha.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFecha.Location = new System.Drawing.Point(484, 79);
            this.lblFecha.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(85, 19);
            this.lblFecha.TabIndex = 13;
            this.lblFecha.Text = "Fecha/Hora";
            // 
            // lblPersonas
            // 
            this.lblPersonas.AutoSize = true;
            this.lblPersonas.Depth = 0;
            this.lblPersonas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPersonas.Location = new System.Drawing.Point(484, 31);
            this.lblPersonas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPersonas.Name = "lblPersonas";
            this.lblPersonas.Size = new System.Drawing.Size(67, 19);
            this.lblPersonas.TabIndex = 14;
            this.lblPersonas.Text = "Personas";
            // 
            // lblObs
            // 
            this.lblObs.AutoSize = true;
            this.lblObs.Depth = 0;
            this.lblObs.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblObs.Location = new System.Drawing.Point(36, 129);
            this.lblObs.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(105, 19);
            this.lblObs.TabIndex = 15;
            this.lblObs.Text = "Observaciones";
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.AutoSize = true;
            this.lblDisponibilidad.Depth = 0;
            this.lblDisponibilidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDisponibilidad.Location = new System.Drawing.Point(33, 214);
            this.lblDisponibilidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(262, 19);
            this.lblDisponibilidad.TabIndex = 16;
            this.lblDisponibilidad.Text = "Disponibilidad pendiente de consulta";
            // 
            // lblReservas
            // 
            this.lblReservas.AutoSize = true;
            this.lblReservas.Depth = 0;
            this.lblReservas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReservas.Location = new System.Drawing.Point(33, 242);
            this.lblReservas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblReservas.Name = "lblReservas";
            this.lblReservas.Size = new System.Drawing.Size(135, 19);
            this.lblReservas.TabIndex = 17;
            this.lblReservas.Text = "Reservas cargadas";
            // 
            // UserControlReservas
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblReservas);
            this.Controls.Add(this.lblDisponibilidad);
            this.Controls.Add(this.lblObs);
            this.Controls.Add(this.lblPersonas);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblMesa);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.DGVReservas);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.numPersonas);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.comboMesas);
            this.Controls.Add(this.comboClientes);
            this.Name = "UserControlReservas";
            this.Size = new System.Drawing.Size(941, 802);
            ((System.ComponentModel.ISupportInitialize)(this.numPersonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVReservas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialComboBox comboClientes;
        private MaterialSkin.Controls.MaterialComboBox comboMesas;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.NumericUpDown numPersonas;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.DataGridView DGVReservas;
        private MaterialSkin.Controls.MaterialButton btnRegistrar;
        private MaterialSkin.Controls.MaterialButton btnModificar;
        private MaterialSkin.Controls.MaterialButton btnCancelar;
        private MaterialSkin.Controls.MaterialButton btnConfirmar;
        private MaterialSkin.Controls.MaterialLabel lblCliente;
        private MaterialSkin.Controls.MaterialLabel lblMesa;
        private MaterialSkin.Controls.MaterialLabel lblFecha;
        private MaterialSkin.Controls.MaterialLabel lblPersonas;
        private MaterialSkin.Controls.MaterialLabel lblObs;
        private MaterialSkin.Controls.MaterialLabel lblDisponibilidad;
        private MaterialSkin.Controls.MaterialLabel lblReservas;
    }
}
