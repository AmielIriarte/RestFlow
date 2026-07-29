using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlPagos : RestFlowUserControl
    {
        private readonly CtrlPagos _controlador;
        private FacturaBE _facturaSeleccionada;
        private List<FacturaBE> _facturas = new List<FacturaBE>();

        public UserControlPagos()
        {
            InitializeComponent();
            _controlador = new CtrlPagos();

            // Configuro los filtros de fecha para el historial de pagos
            dtpPagoHasta.Value = DateTime.Today;
            dtpPagoDesde.Value = DateTime.Today.AddDays(-29);

            CargarMetodosPago();
            CargarClientesHistorial();
            CargarFacturasDisponibles();
            CargarHistorialPagos();
        }

        private void CargarClientesHistorial()
        {
            comboClientePago.DataSource = _controlador.CargarComboboxClientes();
            comboClientePago.DisplayMember = "NombreEmail";
            comboClientePago.ValueMember = "Id";
            comboClientePago.SelectedIndex = 0;
        }

        private void CargarMetodosPago()
        {
            comboMetodoPago.DataSource = _controlador.ObtenerMetodosPago();
            comboMetodoPago.DisplayMember = "Nombre";
            comboMetodoPago.ValueMember = "Id";
        }

        private void CargarFacturasDisponibles()
        {
            _facturas = _controlador.ObtenerFacturasPendientesDePago();
            DGVFacturas.DataSource = _facturas.Select(f => new
            {
                f.Id,
                f.Numero,
                Cliente = f.Cliente?.Nombre ?? "N/A",
                PedidoId = f.Pedido?.Id > 0 ? f.Pedido.Id.ToString() : "Manual",
                Total = f.Total.ToString("N2"),
                Pagado = _controlador.CalcularTotalPagado(f).ToString("N2"),
                Saldo = _controlador.CalcularSaldoPendiente(f).ToString("N2"),
                Estado = _controlador.ObtenerEstadoPagoDeFactura(f),
                Fecha = f.Fecha.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            if (DGVFacturas.Rows.Count == 0)
            {
                LimpiarCampos();
            }
        }

        private void CargarHistorialPagos()
        {   // Obtengo los filtros
            var desde = dtpPagoDesde.Value.Date;
            var hasta = dtpPagoHasta.Value.Date;

            if (desde > hasta)
            {
                var auxiliar = desde;
                desde = hasta;
                hasta = auxiliar;
            }
            // Cargo el historial de pagos con los filtros
            DGVHistorial.DataSource = _controlador.ObtenerHistorialPagos(
                desde,
                hasta,
                (comboClientePago.SelectedItem as ClienteBE)?.Id ?? 0);

            DGVHistorial.Columns["FechaPago"].HeaderText = "Fecha de Pago";
            DGVHistorial.Columns["FechaFactura"].HeaderText = "Fecha de Factura";
            DGVHistorial.Columns["EstadoFactura"].HeaderText = "Estado";
            DGVHistorial.Columns["RegistradoPor"].HeaderText = "Registrado Por";
            DGVHistorial.Columns["Comprobante"].HeaderText = "Comprobante";
        }

        private bool GuardarReciboPdf(PagoBE pago)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar recibo PDF";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"REC-{_facturaSeleccionada.Numero}-{pago.Id:000}.pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return false;

                _controlador.GenerarPdfRecibo(_facturaSeleccionada.Id, pago.Id, dialog.FileName);
                return true;
            }
        }

        private void LimpiarCampos()
        {
            _facturaSeleccionada = null;
            lblFacturaInfo.Text = "Seleccione una factura";
            txtMonto.Clear();

            if (comboMetodoPago.Items.Count > 0)
                comboMetodoPago.SelectedIndex = 0;
        }

        private void BtnValidar_Click(object sender, EventArgs e)
        {
            if (_facturaSeleccionada == null)
            {
                MsgError("Seleccion", "Seleccione una factura.");
                return;
            }

            if (!_controlador.TryParseMonto(txtMonto.Text, out var monto) || monto <= 0)
            {
                MsgError("Validacion", "Monto invalido.");
                return;
            }

            try
            {
                var metodoPagoId = _controlador.ObtenerIdMetodoPago(comboMetodoPago.SelectedItem as MetodoPagoBE);
                var pago = _controlador.RegistrarPago(_facturaSeleccionada.Id, metodoPagoId, monto);
                var facturaActualizada = _controlador.ObtenerFacturasPorId(_facturaSeleccionada.Id);
                var saldoActualizado = _controlador.CalcularSaldoPendiente(facturaActualizada);

                // Genero el recibo PDF y armo el resumen del recibo
                var pdfGenerado = GuardarReciboPdf(pago);
                var recibo = _controlador.ConstruirResumenRecibo(facturaActualizada, pago, pdfGenerado);

                MsgInfo("Pago Registrado", $"Pago procesado correctamente.\nFactura: {_facturaSeleccionada.Numero}\nMonto aplicado: ${pago.Monto:N2}\nSaldo pendiente: ${saldoActualizado:N2}");

                // Limpio los campos y actualizo las vistas
                LimpiarCampos();
                CargarFacturasDisponibles();
                CargarHistorialPagos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridFacturas_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVFacturas.CurrentRow == null || DGVFacturas.CurrentRow.IsNewRow)
                return;

            var idValue = DGVFacturas.CurrentRow.Cells["Id"].Value;
            if (idValue == null)
                return;

            var id = Convert.ToInt32(idValue);
            _facturaSeleccionada = _facturas.FirstOrDefault(f => f.Id == id);
            if (_facturaSeleccionada == null)
                return;

            var saldo = _controlador.CalcularSaldoPendiente(_facturaSeleccionada);
            var pagado = _controlador.CalcularTotalPagado(_facturaSeleccionada);
            lblFacturaInfo.Text = $"Factura: {_facturaSeleccionada.Numero} | Cliente: {_facturaSeleccionada.Cliente?.Nombre ?? "N/A"} | Pagado: ${pagado:N2} | Saldo: ${saldo:N2}";

            if (comboMetodoPago.Items.Count > 0 && comboMetodoPago.SelectedIndex < 0)
                comboMetodoPago.SelectedIndex = 0;

            txtMonto.Text = saldo.ToString("N2");
        }

        private void BtnFiltrarPagos_Click(object sender, EventArgs e)
        {
            CargarHistorialPagos();
        }

        private void BtnTodosPagos_Click(object sender, EventArgs e)
        {
            dtpPagoDesde.Value = dtpPagoDesde.MinDate;
            dtpPagoHasta.Value = DateTime.Today;
            comboClientePago.SelectedIndex = 0;
            CargarHistorialPagos();
        }

        private void comboClientePago_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarHistorialPagos();
        }

        private void dtpPagoDesde_ValueChanged(object sender, EventArgs e)
        {
            CargarHistorialPagos();
        }

        private void dtpPagoHasta_ValueChanged(object sender, EventArgs e)
        {
            CargarHistorialPagos();
        }
    }
}

