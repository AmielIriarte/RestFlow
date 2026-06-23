using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlReportes : RestFlowUserControl
    {
        public UserControlReportes()
        {
            InitializeComponent();
        }

        private readonly CtrlReportes _controlador;

        public UserControlReportes(UsuarioBE usuario)
        {
            _controlador = new CtrlReportes();

            InitializeComponent();
            ConfigurarGrids();
            CargarReportes();
        }

        private void ConfigurarGrids()
        {
            ConfigurarGridFacturacion();
            ConfigurarGridPedidos();
            ConfigurarGridStock();
            ConfigurarGridCompras();
        }

        private void CargarReportes()
        {
            try
            {
                CargarResumen();
                gridFacturacion.DataSource = _controlador.ObtenerFacturacion();
                gridPedidos.DataSource = _controlador.ObtenerPedidosPorEstado();
                gridStock.DataSource = _controlador.ObtenerStockBajo();
                gridCompras.DataSource = _controlador.ObtenerCompras();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar reportes", ex.Message);
            }
        }

        private void CargarResumen()
        {
            var resumen = _controlador.ObtenerResumen();
            lblFacturado.Text = $"Facturado: ${resumen.TotalFacturado:N2}";
            lblCobrado.Text = $"Cobrado: ${resumen.TotalCobrado:N2}";
            lblPendiente.Text = $"Pendiente: ${resumen.TotalPendiente:N2}";
            lblFacturas.Text = $"Facturas: {resumen.CantidadFacturas} | Pagadas/Pendientes: {resumen.FacturasPagadas}/{resumen.FacturasPendientes}";
            lblPedidos.Text = $"Pedidos activos/completados: {resumen.PedidosActivos}/{resumen.PedidosCompletados}";
            lblStock.Text = $"Stock bajo: {resumen.StockBajo}";
            lblCompras.Text = $"Compras pendientes/recibidas: {resumen.OrdenesPendientes}/{resumen.OrdenesRecibidas}";
        }

        private void ConfigurarGridFacturacion()
        {
            gridFacturacion.AutoGenerateColumns = false;
            gridFacturacion.Columns.Clear();
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Factura", DataPropertyName = "Columna1", Width = 110 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Columna2", Width = 160 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna3", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna4", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna5", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna6", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna7", Width = 130 });
        }

        private void ConfigurarGridPedidos()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna1", Width = 140 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Columna2", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna3", Width = 110 });
        }

        private void ConfigurarGridStock()
        {
            gridStock.AutoGenerateColumns = false;
            gridStock.Columns.Clear();
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Columna1", Width = 160 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actual", DataPropertyName = "Columna2", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mínimo", DataPropertyName = "Columna3", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Columna4", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna5", Width = 100 });
        }

        private void ConfigurarGridCompras()
        {
            gridCompras.AutoGenerateColumns = false;
            gridCompras.Columns.Clear();
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Orden", DataPropertyName = "Columna1", Width = 70 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Proveedor", DataPropertyName = "Columna2", Width = 150 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna3", Width = 100 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna5", Width = 130 });
        }

        private void BtnActualizar_Click(object sender, EventArgs e) => CargarReportes();
    }
}
