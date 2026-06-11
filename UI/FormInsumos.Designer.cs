namespace UI
{
    partial class FormInsumos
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
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtUnidadMedida = new System.Windows.Forms.TextBox();
            this.numPrecio = new System.Windows.Forms.NumericUpDown();
            this.numStockActual = new System.Windows.Forms.NumericUpDown();
            this.numStockMinimo = new System.Windows.Forms.NumericUpDown();
            this.gridInsumos = new System.Windows.Forms.DataGridView();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblUnidadMedida = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStockActual = new System.Windows.Forms.Label();
            this.lblStockMinimo = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockActual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridInsumos)).BeginInit();
            this.SuspendLayout();

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(110, 18);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 22);
            this.txtNombre.TabIndex = 0;

            // txtUnidadMedida
            this.txtUnidadMedida.Location = new System.Drawing.Point(380, 18);
            this.txtUnidadMedida.Name = "txtUnidadMedida";
            this.txtUnidadMedida.Size = new System.Drawing.Size(100, 22);
            this.txtUnidadMedida.TabIndex = 1;

            // numPrecio
            this.numPrecio.Location = new System.Drawing.Point(110, 52);
            this.numPrecio.Maximum = 999999;
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new System.Drawing.Size(100, 22);
            this.numPrecio.TabIndex = 2;

            // numStockActual
            this.numStockActual.Location = new System.Drawing.Point(310, 52);
            this.numStockActual.Maximum = 999999;
            this.numStockActual.Name = "numStockActual";
            this.numStockActual.Size = new System.Drawing.Size(100, 22);
            this.numStockActual.TabIndex = 3;

            // numStockMinimo
            this.numStockMinimo.Location = new System.Drawing.Point(510, 52);
            this.numStockMinimo.Maximum = 999999;
            this.numStockMinimo.Name = "numStockMinimo";
            this.numStockMinimo.Size = new System.Drawing.Size(100, 22);
            this.numStockMinimo.TabIndex = 4;

            // gridInsumos
            this.gridInsumos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridInsumos.Location = new System.Drawing.Point(20, 130);
            this.gridInsumos.Name = "gridInsumos";
            this.gridInsumos.ReadOnly = true;
            this.gridInsumos.Size = new System.Drawing.Size(840, 400);
            this.gridInsumos.TabIndex = 10;
            this.gridInsumos.SelectionChanged += new System.EventHandler(this.GridInsumos_SelectionChanged);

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

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(240, 90);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 33);
            this.btnEliminar.TabIndex = 7;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);

            // btnLimpiar
            this.btnLimpiar.Location = new System.Drawing.Point(350, 90);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 33);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 16);
            this.lblNombre.TabIndex = 11;
            this.lblNombre.Text = "Nombre";

            // lblUnidadMedida
            this.lblUnidadMedida.AutoSize = true;
            this.lblUnidadMedida.Location = new System.Drawing.Point(270, 20);
            this.lblUnidadMedida.Name = "lblUnidadMedida";
            this.lblUnidadMedida.Size = new System.Drawing.Size(108, 16);
            this.lblUnidadMedida.TabIndex = 12;
            this.lblUnidadMedida.Text = "Unidad de Medida";

            // lblPrecio
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(20, 55);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(87, 16);
            this.lblPrecio.TabIndex = 13;
            this.lblPrecio.Text = "Precio Unitario";

            // lblStockActual
            this.lblStockActual.AutoSize = true;
            this.lblStockActual.Location = new System.Drawing.Point(220, 55);
            this.lblStockActual.Name = "lblStockActual";
            this.lblStockActual.Size = new System.Drawing.Size(87, 16);
            this.lblStockActual.TabIndex = 14;
            this.lblStockActual.Text = "Stock Actual";

            // lblStockMinimo
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.Location = new System.Drawing.Point(420, 55);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Size = new System.Drawing.Size(87, 16);
            this.lblStockMinimo.TabIndex = 15;
            this.lblStockMinimo.Text = "Stock Mínimo";

            // FormInsumos
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblStockMinimo);
            this.Controls.Add(this.lblStockActual);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblUnidadMedida);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.gridInsumos);
            this.Controls.Add(this.numStockMinimo);
            this.Controls.Add(this.numStockActual);
            this.Controls.Add(this.numPrecio);
            this.Controls.Add(this.txtUnidadMedida);
            this.Controls.Add(this.txtNombre);
            this.Name = "FormInsumos";
            this.Text = "Gestión de Insumos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockActual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridInsumos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtUnidadMedida;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private System.Windows.Forms.NumericUpDown numStockActual;
        private System.Windows.Forms.NumericUpDown numStockMinimo;
        private System.Windows.Forms.DataGridView gridInsumos;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblUnidadMedida;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblStockActual;
        private System.Windows.Forms.Label lblStockMinimo;
    }
}
