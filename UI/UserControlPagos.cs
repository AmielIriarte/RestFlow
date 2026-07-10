using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlPagos : RestFlowUserControl
    {
        private readonly CtrlFacturas _controlador;

        private List<FacturaBE> _facturas = new List<FacturaBE>();
        private FacturaBE _facturaSeleccionada;

        public UserControlPagos(UsuarioBE usuario)
        {
            _controlador = new CtrlFacturas(usuario);

            InitializeComponent();
            ConfigurarGrids();
            ConfigurarFiltroHistorial();
            CargarMetodosPago();
            CargarFacturas();
            CargarHistorialPagos();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayout();
        }

        private void ConfigurarGrids()
        {
            gridFacturas.AutoGenerateColumns = false;
            gridFacturas.Columns.Clear();
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNumero", HeaderText = "Numero", DataPropertyName = "Numero", Width = 120 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCliente", HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 180 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPedido", HeaderText = "Pedido", DataPropertyName = "Pedido", Width = 80 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total", DataPropertyName = "Total", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPagado", HeaderText = "Pagado", DataPropertyName = "Pagado", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSaldo", HeaderText = "Saldo", DataPropertyName = "Saldo", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 95 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 130 });

            gridHistorial.AutoGenerateColumns = false;
            gridHistorial.Columns.Clear();
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pago", DataPropertyName = "PagoId", Width = 70 });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Factura", DataPropertyName = "Factura", Width = 120 });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 180 });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Metodo", DataPropertyName = "Metodo", Width = 130 });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Monto", DataPropertyName = "Monto", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha pago", DataPropertyName = "FechaPago", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha factura", DataPropertyName = "FechaFactura", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado factura", DataPropertyName = "EstadoFactura", Width = 120 });
            gridHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Comprobante", DataPropertyName = "Comprobante", Width = 240 });
        }

        private void ConfigurarFiltroHistorial()
        {
            dtpPagoHasta.Value = DateTime.Today;
            dtpPagoDesde.Value = DateTime.Today.AddDays(-29);
        }

        private void CargarMetodosPago()
        {
            comboMetodoPago.DataSource = _controlador.ObtenerMetodosPago();
            comboMetodoPago.DisplayMember = "Nombre";
            comboMetodoPago.ValueMember = "Id";
        }

        private void CargarFacturas()
        {
            _facturas = _controlador.ObtenerPendientesDePago();
            gridFacturas.DataSource = _facturas.Select(f => new
            {
                f.Id,
                f.Numero,
                Cliente = f.Cliente?.Nombre ?? "N/A",
                Pedido = f.Pedido?.Id > 0 ? f.Pedido.Id.ToString() : "Manual",
                Total = f.Total.ToString("N2"),
                Pagado = _controlador.CalcularTotalPagado(f).ToString("N2"),
                Saldo = _controlador.CalcularSaldoPendiente(f).ToString("N2"),
                Estado = _controlador.ObtenerEstadoPago(f),
                Fecha = f.Fecha.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            if (gridFacturas.Rows.Count == 0)
            {
                LimpiarCampos();
            }
        }

        private void CargarHistorialPagos()
        {
            var desde = dtpPagoDesde.Value.Date;
            var hasta = dtpPagoHasta.Value.Date;

            if (desde > hasta)
            {
                var auxiliar = desde;
                desde = hasta;
                hasta = auxiliar;
            }

            gridHistorial.DataSource = _controlador.ObtenerHistorialPagos(
                desde,
                hasta);
        }

        private void AjustarLayout()
        {
            if (tabsPagos == null || EnModoDisenio)
                return;

            var altoTabs = Math.Max(382, Height - 420);
            tabsPagos.Height = altoTabs;

            var yInfo = tabsPagos.Bottom + 28;
            lblFacturaInfo.Top = yInfo;
            lblMetodoPago.Top = yInfo + 46;
            lblMonto.Top = yInfo + 46;
            comboMetodoPago.Top = yInfo + 68;
            txtMonto.Top = yInfo + 74;
            btnValidar.Top = yInfo + 64;
            btnLimpiar.Top = yInfo + 64;
        }

        private void SeleccionarFactura()
        {
            if (gridFacturas.CurrentRow == null || gridFacturas.CurrentRow.IsNewRow)
                return;

            var idValue = gridFacturas.CurrentRow.Cells["colId"].Value;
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

        private void ValidarTransaccion()
        {
            if (_facturaSeleccionada == null)
            {
                MsgError("Seleccion", "Seleccione una factura.");
                return;
            }

            if (!TryParseMonto(txtMonto.Text, out var monto) || monto <= 0)
            {
                MsgError("Validacion", "Monto invalido.");
                return;
            }

            try
            {
                var saldo = _controlador.CalcularSaldoPendiente(_facturaSeleccionada);
                var metodoPagoId = ObtenerMetodoPagoSeleccionadoId();
                var pago = _controlador.RegistrarPago(_facturaSeleccionada.Id, metodoPagoId, monto);
                var facturaActualizada = _controlador.ObtenerPorId(_facturaSeleccionada.Id);
                var saldoActualizado = _controlador.CalcularSaldoPendiente(facturaActualizada);

                EmitirRecibo(pago);
                MsgInfo("Pago Registrado", $"Pago procesado correctamente.\nFactura: {_facturaSeleccionada.Numero}\nMonto aplicado: ${pago.Monto:N2}\nSaldo pendiente: ${saldoActualizado:N2}");

                LimpiarCampos();
                CargarFacturas();
                CargarHistorialPagos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private bool TryParseMonto(string texto, out decimal monto)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
        }

        private int ObtenerMetodoPagoSeleccionadoId()
        {
            var metodo = comboMetodoPago.SelectedItem as MetodoPagoBE;
            if (metodo == null)
                throw new InvalidOperationException("Seleccione un metodo de pago.");

            return metodo.Id;
        }

        private void EmitirRecibo(PagoBE pago)
        {
            var recibo = "RECIBO DE PAGO\n";
            recibo += "========================================\n";
            recibo += $"Numero: {_facturaSeleccionada.Numero}\n";
            recibo += $"Cliente: {_facturaSeleccionada.Cliente?.Nombre ?? "N/A"}\n";
            recibo += $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm:ss}\n";
            recibo += $"Metodo: {pago.MetodoPago?.Nombre ?? "N/A"}\n";
            recibo += $"Monto recibido: ${pago.MontoRecibido:N2}\n";
            recibo += $"Monto aplicado: ${pago.Monto:N2}\n";

            if (pago.Cambio > 0)
                recibo += $"Cambio: ${pago.Cambio:N2}\n";

            recibo += "========================================\n";
            recibo += "Gracias por su pago.";

            var pdfGenerado = GuardarReciboPdf(pago);
            if (pdfGenerado)
                recibo += "\nPDF generado correctamente.";

            MsgInfo("Recibo", recibo);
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
            ValidarTransaccion();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridFacturas_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarFactura();
        }

        private void BtnFiltrarPagos_Click(object sender, EventArgs e)
        {
            CargarHistorialPagos();
        }

        private void BtnTodosPagos_Click(object sender, EventArgs e)
        {
            dtpPagoDesde.Value = dtpPagoDesde.MinDate;
            dtpPagoHasta.Value = DateTime.Today;
            CargarHistorialPagos();
        }
    }
}

