namespace UI
{
    partial class UserControlOrdenesCompra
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
            this.comboProveedor = new MaterialSkin.Controls.MaterialComboBox();
            this.comboInsumo = new MaterialSkin.Controls.MaterialComboBox();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.txtPrecioUnitario = new System.Windows.Forms.TextBox();
            this.DGVDetalle = new System.Windows.Forms.DataGridView();
            this.DGVOrdenes = new System.Windows.Forms.DataGridView();
            this.DGVDetalleOrden = new System.Windows.Forms.DataGridView();
            this.btnAgregarDetalle = new MaterialSkin.Controls.MaterialButton();
            this.btnQuitarDetalle = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregarBajoStock = new MaterialSkin.Controls.MaterialButton();
            this.btnCrearOrden = new MaterialSkin.Controls.MaterialButton();
            this.btnEnviar = new MaterialSkin.Controls.MaterialButton();
            this.btnConfirmarRecepcion = new MaterialSkin.Controls.MaterialButton();
            this.btnGenerarPdf = new MaterialSkin.Controls.MaterialButton();
            this.btnCancelarOrden = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.lblProveedor = new MaterialSkin.Controls.MaterialLabel();
            this.lblInsumo = new MaterialSkin.Controls.MaterialLabel();
            this.lblCantidad = new MaterialSkin.Controls.MaterialLabel();
            this.lblPrecio = new MaterialSkin.Controls.MaterialLabel();
            this.lblTotal = new MaterialSkin.Controls.MaterialLabel();
            this.lblOrdenSeleccionada = new MaterialSkin.Controls.MaterialLabel();
            this.lblDetalleRecepcion = new MaterialSkin.Controls.MaterialLabel();
            this.lblCantidadRecibidaRecepcion = new MaterialSkin.Controls.MaterialLabel();
            this.txtCantidadRecibidaRecepcion = new System.Windows.Forms.TextBox();
            this.btnAplicarRecepcion = new MaterialSkin.Controls.MaterialButton();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVOrdenes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalleOrden)).BeginInit();
            this.SuspendLayout();
            // 
            // comboProveedor
            // 
            this.comboProveedor.AutoResize = false;
            this.comboProveedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboProveedor.Depth = 0;
            this.comboProveedor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboProveedor.DropDownHeight = 118;
            this.comboProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProveedor.DropDownWidth = 240;
            this.comboProveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboProveedor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboProveedor.FormattingEnabled = true;
            this.comboProveedor.IntegralHeight = false;
            this.comboProveedor.ItemHeight = 29;
            this.comboProveedor.Location = new System.Drawing.Point(103, 17);
            this.comboProveedor.MaxDropDownItems = 4;
            this.comboProveedor.MouseState = MaterialSkin.MouseState.OUT;
            this.comboProveedor.Name = "comboProveedor";
            this.comboProveedor.Size = new System.Drawing.Size(265, 35);
            this.comboProveedor.StartIndex = 0;
            this.comboProveedor.TabIndex = 0;
            this.comboProveedor.UseTallSize = false;
            // 
            // comboInsumo
            // 
            this.comboInsumo.AutoResize = false;
            this.comboInsumo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboInsumo.Depth = 0;
            this.comboInsumo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboInsumo.DropDownHeight = 118;
            this.comboInsumo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboInsumo.DropDownWidth = 220;
            this.comboInsumo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboInsumo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboInsumo.FormattingEnabled = true;
            this.comboInsumo.IntegralHeight = false;
            this.comboInsumo.ItemHeight = 29;
            this.comboInsumo.Location = new System.Drawing.Point(445, 17);
            this.comboInsumo.MaxDropDownItems = 4;
            this.comboInsumo.MouseState = MaterialSkin.MouseState.OUT;
            this.comboInsumo.Name = "comboInsumo";
            this.comboInsumo.Size = new System.Drawing.Size(220, 35);
            this.comboInsumo.StartIndex = 0;
            this.comboInsumo.TabIndex = 1;
            this.comboInsumo.UseTallSize = false;
            this.comboInsumo.SelectedIndexChanged += new System.EventHandler(this.ComboInsumo_SelectedIndexChanged);
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(752, 22);
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(80, 22);
            this.numCantidad.TabIndex = 2;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtPrecioUnitario
            // 
            this.txtPrecioUnitario.Location = new System.Drawing.Point(899, 21);
            this.txtPrecioUnitario.Name = "txtPrecioUnitario";
            this.txtPrecioUnitario.Size = new System.Drawing.Size(110, 22);
            this.txtPrecioUnitario.TabIndex = 3;
            // 
            // DGVDetalle
            // 
            this.DGVDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDetalle.Location = new System.Drawing.Point(22, 127);
            this.DGVDetalle.Name = "DGVDetalle";
            this.DGVDetalle.ReadOnly = true;
            this.DGVDetalle.RowHeadersWidth = 51;
            this.DGVDetalle.Size = new System.Drawing.Size(643, 180);
            this.DGVDetalle.TabIndex = 9;
            this.DGVDetalle.Tag = "";
            // 
            // DGVOrdenes
            // 
            this.DGVOrdenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVOrdenes.Location = new System.Drawing.Point(22, 386);
            this.DGVOrdenes.Name = "DGVOrdenes";
            this.DGVOrdenes.ReadOnly = true;
            this.DGVOrdenes.RowHeadersWidth = 51;
            this.DGVOrdenes.Size = new System.Drawing.Size(477, 300);
            this.DGVOrdenes.TabIndex = 13;
            this.DGVOrdenes.SelectionChanged += new System.EventHandler(this.DGVOrdenes_SelectionChanged);
            // 
            // DGVDetalleOrden
            // 
            this.DGVDetalleOrden.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDetalleOrden.Location = new System.Drawing.Point(516, 386);
            this.DGVDetalleOrden.Name = "DGVDetalleOrden";
            this.DGVDetalleOrden.ReadOnly = true;
            this.DGVDetalleOrden.RowHeadersWidth = 51;
            this.DGVDetalleOrden.Size = new System.Drawing.Size(554, 300);
            this.DGVDetalleOrden.TabIndex = 15;
            this.DGVDetalleOrden.SelectionChanged += new System.EventHandler(this.GridDetalleOrden_SelectionChanged);
            // 
            // btnAgregarDetalle
            // 
            this.btnAgregarDetalle.AutoSize = false;
            this.btnAgregarDetalle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarDetalle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarDetalle.Depth = 0;
            this.btnAgregarDetalle.HighEmphasis = true;
            this.btnAgregarDetalle.Icon = null;
            this.btnAgregarDetalle.Location = new System.Drawing.Point(22, 68);
            this.btnAgregarDetalle.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAgregarDetalle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarDetalle.Size = new System.Drawing.Size(125, 35);
            this.btnAgregarDetalle.TabIndex = 4;
            this.btnAgregarDetalle.Text = "Agregar item";
            this.btnAgregarDetalle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarDetalle.UseAccentColor = false;
            this.btnAgregarDetalle.UseVisualStyleBackColor = true;
            this.btnAgregarDetalle.Click += new System.EventHandler(this.BtnAgregarDetalle_Click);
            // 
            // btnQuitarDetalle
            // 
            this.btnQuitarDetalle.AutoSize = false;
            this.btnQuitarDetalle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarDetalle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarDetalle.Depth = 0;
            this.btnQuitarDetalle.HighEmphasis = true;
            this.btnQuitarDetalle.Icon = null;
            this.btnQuitarDetalle.Location = new System.Drawing.Point(164, 68);
            this.btnQuitarDetalle.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnQuitarDetalle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarDetalle.Name = "btnQuitarDetalle";
            this.btnQuitarDetalle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarDetalle.Size = new System.Drawing.Size(125, 35);
            this.btnQuitarDetalle.TabIndex = 5;
            this.btnQuitarDetalle.Text = "Quitar item";
            this.btnQuitarDetalle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarDetalle.UseAccentColor = false;
            this.btnQuitarDetalle.UseVisualStyleBackColor = true;
            this.btnQuitarDetalle.Click += new System.EventHandler(this.BtnQuitarDetalle_Click);
            // 
            // btnAgregarBajoStock
            // 
            this.btnAgregarBajoStock.AutoSize = false;
            this.btnAgregarBajoStock.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarBajoStock.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarBajoStock.Depth = 0;
            this.btnAgregarBajoStock.HighEmphasis = true;
            this.btnAgregarBajoStock.Icon = null;
            this.btnAgregarBajoStock.Location = new System.Drawing.Point(443, 68);
            this.btnAgregarBajoStock.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAgregarBajoStock.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarBajoStock.Name = "btnAgregarBajoStock";
            this.btnAgregarBajoStock.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarBajoStock.Size = new System.Drawing.Size(125, 35);
            this.btnAgregarBajoStock.TabIndex = 17;
            this.btnAgregarBajoStock.Text = "Reponer bajos";
            this.btnAgregarBajoStock.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarBajoStock.UseAccentColor = false;
            this.btnAgregarBajoStock.UseVisualStyleBackColor = true;
            this.btnAgregarBajoStock.Click += new System.EventHandler(this.BtnAgregarBajoStock_Click);
            // 
            // btnCrearOrden
            // 
            this.btnCrearOrden.AutoSize = false;
            this.btnCrearOrden.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCrearOrden.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCrearOrden.Depth = 0;
            this.btnCrearOrden.HighEmphasis = true;
            this.btnCrearOrden.Icon = null;
            this.btnCrearOrden.Location = new System.Drawing.Point(22, 322);
            this.btnCrearOrden.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearOrden.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearOrden.Name = "btnCrearOrden";
            this.btnCrearOrden.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearOrden.Size = new System.Drawing.Size(125, 35);
            this.btnCrearOrden.TabIndex = 10;
            this.btnCrearOrden.Text = "Crear orden";
            this.btnCrearOrden.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrearOrden.UseAccentColor = false;
            this.btnCrearOrden.UseVisualStyleBackColor = true;
            this.btnCrearOrden.Click += new System.EventHandler(this.BtnCrearOrden_Click);
            // 
            // btnEnviar
            // 
            this.btnEnviar.AutoSize = false;
            this.btnEnviar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEnviar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEnviar.Depth = 0;
            this.btnEnviar.HighEmphasis = true;
            this.btnEnviar.Icon = null;
            this.btnEnviar.Location = new System.Drawing.Point(164, 322);
            this.btnEnviar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEnviar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEnviar.Size = new System.Drawing.Size(125, 35);
            this.btnEnviar.TabIndex = 18;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEnviar.UseAccentColor = false;
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.BtnEnviar_Click);
            // 
            // btnConfirmarRecepcion
            // 
            this.btnConfirmarRecepcion.AutoSize = false;
            this.btnConfirmarRecepcion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConfirmarRecepcion.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnConfirmarRecepcion.Depth = 0;
            this.btnConfirmarRecepcion.HighEmphasis = true;
            this.btnConfirmarRecepcion.Icon = null;
            this.btnConfirmarRecepcion.Location = new System.Drawing.Point(810, 320);
            this.btnConfirmarRecepcion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnConfirmarRecepcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnConfirmarRecepcion.Name = "btnConfirmarRecepcion";
            this.btnConfirmarRecepcion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnConfirmarRecepcion.Size = new System.Drawing.Size(125, 35);
            this.btnConfirmarRecepcion.TabIndex = 11;
            this.btnConfirmarRecepcion.Text = "Confirmar";
            this.btnConfirmarRecepcion.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnConfirmarRecepcion.UseAccentColor = false;
            this.btnConfirmarRecepcion.UseVisualStyleBackColor = true;
            this.btnConfirmarRecepcion.Click += new System.EventHandler(this.BtnConfirmarRecepcion_Click);
            // 
            // btnGenerarPdf
            // 
            this.btnGenerarPdf.AutoSize = false;
            this.btnGenerarPdf.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGenerarPdf.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnGenerarPdf.Depth = 0;
            this.btnGenerarPdf.HighEmphasis = true;
            this.btnGenerarPdf.Icon = null;
            this.btnGenerarPdf.Location = new System.Drawing.Point(304, 322);
            this.btnGenerarPdf.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnGenerarPdf.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGenerarPdf.Name = "btnGenerarPdf";
            this.btnGenerarPdf.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnGenerarPdf.Size = new System.Drawing.Size(125, 35);
            this.btnGenerarPdf.TabIndex = 19;
            this.btnGenerarPdf.Text = "Generar PDF";
            this.btnGenerarPdf.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGenerarPdf.UseAccentColor = false;
            this.btnGenerarPdf.UseVisualStyleBackColor = true;
            this.btnGenerarPdf.Click += new System.EventHandler(this.BtnGenerarPdf_Click);
            // 
            // btnCancelarOrden
            // 
            this.btnCancelarOrden.AutoSize = false;
            this.btnCancelarOrden.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancelarOrden.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCancelarOrden.Depth = 0;
            this.btnCancelarOrden.HighEmphasis = true;
            this.btnCancelarOrden.Icon = null;
            this.btnCancelarOrden.Location = new System.Drawing.Point(443, 322);
            this.btnCancelarOrden.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCancelarOrden.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCancelarOrden.Name = "btnCancelarOrden";
            this.btnCancelarOrden.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCancelarOrden.Size = new System.Drawing.Size(125, 35);
            this.btnCancelarOrden.TabIndex = 12;
            this.btnCancelarOrden.Text = "Cancelar";
            this.btnCancelarOrden.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCancelarOrden.UseAccentColor = false;
            this.btnCancelarOrden.UseVisualStyleBackColor = true;
            this.btnCancelarOrden.Click += new System.EventHandler(this.BtnCancelarOrden_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(304, 68);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(125, 35);
            this.btnLimpiar.TabIndex = 16;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Depth = 0;
            this.lblProveedor.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProveedor.Location = new System.Drawing.Point(25, 25);
            this.lblProveedor.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(72, 19);
            this.lblProveedor.TabIndex = 17;
            this.lblProveedor.Text = "Proveedor";
            // 
            // lblInsumo
            // 
            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Depth = 0;
            this.lblInsumo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInsumo.Location = new System.Drawing.Point(385, 25);
            this.lblInsumo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInsumo.Name = "lblInsumo";
            this.lblInsumo.Size = new System.Drawing.Size(54, 19);
            this.lblInsumo.TabIndex = 18;
            this.lblInsumo.Text = "Insumo";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Depth = 0;
            this.lblCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCantidad.Location = new System.Drawing.Point(681, 23);
            this.lblCantidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(65, 19);
            this.lblCantidad.TabIndex = 19;
            this.lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Depth = 0;
            this.lblPrecio.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPrecio.Location = new System.Drawing.Point(848, 24);
            this.lblPrecio.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(45, 19);
            this.lblPrecio.TabIndex = 20;
            this.lblPrecio.Text = "Precio";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Depth = 0;
            this.lblTotal.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTotal.Location = new System.Drawing.Point(676, 290);
            this.lblTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(86, 19);
            this.lblTotal.TabIndex = 21;
            this.lblTotal.Text = "Total: $0.00";
            // 
            // lblOrdenSeleccionada
            // 
            this.lblOrdenSeleccionada.AutoSize = true;
            this.lblOrdenSeleccionada.Depth = 0;
            this.lblOrdenSeleccionada.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOrdenSeleccionada.Location = new System.Drawing.Point(676, 210);
            this.lblOrdenSeleccionada.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOrdenSeleccionada.Name = "lblOrdenSeleccionada";
            this.lblOrdenSeleccionada.Size = new System.Drawing.Size(285, 19);
            this.lblOrdenSeleccionada.TabIndex = 22;
            this.lblOrdenSeleccionada.Text = "Órden de compra seleccionada: ninguna";
            // 
            // lblDetalleRecepcion
            // 
            this.lblDetalleRecepcion.AutoSize = true;
            this.lblDetalleRecepcion.Depth = 0;
            this.lblDetalleRecepcion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetalleRecepcion.Location = new System.Drawing.Point(676, 234);
            this.lblDetalleRecepcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblDetalleRecepcion.Name = "lblDetalleRecepcion";
            this.lblDetalleRecepcion.Size = new System.Drawing.Size(213, 19);
            this.lblDetalleRecepcion.TabIndex = 23;
            this.lblDetalleRecepcion.Text = "Detalle seleccionado: ninguno";
            // 
            // lblCantidadRecibidaRecepcion
            // 
            this.lblCantidadRecibidaRecepcion.AutoSize = true;
            this.lblCantidadRecibidaRecepcion.Depth = 0;
            this.lblCantidadRecibidaRecepcion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCantidadRecibidaRecepcion.Location = new System.Drawing.Point(676, 260);
            this.lblCantidadRecibidaRecepcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCantidadRecibidaRecepcion.Name = "lblCantidadRecibidaRecepcion";
            this.lblCantidadRecibidaRecepcion.Size = new System.Drawing.Size(125, 19);
            this.lblCantidadRecibidaRecepcion.TabIndex = 24;
            this.lblCantidadRecibidaRecepcion.Text = "Cantidad recibida";
            // 
            // txtCantidadRecibidaRecepcion
            // 
            this.txtCantidadRecibidaRecepcion.Enabled = false;
            this.txtCantidadRecibidaRecepcion.Location = new System.Drawing.Point(807, 258);
            this.txtCantidadRecibidaRecepcion.Name = "txtCantidadRecibidaRecepcion";
            this.txtCantidadRecibidaRecepcion.Size = new System.Drawing.Size(90, 22);
            this.txtCantidadRecibidaRecepcion.TabIndex = 25;
            // 
            // btnAplicarRecepcion
            // 
            this.btnAplicarRecepcion.AutoSize = false;
            this.btnAplicarRecepcion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAplicarRecepcion.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAplicarRecepcion.Depth = 0;
            this.btnAplicarRecepcion.Enabled = false;
            this.btnAplicarRecepcion.HighEmphasis = true;
            this.btnAplicarRecepcion.Icon = null;
            this.btnAplicarRecepcion.Location = new System.Drawing.Point(674, 320);
            this.btnAplicarRecepcion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAplicarRecepcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAplicarRecepcion.Name = "btnAplicarRecepcion";
            this.btnAplicarRecepcion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAplicarRecepcion.Size = new System.Drawing.Size(125, 35);
            this.btnAplicarRecepcion.TabIndex = 26;
            this.btnAplicarRecepcion.Text = "Recibir";
            this.btnAplicarRecepcion.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAplicarRecepcion.UseAccentColor = false;
            this.btnAplicarRecepcion.UseVisualStyleBackColor = true;
            this.btnAplicarRecepcion.Click += new System.EventHandler(this.BtnAplicarRecepcion_Click);
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.Location = new System.Drawing.Point(564, 366);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(125, 19);
            this.materialLabel1.TabIndex = 27;
            this.materialLabel1.Text = "Cantidad recibida";
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(22, 108);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(62, 19);
            this.materialLabel2.TabIndex = 27;
            this.materialLabel2.Text = "Insumos";
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel3.Location = new System.Drawing.Point(26, 366);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(138, 19);
            this.materialLabel3.TabIndex = 28;
            this.materialLabel3.Text = "Órdenes de compra";
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel4.Location = new System.Drawing.Point(517, 367);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(50, 19);
            this.materialLabel4.TabIndex = 29;
            this.materialLabel4.Text = "Detalle";
            // 
            // UserControlOrdenesCompra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.materialLabel4);
            this.Controls.Add(this.materialLabel3);
            this.Controls.Add(this.materialLabel2);
            this.Controls.Add(this.btnAplicarRecepcion);
            this.Controls.Add(this.txtCantidadRecibidaRecepcion);
            this.Controls.Add(this.lblCantidadRecibidaRecepcion);
            this.Controls.Add(this.lblDetalleRecepcion);
            this.Controls.Add(this.lblOrdenSeleccionada);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.lblInsumo);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCancelarOrden);
            this.Controls.Add(this.btnGenerarPdf);
            this.Controls.Add(this.btnConfirmarRecepcion);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.btnCrearOrden);
            this.Controls.Add(this.btnAgregarBajoStock);
            this.Controls.Add(this.btnQuitarDetalle);
            this.Controls.Add(this.btnAgregarDetalle);
            this.Controls.Add(this.DGVDetalleOrden);
            this.Controls.Add(this.DGVOrdenes);
            this.Controls.Add(this.DGVDetalle);
            this.Controls.Add(this.txtPrecioUnitario);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.comboInsumo);
            this.Controls.Add(this.comboProveedor);
            this.Name = "UserControlOrdenesCompra";
            this.Size = new System.Drawing.Size(1100, 751);
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVOrdenes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDetalleOrden)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialComboBox comboProveedor;
        private MaterialSkin.Controls.MaterialComboBox comboInsumo;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.DataGridView DGVDetalle;
        private System.Windows.Forms.DataGridView DGVOrdenes;
        private System.Windows.Forms.DataGridView DGVDetalleOrden;
        private MaterialSkin.Controls.MaterialButton btnAgregarDetalle;
        private MaterialSkin.Controls.MaterialButton btnQuitarDetalle;
        private MaterialSkin.Controls.MaterialButton btnAgregarBajoStock;
        private MaterialSkin.Controls.MaterialButton btnCrearOrden;
        private MaterialSkin.Controls.MaterialButton btnEnviar;
        private MaterialSkin.Controls.MaterialButton btnConfirmarRecepcion;
        private MaterialSkin.Controls.MaterialButton btnGenerarPdf;
        private MaterialSkin.Controls.MaterialButton btnCancelarOrden;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialLabel lblProveedor;
        private MaterialSkin.Controls.MaterialLabel lblInsumo;
        private MaterialSkin.Controls.MaterialLabel lblCantidad;
        private MaterialSkin.Controls.MaterialLabel lblPrecio;
        private MaterialSkin.Controls.MaterialLabel lblTotal;
        private MaterialSkin.Controls.MaterialLabel lblOrdenSeleccionada;
        private MaterialSkin.Controls.MaterialLabel lblDetalleRecepcion;
        private MaterialSkin.Controls.MaterialLabel lblCantidadRecibidaRecepcion;
        private System.Windows.Forms.TextBox txtCantidadRecibidaRecepcion;
        private MaterialSkin.Controls.MaterialButton btnAplicarRecepcion;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
    }
}
