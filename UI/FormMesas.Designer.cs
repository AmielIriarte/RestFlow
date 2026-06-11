namespace UI
{
    partial class FormMesas
    {
        private System.ComponentModel.IContainer components;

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
            this.comboEstado = new System.Windows.Forms.ComboBox();
            this.gridMesas = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnOcupar = new System.Windows.Forms.Button();
            this.btnLiberar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblNroMesa = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numNroMesa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMesas)).BeginInit();
            this.SuspendLayout();
            // 
            // numNroMesa
            // 
            this.numNroMesa.Location = new System.Drawing.Point(110, 18);
            this.numNroMesa.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNroMesa.Name = "numNroMesa";
            this.numNroMesa.Size = new System.Drawing.Size(100, 22);
            this.numNroMesa.TabIndex = 0;
            this.numNroMesa.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numCapacidad
            // 
            this.numCapacidad.Location = new System.Drawing.Point(110, 52);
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
            this.numCapacidad.Size = new System.Drawing.Size(100, 22);
            this.numCapacidad.TabIndex = 1;
            this.numCapacidad.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // comboEstado
            // 
            this.comboEstado.FormattingEnabled = true;
            this.comboEstado.Items.AddRange(new object[] {
            "Libre",
            "Ocupada",
            "Reservada"});
            this.comboEstado.Location = new System.Drawing.Point(380, 18);
            this.comboEstado.Name = "comboEstado";
            this.comboEstado.Size = new System.Drawing.Size(120, 24);
            this.comboEstado.TabIndex = 2;
            // 
            // gridMesas
            // 
            this.gridMesas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMesas.Location = new System.Drawing.Point(20, 138);
            this.gridMesas.Name = "gridMesas";
            this.gridMesas.ReadOnly = true;
            this.gridMesas.RowHeadersWidth = 51;
            this.gridMesas.Size = new System.Drawing.Size(840, 400);
            this.gridMesas.TabIndex = 8;
            this.gridMesas.SelectionChanged += new System.EventHandler(this.GridMesas_SelectionChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(20, 90);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(90, 33);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(120, 90);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(90, 33);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnOcupar
            // 
            this.btnOcupar.Location = new System.Drawing.Point(220, 90);
            this.btnOcupar.Name = "btnOcupar";
            this.btnOcupar.Size = new System.Drawing.Size(90, 33);
            this.btnOcupar.TabIndex = 5;
            this.btnOcupar.Text = "Ocupar";
            this.btnOcupar.UseVisualStyleBackColor = true;
            this.btnOcupar.Click += new System.EventHandler(this.BtnOcupar_Click);
            // 
            // btnLiberar
            // 
            this.btnLiberar.Location = new System.Drawing.Point(320, 90);
            this.btnLiberar.Name = "btnLiberar";
            this.btnLiberar.Size = new System.Drawing.Size(90, 33);
            this.btnLiberar.TabIndex = 6;
            this.btnLiberar.Text = "Liberar";
            this.btnLiberar.UseVisualStyleBackColor = true;
            this.btnLiberar.Click += new System.EventHandler(this.BtnLiberar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(420, 90);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(90, 33);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // lblNroMesa
            // 
            this.lblNroMesa.AutoSize = true;
            this.lblNroMesa.Location = new System.Drawing.Point(20, 20);
            this.lblNroMesa.Name = "lblNroMesa";
            this.lblNroMesa.Size = new System.Drawing.Size(66, 16);
            this.lblNroMesa.TabIndex = 9;
            this.lblNroMesa.Text = "Nro Mesa";
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.Location = new System.Drawing.Point(20, 55);
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(74, 16);
            this.lblCapacidad.TabIndex = 10;
            this.lblCapacidad.Text = "Capacidad";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(330, 20);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(50, 16);
            this.lblEstado.TabIndex = 11;
            this.lblEstado.Text = "Estado";
            // 
            // FormMesas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 563);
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
            this.Name = "FormMesas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestión de Mesas";
            ((System.ComponentModel.ISupportInitialize)(this.numNroMesa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMesas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.NumericUpDown numNroMesa;
        private System.Windows.Forms.NumericUpDown numCapacidad;
        private System.Windows.Forms.ComboBox comboEstado;
        private System.Windows.Forms.DataGridView gridMesas;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnOcupar;
        private System.Windows.Forms.Button btnLiberar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblNroMesa;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblEstado;
    }
}

