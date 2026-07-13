namespace UI
{
    partial class UserControlReportes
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
            this.lblFacturado = new MaterialSkin.Controls.MaterialLabel();
            this.lblCobrado = new MaterialSkin.Controls.MaterialLabel();
            this.lblPendiente = new MaterialSkin.Controls.MaterialLabel();
            this.lblFacturas = new MaterialSkin.Controls.MaterialLabel();
            this.lblPedidos = new MaterialSkin.Controls.MaterialLabel();
            this.lblStock = new MaterialSkin.Controls.MaterialLabel();
            this.lblCompras = new MaterialSkin.Controls.MaterialLabel();
            this.btnExportar = new MaterialSkin.Controls.MaterialButton();
            this.gridFacturacion = new System.Windows.Forms.DataGridView();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.gridStock = new System.Windows.Forms.DataGridView();
            this.gridCompras = new System.Windows.Forms.DataGridView();
            this.lblFacturacionTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblPedidosTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblStockTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblComprasTitulo = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacturacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCompras)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitulo.Location = new System.Drawing.Point(20, 22);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(186, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Dashboard de indicadores";
            // 
            // lblFacturado
            // 
            this.lblFacturado.AutoSize = true;
            this.lblFacturado.Depth = 0;
            this.lblFacturado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFacturado.Location = new System.Drawing.Point(20, 64);
            this.lblFacturado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFacturado.Name = "lblFacturado";
            this.lblFacturado.Size = new System.Drawing.Size(99, 19);
            this.lblFacturado.TabIndex = 1;
            this.lblFacturado.Text = "Facturado: $0";
            // 
            // lblCobrado
            // 
            this.lblCobrado.AutoSize = true;
            this.lblCobrado.Depth = 0;
            this.lblCobrado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCobrado.Location = new System.Drawing.Point(260, 64);
            this.lblCobrado.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCobrado.Name = "lblCobrado";
            this.lblCobrado.Size = new System.Drawing.Size(87, 19);
            this.lblCobrado.TabIndex = 2;
            this.lblCobrado.Text = "Cobrado: $0";
            // 
            // lblPendiente
            // 
            this.lblPendiente.AutoSize = true;
            this.lblPendiente.Depth = 0;
            this.lblPendiente.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPendiente.Location = new System.Drawing.Point(500, 64);
            this.lblPendiente.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPendiente.Name = "lblPendiente";
            this.lblPendiente.Size = new System.Drawing.Size(97, 19);
            this.lblPendiente.TabIndex = 3;
            this.lblPendiente.Text = "Pendiente: $0";
            // 
            // lblFacturas
            // 
            this.lblFacturas.AutoSize = true;
            this.lblFacturas.Depth = 0;
            this.lblFacturas.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFacturas.Location = new System.Drawing.Point(20, 96);
            this.lblFacturas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFacturas.Name = "lblFacturas";
            this.lblFacturas.Size = new System.Drawing.Size(80, 19);
            this.lblFacturas.TabIndex = 4;
            this.lblFacturas.Text = "Facturas: 0";
            // 
            // lblPedidos
            // 
            this.lblPedidos.AutoSize = true;
            this.lblPedidos.Depth = 0;
            this.lblPedidos.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPedidos.Location = new System.Drawing.Point(360, 96);
            this.lblPedidos.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedidos.Name = "lblPedidos";
            this.lblPedidos.Size = new System.Drawing.Size(212, 19);
            this.lblPedidos.TabIndex = 5;
            this.lblPedidos.Text = "Pedidos activos/completados";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Depth = 0;
            this.lblStock.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStock.Location = new System.Drawing.Point(720, 96);
            this.lblStock.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(93, 19);
            this.lblStock.TabIndex = 6;
            this.lblStock.Text = "Stock bajo: 0";
            // 
            // lblCompras
            // 
            this.lblCompras.AutoSize = true;
            this.lblCompras.Depth = 0;
            this.lblCompras.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCompras.Location = new System.Drawing.Point(900, 96);
            this.lblCompras.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCompras.Name = "lblCompras";
            this.lblCompras.Size = new System.Drawing.Size(290, 19);
            this.lblCompras.TabIndex = 7;
            this.lblCompras.Text = "Órdenes de compra pendientes/recibidas";
            // 
            // btnExportar
            // 
            this.btnExportar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExportar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExportar.Depth = 0;
            this.btnExportar.HighEmphasis = true;
            this.btnExportar.Icon = null;
            this.btnExportar.Location = new System.Drawing.Point(20, 121);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnExportar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExportar.Size = new System.Drawing.Size(95, 36);
            this.btnExportar.TabIndex = 17;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExportar.UseAccentColor = false;
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.BtnExportar_Click);
            // 
            // gridFacturacion
            // 
            this.gridFacturacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridFacturacion.Location = new System.Drawing.Point(20, 200);
            this.gridFacturacion.Name = "gridFacturacion";
            this.gridFacturacion.ReadOnly = true;
            this.gridFacturacion.RowHeadersWidth = 51;
            this.gridFacturacion.Size = new System.Drawing.Size(720, 210);
            this.gridFacturacion.TabIndex = 9;
            // 
            // gridPedidos
            // 
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Location = new System.Drawing.Point(760, 200);
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersWidth = 51;
            this.gridPedidos.Size = new System.Drawing.Size(390, 210);
            this.gridPedidos.TabIndex = 10;
            // 
            // gridStock
            // 
            this.gridStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStock.Location = new System.Drawing.Point(20, 464);
            this.gridStock.Name = "gridStock";
            this.gridStock.ReadOnly = true;
            this.gridStock.RowHeadersWidth = 51;
            this.gridStock.Size = new System.Drawing.Size(540, 220);
            this.gridStock.TabIndex = 11;
            // 
            // gridCompras
            // 
            this.gridCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCompras.Location = new System.Drawing.Point(580, 464);
            this.gridCompras.Name = "gridCompras";
            this.gridCompras.ReadOnly = true;
            this.gridCompras.RowHeadersWidth = 51;
            this.gridCompras.Size = new System.Drawing.Size(570, 220);
            this.gridCompras.TabIndex = 12;
            // 
            // lblFacturacionTitulo
            // 
            this.lblFacturacionTitulo.AutoSize = true;
            this.lblFacturacionTitulo.Depth = 0;
            this.lblFacturacionTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFacturacionTitulo.Location = new System.Drawing.Point(20, 172);
            this.lblFacturacionTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFacturacionTitulo.Name = "lblFacturacionTitulo";
            this.lblFacturacionTitulo.Size = new System.Drawing.Size(85, 19);
            this.lblFacturacionTitulo.TabIndex = 13;
            this.lblFacturacionTitulo.Text = "Facturación";
            // 
            // lblPedidosTitulo
            // 
            this.lblPedidosTitulo.AutoSize = true;
            this.lblPedidosTitulo.Depth = 0;
            this.lblPedidosTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPedidosTitulo.Location = new System.Drawing.Point(760, 172);
            this.lblPedidosTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedidosTitulo.Name = "lblPedidosTitulo";
            this.lblPedidosTitulo.Size = new System.Drawing.Size(113, 19);
            this.lblPedidosTitulo.TabIndex = 14;
            this.lblPedidosTitulo.Text = "Pedidos/estado";
            // 
            // lblStockTitulo
            // 
            this.lblStockTitulo.AutoSize = true;
            this.lblStockTitulo.Depth = 0;
            this.lblStockTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStockTitulo.Location = new System.Drawing.Point(20, 436);
            this.lblStockTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblStockTitulo.Name = "lblStockTitulo";
            this.lblStockTitulo.Size = new System.Drawing.Size(76, 19);
            this.lblStockTitulo.TabIndex = 15;
            this.lblStockTitulo.Text = "Stock bajo";
            // 
            // lblComprasTitulo
            // 
            this.lblComprasTitulo.AutoSize = true;
            this.lblComprasTitulo.Depth = 0;
            this.lblComprasTitulo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblComprasTitulo.Location = new System.Drawing.Point(580, 436);
            this.lblComprasTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblComprasTitulo.Name = "lblComprasTitulo";
            this.lblComprasTitulo.Size = new System.Drawing.Size(79, 19);
            this.lblComprasTitulo.TabIndex = 16;
            this.lblComprasTitulo.Text = "Reposición";
            // 
            // UserControlReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblComprasTitulo);
            this.Controls.Add(this.lblStockTitulo);
            this.Controls.Add(this.lblPedidosTitulo);
            this.Controls.Add(this.lblFacturacionTitulo);
            this.Controls.Add(this.gridCompras);
            this.Controls.Add(this.gridStock);
            this.Controls.Add(this.gridPedidos);
            this.Controls.Add(this.gridFacturacion);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.lblCompras);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblPedidos);
            this.Controls.Add(this.lblFacturas);
            this.Controls.Add(this.lblPendiente);
            this.Controls.Add(this.lblCobrado);
            this.Controls.Add(this.lblFacturado);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlReportes";
            this.Size = new System.Drawing.Size(1691, 802);
            ((System.ComponentModel.ISupportInitialize)(this.gridFacturacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCompras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblFacturado;
        private MaterialSkin.Controls.MaterialLabel lblCobrado;
        private MaterialSkin.Controls.MaterialLabel lblPendiente;
        private MaterialSkin.Controls.MaterialLabel lblFacturas;
        private MaterialSkin.Controls.MaterialLabel lblPedidos;
        private MaterialSkin.Controls.MaterialLabel lblStock;
        private MaterialSkin.Controls.MaterialLabel lblCompras;
        private MaterialSkin.Controls.MaterialButton btnExportar;
        private System.Windows.Forms.DataGridView gridFacturacion;
        private System.Windows.Forms.DataGridView gridPedidos;
        private System.Windows.Forms.DataGridView gridStock;
        private System.Windows.Forms.DataGridView gridCompras;
        private MaterialSkin.Controls.MaterialLabel lblFacturacionTitulo;
        private MaterialSkin.Controls.MaterialLabel lblPedidosTitulo;
        private MaterialSkin.Controls.MaterialLabel lblStockTitulo;
        private MaterialSkin.Controls.MaterialLabel lblComprasTitulo;
    }
}
