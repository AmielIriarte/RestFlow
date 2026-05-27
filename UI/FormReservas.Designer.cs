namespace UI
{
    partial class FormReservas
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
            this.comboClientes = new System.Windows.Forms.ComboBox();
            this.comboMesas = new System.Windows.Forms.ComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.numPersonas = new System.Windows.Forms.NumericUpDown();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.gridReservas = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnRefrescarMesas = new System.Windows.Forms.Button();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblMesa = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblPersonas = new System.Windows.Forms.Label();
            this.lblObs = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numPersonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).BeginInit();
            this.SuspendLayout();

            // comboClientes
            this.comboClientes.FormattingEnabled = true;
            this.comboClientes.Location = new System.Drawing.Point(110, 18);
            this.comboClientes.Name = "comboClientes";
            this.comboClientes.Size = new System.Drawing.Size(200, 24);
            this.comboClientes.TabIndex = 0;

            // comboMesas
            this.comboMesas.FormattingEnabled = true;
            this.comboMesas.Location = new System.Drawing.Point(380, 18);
            this.comboMesas.Name = "comboMesas";
            this.comboMesas.Size = new System.Drawing.Size(120, 24);
            this.comboMesas.TabIndex = 1;

            // dtpFecha
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFecha.Location = new System.Drawing.Point(610, 18);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 22);
            this.dtpFecha.TabIndex = 2;

            // numPersonas
            this.numPersonas.Location = new System.Drawing.Point(110, 52);
            this.numPersonas.Minimum = 1;
            this.numPersonas.Maximum = 20;
            this.numPersonas.Name = "numPersonas";
            this.numPersonas.Size = new System.Drawing.Size(80, 22);
            this.numPersonas.TabIndex = 3;

            // txtObservaciones
            this.txtObservaciones.Location = new System.Drawing.Point(310, 52);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(500, 22);
            this.txtObservaciones.TabIndex = 4;

            // btnRegistrar
            this.btnRegistrar.Location = new System.Drawing.Point(20, 90);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(100, 33);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);

            // btnModificar
            this.btnModificar.Location = new System.Drawing.Point(130, 90);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(100, 33);
            this.btnModificar.TabIndex = 6;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);

            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(240, 90);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 33);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            // btnConfirmar
            this.btnConfirmar.Location = new System.Drawing.Point(350, 90);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(100, 33);
            this.btnConfirmar.TabIndex = 8;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.BtnConfirmar_Click);

            // btnRefrescarMesas
            this.btnRefrescarMesas.Location = new System.Drawing.Point(460, 90);
            this.btnRefrescarMesas.Name = "btnRefrescarMesas";
            this.btnRefrescarMesas.Size = new System.Drawing.Size(100, 33);
            this.btnRefrescarMesas.TabIndex = 9;
            this.btnRefrescarMesas.Text = "Mesas";
            this.btnRefrescarMesas.UseVisualStyleBackColor = true;
            this.btnRefrescarMesas.Click += new System.EventHandler(this.BtnRefrescarMesas_Click);

            // gridReservas
            this.gridReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReservas.Location = new System.Drawing.Point(20, 130);
            this.gridReservas.Name = "gridReservas";
            this.gridReservas.ReadOnly = true;
            this.gridReservas.Size = new System.Drawing.Size(840, 400);
            this.gridReservas.TabIndex = 10;
            this.gridReservas.SelectionChanged += new System.EventHandler(this.GridReservas_SelectionChanged);

            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(20, 20);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(54, 16);
            this.lblCliente.TabIndex = 11;
            this.lblCliente.Text = "Cliente";

            // lblMesa
            this.lblMesa.AutoSize = true;
            this.lblMesa.Location = new System.Drawing.Point(330, 20);
            this.lblMesa.Name = "lblMesa";
            this.lblMesa.Size = new System.Drawing.Size(42, 16);
            this.lblMesa.TabIndex = 12;
            this.lblMesa.Text = "Mesa";

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(520, 20);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(83, 16);
            this.lblFecha.TabIndex = 13;
            this.lblFecha.Text = "Fecha/Hora";

            // lblPersonas
            this.lblPersonas.AutoSize = true;
            this.lblPersonas.Location = new System.Drawing.Point(20, 55);
            this.lblPersonas.Name = "lblPersonas";
            this.lblPersonas.Size = new System.Drawing.Size(70, 16);
            this.lblPersonas.TabIndex = 14;
            this.lblPersonas.Text = "Personas";

            // lblObs
            this.lblObs.AutoSize = true;
            this.lblObs.Location = new System.Drawing.Point(210, 55);
            this.lblObs.Name = "lblObs";
            this.lblObs.Size = new System.Drawing.Size(95, 16);
            this.lblObs.TabIndex = 15;
            this.lblObs.Text = "Observaciones";

            // FormReservas
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblObs);
            this.Controls.Add(this.lblPersonas);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblMesa);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.gridReservas);
            this.Controls.Add(this.btnRefrescarMesas);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.numPersonas);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.comboMesas);
            this.Controls.Add(this.comboClientes);
            this.Name = "FormReservas";
            this.Text = "Gestión de Reservas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.numPersonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox comboClientes;
        private System.Windows.Forms.ComboBox comboMesas;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.NumericUpDown numPersonas;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.DataGridView gridReservas;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Button btnRefrescarMesas;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblMesa;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.Label lblObs;
    }
}
