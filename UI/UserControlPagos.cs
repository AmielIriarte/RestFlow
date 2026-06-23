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
            ConfigurarGrid();
            CargarMetodosPago();
            CargarFacturas();
        }

        private void ConfigurarGrid()
        {
            gridFacturas.AutoGenerateColumns = false;
            gridFacturas.Columns.Clear();
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNumero", HeaderText = "Numero", DataPropertyName = "Numero", Width = 120 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCliente", HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 180 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total", DataPropertyName = "Total", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPagado", HeaderText = "Pagado", DataPropertyName = "Pagado", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSaldo", HeaderText = "Saldo", DataPropertyName = "Saldo", Width = 100 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 95 });
            gridFacturas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 130 });
        }

        private void CargarMetodosPago()
        {
            comboMetodoPago.DataSource = new List<MetodoPagoBE>
            {
                new BEPagoEfectivo(1, "Efectivo", "Pago en efectivo"),
                new BEPagoTarjeta(2, "Tarjeta", "Pago con tarjeta"),
                new BEPagoTransferencia(3, "Transferencia", "Pago por transferencia")
            };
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
                var metodoPago = CrearMetodoPagoSeleccionado();
                var cambio = monto - saldo;
                var pago = _controlador.RegistrarPago(_facturaSeleccionada.Id, metodoPago, monto);
                var facturaActualizada = _controlador.ObtenerPorId(_facturaSeleccionada.Id);
                var saldoActualizado = _controlador.CalcularSaldoPendiente(facturaActualizada);

                EmitirRecibo(pago, monto, cambio);
                MsgInfo("Pago Registrado", $"Pago procesado correctamente.\nFactura: {_facturaSeleccionada.Numero}\nMonto aplicado: ${pago.Monto:N2}\nSaldo pendiente: ${saldoActualizado:N2}");

                LimpiarCampos();
                CargarFacturas();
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

        private MetodoPagoBE CrearMetodoPagoSeleccionado()
        {
            var metodo = comboMetodoPago.SelectedItem as MetodoPagoBE;
            if (metodo == null)
                throw new InvalidOperationException("Seleccione un metodo de pago.");

            if (metodo is BEPagoEfectivo)
                return new BEPagoEfectivo(metodo.Id, metodo.Nombre, metodo.Descripcion);

            if (metodo is BEPagoTarjeta)
                return new BEPagoTarjeta(metodo.Id, metodo.Nombre, metodo.Descripcion);

            if (metodo is BEPagoTransferencia)
                return new BEPagoTransferencia(metodo.Id, metodo.Nombre, metodo.Descripcion);

            throw new InvalidOperationException("Metodo de pago no soportado.");
        }

        private void EmitirRecibo(PagoBE pago, decimal montoRecibido, decimal cambio)
        {
            var recibo = "RECIBO DE PAGO\n";
            recibo += "========================================\n";
            recibo += $"Numero: {_facturaSeleccionada.Numero}\n";
            recibo += $"Cliente: {_facturaSeleccionada.Cliente?.Nombre ?? "N/A"}\n";
            recibo += $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm:ss}\n";
            recibo += $"Metodo: {pago.MetodoPago?.Nombre ?? "N/A"}\n";
            recibo += $"Monto recibido: ${montoRecibido:N2}\n";
            recibo += $"Monto aplicado: ${pago.Monto:N2}\n";

            if (cambio > 0)
                recibo += $"Cambio: ${cambio:N2}\n";

            recibo += "========================================\n";
            recibo += "Gracias por su pago.";

            MsgInfo("Recibo", recibo);
        }

        private void LimpiarCampos()
        {
            _facturaSeleccionada = null;
            lblFacturaInfo.Text = "Seleccione una factura";
            txtMonto.Clear();

            if (comboMetodoPago.Items.Count > 0)
                comboMetodoPago.SelectedIndex = 0;
        }

        private void BtnValidar_Click(object sender, EventArgs e) => ValidarTransaccion();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
        private void GridFacturas_SelectionChanged(object sender, EventArgs e) => SeleccionarFactura();
    }
}

