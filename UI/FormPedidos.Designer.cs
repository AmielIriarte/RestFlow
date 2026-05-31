namespace UI
{
    partial class FormPedidos
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.lblPedidoSeleccionado = new System.Windows.Forms.Label();
            this.btnEnPreparacion = new System.Windows.Forms.Button();
            this.btnListo = new System.Windows.Forms.Button();
            this.btnCompletar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.grpNuevoPedido = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCrearPedido = new System.Windows.Forms.Button();
            this.btnQuitarItem = new System.Windows.Forms.Button();
            this.gridDetalle = new System.Windows.Forms.DataGridView();
            this.btnAgregarItem = new System.Windows.Forms.Button();
            this.numTiempo = new System.Windows.Forms.NumericUpDown();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtItem = new System.Windows.Forms.TextBox();
            this.lblItem = new System.Windows.Forms.Label();
            this.comboCliente = new System.Windows.Forms.ComboBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.comboMesa = new System.Windows.Forms.ComboBox();
            this.lblMesa = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            this.grpNuevoPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTiempo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(238, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestion de Pedidos";

            this.gridPedidos.AllowUserToAddRows = false;
            this.gridPedidos.AllowUserToDeleteRows = false;
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Location = new System.Drawing.Point(20, 55);
            this.gridPedidos.MultiSelect = false;
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersWidth = 51;
            this.gridPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPedidos.Size = new System.Drawing.Size(940, 220);
            this.gridPedidos.TabIndex = 1;
            this.gridPedidos.SelectionChanged += new System.EventHandler(this.GridPedidos_SelectionChanged);

            this.lblPedidoSeleccionado.AutoSize = true;
            this.lblPedidoSeleccionado.Location = new System.Drawing.Point(20, 290);
            this.lblPedidoSeleccionado.Name = "lblPedidoSeleccionado";
            this.lblPedidoSeleccionado.Size = new System.Drawing.Size(185, 16);
            this.lblPedidoSeleccionado.TabIndex = 2;
            this.lblPedidoSeleccionado.Text = "Pedido seleccionado: ninguno";

            this.btnEnPreparacion.Location = new System.Drawing.Point(350, 282);
            this.btnEnPreparacion.Name = "btnEnPreparacion";
            this.btnEnPreparacion.Size = new System.Drawing.Size(130, 32);
            this.btnEnPreparacion.TabIndex = 3;
            this.btnEnPreparacion.Text = "En preparacion";
            this.btnEnPreparacion.UseVisualStyleBackColor = true;
            this.btnEnPreparacion.Click += new System.EventHandler(this.BtnEnPreparacion_Click);

            this.btnListo.Location = new System.Drawing.Point(490, 282);
            this.btnListo.Name = "btnListo";
            this.btnListo.Size = new System.Drawing.Size(95, 32);
            this.btnListo.TabIndex = 4;
            this.btnListo.Text = "Listo";
            this.btnListo.UseVisualStyleBackColor = true;
            this.btnListo.Click += new System.EventHandler(this.BtnListo_Click);

            this.btnCompletar.Location = new System.Drawing.Point(595, 282);
            this.btnCompletar.Name = "btnCompletar";
            this.btnCompletar.Size = new System.Drawing.Size(110, 32);
            this.btnCompletar.TabIndex = 5;
            this.btnCompletar.Text = "Completar";
            this.btnCompletar.UseVisualStyleBackColor = true;
            this.btnCompletar.Click += new System.EventHandler(this.BtnCompletar_Click);

            this.btnCancelar.Location = new System.Drawing.Point(715, 282);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 32);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.grpNuevoPedido.Controls.Add(this.btnLimpiar);
            this.grpNuevoPedido.Controls.Add(this.lblTotal);
            this.grpNuevoPedido.Controls.Add(this.btnCrearPedido);
            this.grpNuevoPedido.Controls.Add(this.btnQuitarItem);
            this.grpNuevoPedido.Controls.Add(this.gridDetalle);
            this.grpNuevoPedido.Controls.Add(this.btnAgregarItem);
            this.grpNuevoPedido.Controls.Add(this.numTiempo);
            this.grpNuevoPedido.Controls.Add(this.lblTiempo);
            this.grpNuevoPedido.Controls.Add(this.numCantidad);
            this.grpNuevoPedido.Controls.Add(this.lblCantidad);
            this.grpNuevoPedido.Controls.Add(this.txtPrecio);
            this.grpNuevoPedido.Controls.Add(this.lblPrecio);
            this.grpNuevoPedido.Controls.Add(this.txtItem);
            this.grpNuevoPedido.Controls.Add(this.lblItem);
            this.grpNuevoPedido.Controls.Add(this.comboCliente);
            this.grpNuevoPedido.Controls.Add(this.lblCliente);
            this.grpNuevoPedido.Controls.Add(this.comboMesa);
            this.grpNuevoPedido.Controls.Add(this.lblMesa);
            this.grpNuevoPedido.Location = new System.Drawing.Point(20, 330);
            this.grpNuevoPedido.Name = "grpNuevoPedido";
            this.grpNuevoPedido.Size = new System.Drawing.Size(940, 330);
            this.grpNuevoPedido.TabIndex = 7;
            this.grpNuevoPedido.TabStop = false;
            this.grpNuevoPedido.Text = "Nuevo pedido";

            this.btnLimpiar.Location = new System.Drawing.Point(800, 280);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 32);
            this.btnLimpiar.TabIndex = 17;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(620, 285);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(118, 24);
            this.lblTotal.TabIndex = 16;
            this.lblTotal.Text = "Total: $0.00";

            this.btnCrearPedido.Location = new System.Drawing.Point(470, 280);
            this.btnCrearPedido.Name = "btnCrearPedido";
            this.btnCrearPedido.Size = new System.Drawing.Size(130, 32);
            this.btnCrearPedido.TabIndex = 15;
            this.btnCrearPedido.Text = "Crear pedido";
            this.btnCrearPedido.UseVisualStyleBackColor = true;
            this.btnCrearPedido.Click += new System.EventHandler(this.BtnCrearPedido_Click);

            this.btnQuitarItem.Location = new System.Drawing.Point(335, 280);
            this.btnQuitarItem.Name = "btnQuitarItem";
            this.btnQuitarItem.Size = new System.Drawing.Size(115, 32);
            this.btnQuitarItem.TabIndex = 14;
            this.btnQuitarItem.Text = "Quitar item";
            this.btnQuitarItem.UseVisualStyleBackColor = true;
            this.btnQuitarItem.Click += new System.EventHandler(this.BtnQuitarItem_Click);

            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Location = new System.Drawing.Point(15, 125);
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersWidth = 51;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(895, 145);
            this.gridDetalle.TabIndex = 13;

            this.btnAgregarItem.Location = new System.Drawing.Point(765, 74);
            this.btnAgregarItem.Name = "btnAgregarItem";
            this.btnAgregarItem.Size = new System.Drawing.Size(145, 30);
            this.btnAgregarItem.TabIndex = 12;
            this.btnAgregarItem.Text = "Agregar item";
            this.btnAgregarItem.UseVisualStyleBackColor = true;
            this.btnAgregarItem.Click += new System.EventHandler(this.BtnAgregarItem_Click);

            this.numTiempo.Location = new System.Drawing.Point(675, 78);
            this.numTiempo.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            this.numTiempo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTiempo.Name = "numTiempo";
            this.numTiempo.Size = new System.Drawing.Size(70, 22);
            this.numTiempo.TabIndex = 11;
            this.numTiempo.Value = new decimal(new int[] { 10, 0, 0, 0 });

            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(672, 55);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(70, 16);
            this.lblTiempo.TabIndex = 10;
            this.lblTiempo.Text = "Min. prep.";

            this.numCantidad.Location = new System.Drawing.Point(585, 78);
            this.numCantidad.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(65, 22);
            this.numCantidad.TabIndex = 9;
            this.numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(582, 55);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(61, 16);
            this.lblCantidad.TabIndex = 8;
            this.lblCantidad.Text = "Cantidad";

            this.txtPrecio.Location = new System.Drawing.Point(465, 78);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 22);
            this.txtPrecio.TabIndex = 7;

            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(462, 55);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(46, 16);
            this.lblPrecio.TabIndex = 6;
            this.lblPrecio.Text = "Precio";

            this.txtItem.Location = new System.Drawing.Point(15, 78);
            this.txtItem.Name = "txtItem";
            this.txtItem.Size = new System.Drawing.Size(430, 22);
            this.txtItem.TabIndex = 5;

            this.lblItem.AutoSize = true;
            this.lblItem.Location = new System.Drawing.Point(12, 55);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(33, 16);
            this.lblItem.TabIndex = 4;
            this.lblItem.Text = "Item";

            this.comboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCliente.FormattingEnabled = true;
            this.comboCliente.Location = new System.Drawing.Point(235, 25);
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(230, 24);
            this.comboCliente.TabIndex = 3;

            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(180, 28);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(49, 16);
            this.lblCliente.TabIndex = 2;
            this.lblCliente.Text = "Cliente";

            this.comboMesa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMesa.FormattingEnabled = true;
            this.comboMesa.Location = new System.Drawing.Point(65, 25);
            this.comboMesa.Name = "comboMesa";
            this.comboMesa.Size = new System.Drawing.Size(100, 24);
            this.comboMesa.TabIndex = 1;

            this.lblMesa.AutoSize = true;
            this.lblMesa.Location = new System.Drawing.Point(12, 28);
            this.lblMesa.Name = "lblMesa";
            this.lblMesa.Size = new System.Drawing.Size(40, 16);
            this.lblMesa.TabIndex = 0;
            this.lblMesa.Text = "Mesa";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 685);
            this.Controls.Add(this.grpNuevoPedido);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnCompletar);
            this.Controls.Add(this.btnListo);
            this.Controls.Add(this.btnEnPreparacion);
            this.Controls.Add(this.lblPedidoSeleccionado);
            this.Controls.Add(this.gridPedidos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormPedidos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestion de Pedidos";
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            this.grpNuevoPedido.ResumeLayout(false);
            this.grpNuevoPedido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTiempo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView gridPedidos;
        private System.Windows.Forms.Label lblPedidoSeleccionado;
        private System.Windows.Forms.Button btnEnPreparacion;
        private System.Windows.Forms.Button btnListo;
        private System.Windows.Forms.Button btnCompletar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.GroupBox grpNuevoPedido;
        private System.Windows.Forms.ComboBox comboMesa;
        private System.Windows.Forms.Label lblMesa;
        private System.Windows.Forms.ComboBox comboCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtItem;
        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numTiempo;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Button btnAgregarItem;
        private System.Windows.Forms.DataGridView gridDetalle;
        private System.Windows.Forms.Button btnQuitarItem;
        private System.Windows.Forms.Button btnCrearPedido;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnLimpiar;
    }
}
