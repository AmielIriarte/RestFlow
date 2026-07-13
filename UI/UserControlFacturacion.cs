using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlFacturacion : RestFlowUserControl
    {
        private readonly CtrlFacturas _ctrlFacturas;

        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private List<PedidoBE> _pedidosFacturables = new List<PedidoBE>();
        private ClienteBE _clienteSeleccionado;
        private PedidoBE _pedidoSeleccionado;
        private decimal _subtotal = 0;
        private decimal _descuento = 0;
        private decimal _descuentoPromociones = 0;
        private decimal _descuentoClienteFrecuente = 0;
        private decimal _descuentoManual = 0;
        private decimal _total = 0;
        private bool _cargandoCombos;

        public UserControlFacturacion()
        {
            InitializeComponent();
            gridItems.AllowUserToAddRows = false;
            AjustarLayoutResponsive();
            ActualizarTotal();
        }

        public UserControlFacturacion(UsuarioBE usuario) : this()
        {
            _ctrlFacturas = new CtrlFacturas(usuario);
            CargarClientes();
            CargarPedidosFacturables();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || gridItems == null)
                return;

            const int espacio = 12;
            const int anchoPrecio = 100;
            const int anchoCantidad = 80;
            const int anchoPanelDerecho = 180;
            const int anchoBoton = 118;
            var panelTotalesX = Math.Max(760, Width - (anchoPanelDerecho + 100));
            var anchoGrilla = Math.Max(600, panelTotalesX - gridItems.Left - 24);
            var anchoDescripcion = Math.Max(220,
                panelTotalesX - txtDescripcion.Left - anchoPrecio - anchoCantidad - btnAgregar.Width - (espacio * 3));

            comboPedido.Width = Math.Max(320, panelTotalesX - comboPedido.Left - 24);
            lblClienteInfo.MaximumSize = new System.Drawing.Size(
                Math.Max(180, panelTotalesX - lblClienteInfo.Left - 20),
                0);

            txtDescripcion.Width = anchoDescripcion;

            txtPrecio.Left = txtDescripcion.Right + espacio;
            txtPrecio.Width = anchoPrecio;
            lblPrecio.Left = txtPrecio.Left;

            numCantidad.Left = txtPrecio.Right + espacio;
            numCantidad.Width = anchoCantidad;
            lblCantidad.Left = numCantidad.Left;

            btnAgregar.Left = numCantidad.Right + espacio;

            gridItems.Width = anchoGrilla;
            gridItems.Height = Math.Max(350, Height - gridItems.Top - 36);

            lblDescuentoPorcentaje.Left = panelTotalesX;
            txtDescuentoPorcentaje.Left = panelTotalesX;
            txtDescuentoPorcentaje.Width = 90;

            btnDescuento.SetBounds(panelTotalesX, btnDescuento.Top, anchoBoton, btnDescuento.Height);
            lblSubtotal.Left = panelTotalesX;
            lblDescuento.Left = panelTotalesX;
            lblTotal.Left = panelTotalesX;

            btnGenerar.SetBounds(panelTotalesX, btnGenerar.Top, anchoBoton, btnGenerar.Height);
            btnLimpiar.SetBounds(panelTotalesX, btnLimpiar.Top, anchoBoton, btnLimpiar.Height);
            TraerResumenAlFrente();
        }

        private void CargarClientes()
        {
            _clientes = _ctrlFacturas.ObtenerClientes();
            comboCliente.DataSource = _clientes;
            comboCliente.DisplayMember = "Nombre";
            comboCliente.ValueMember = "Id";
        }

        private void CargarPedidosFacturables()
        {
            _cargandoCombos = true;
            _pedidosFacturables = _ctrlFacturas.ObtenerPedidosFacturables();

            var opciones = new List<PedidoFacturaOpcion>
            {
                new PedidoFacturaOpcion(null)
            };

            opciones.AddRange(_pedidosFacturables.Select(p => new PedidoFacturaOpcion(p)));

            comboPedido.DataSource = null;
            comboPedido.DataSource = opciones;
            comboPedido.DisplayMember = "Descripcion";
            _cargandoCombos = false;

            HabilitarEdicionManual(true);
        }

        private void SeleccionarCliente()
        {
            _clienteSeleccionado = comboCliente.SelectedItem as ClienteBE;
            ActualizarInformacionCliente();
            ActualizarTotal();
        }

        private void SeleccionarPedido()
        {
            if (_cargandoCombos)
                return;

            var opcion = comboPedido.SelectedItem as PedidoFacturaOpcion;
            _pedidoSeleccionado = opcion?.Pedido;

            if (_pedidoSeleccionado == null || _pedidoSeleccionado.Id == 0)
            {
                LimpiarItemsFactura();
                HabilitarEdicionManual(true);
                return;
            }

            CargarPedidoEnFactura(_pedidoSeleccionado);
            HabilitarEdicionManual(false);
        }

        private void CargarPedidoEnFactura(PedidoBE pedido)
        {
            LimpiarItemsFactura();
            SeleccionarClienteDelPedido(pedido);

            foreach (var detalle in pedido.Detalles ?? new List<DetallePedidoBE>())
            {
                var precioUnitario = detalle.Cantidad == 0 ? 0 : (decimal)detalle.PrecioTotal / detalle.Cantidad;
                var subtotalItem = (decimal)detalle.PrecioTotal;
                _subtotal += subtotalItem;
                if (detalle.Item?.Descuento?.EstaVigente(DateTime.Now) == true)
                    _descuentoPromociones += subtotalItem * (decimal)detalle.Item.Descuento.Valor / 100m;

                gridItems.Rows.Add(
                    detalle.Item?.Nombre ?? "N/A",
                    precioUnitario.ToString("N2"),
                    detalle.Cantidad,
                    subtotalItem.ToString("N2"));
            }

            txtDescuentoPorcentaje.Text = "0";
            _descuentoClienteFrecuente = 0;
            _descuentoManual = 0;
            ActualizarTotal();
        }

        private void SeleccionarClienteDelPedido(PedidoBE pedido)
        {
            if (pedido.Cliente == null)
                return;

            foreach (var item in comboCliente.Items)
            {
                if (item is ClienteBE cliente && cliente.Id == pedido.Cliente.Id)
                {
                    comboCliente.SelectedItem = cliente;
                    return;
                }
            }

            _clienteSeleccionado = pedido.Cliente;
            ActualizarInformacionCliente();
        }

        private void AgregarItem()
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MsgError("Validacion", "Descripcion requerida.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MsgError("Validacion", "Precio invalido.");
                return;
            }

            if (!int.TryParse(numCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MsgError("Validacion", "Cantidad invalida.");
                return;
            }

            var subtotalItem = precio * cantidad;
            _subtotal += subtotalItem;

            gridItems.Rows.Add(
                txtDescripcion.Text,
                precio.ToString("N2"),
                cantidad,
                subtotalItem.ToString("N2")
            );

            LimpiarItem();
            ActualizarTotal();
        }

        private void LimpiarItem()
        {
            txtDescripcion.Clear();
            txtPrecio.Clear();
            numCantidad.Value = 1;
        }

        private void AplicarDescuento()
        {
            if (!TryParsePorcentaje(txtDescuentoPorcentaje.Text, out var porcentaje) || porcentaje < 0 || porcentaje > 100)
            {
                MsgError("Validacion", "Porcentaje de descuento invalido.");
                return;
            }

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            var porcentajeManual = ObtenerPorcentajeDescuentoManual();
            var montoBaseFrecuente = Math.Max(0, _subtotal - _descuentoPromociones);
            _descuentoClienteFrecuente = _ctrlFacturas == null
                ? 0
                : _ctrlFacturas.CalcularDescuentoClienteFrecuente(_clienteSeleccionado, montoBaseFrecuente);
            var montoBaseManual = Math.Max(0, montoBaseFrecuente - _descuentoClienteFrecuente);
            _descuentoManual = montoBaseManual * (porcentajeManual / 100m);
            _descuento = _descuentoPromociones + _descuentoClienteFrecuente + _descuentoManual;
            _total = _subtotal - _descuento;
            lblSubtotal.Text = $"Subtotal: ${_subtotal:N2}";
            lblDescuento.Text = _descuentoClienteFrecuente > 0
                ? $"Descuento: ${_descuento:N2} (incluye 5% frecuente)"
                : $"Descuento: ${_descuento:N2}";
            lblTotal.Text = $"Total: ${_total:N2}";
            TraerResumenAlFrente();
        }

        private void TraerResumenAlFrente()
        {
            lblDescuentoPorcentaje.BringToFront();
            txtDescuentoPorcentaje.BringToFront();
            btnDescuento.BringToFront();
            lblSubtotal.BringToFront();
            lblDescuento.BringToFront();
            lblTotal.BringToFront();
            btnGenerar.BringToFront();
            btnLimpiar.BringToFront();
        }

        private void ActualizarInformacionCliente()
        {
            if (_clienteSeleccionado == null)
            {
                lblClienteInfo.Text = "Seleccione un cliente";
                return;
            }

            var leyendaFrecuente = _ctrlFacturas.EsClienteFrecuente(_clienteSeleccionado)
                ? " | Cliente frecuente: 5% desc."
                : string.Empty;
            lblClienteInfo.Text = $"Telefono: {_clienteSeleccionado.Telefono} | Email: {_clienteSeleccionado.Email}{leyendaFrecuente}";
        }

        private decimal ObtenerPorcentajeDescuentoManual()
        {
            return TryParsePorcentaje(txtDescuentoPorcentaje.Text, out var porcentaje) && porcentaje >= 0
                ? porcentaje
                : 0;
        }

        private static bool TryParsePorcentaje(string texto, out decimal porcentaje)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out porcentaje)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out porcentaje);
        }

        private void GenerarFactura()
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un cliente.");
                return;
            }

            if (gridItems.Rows.Count == 0)
            {
                MsgError("Items", "Agregue al menos un item.");
                return;
            }

            try
            {
                var factura = new FacturaBE
                {
                    Id = 0,
                    Fecha = DateTime.Now,
                    Cliente = _clienteSeleccionado,
                    Pedido = _pedidoSeleccionado?.Id > 0 ? _pedidoSeleccionado : null,
                    Subtotal = _subtotal,
                    DescuentoAplicado = _descuento,
                    Total = _total,
                    Detalles = ConstruirDetallesFactura()
                };

                _ctrlFacturas.GenerarFactura(factura);
                var pdfGenerado = false;
                try
                {
                    pdfGenerado = GuardarPdfFactura(factura);
                }
                catch (Exception pdfEx)
                {
                    MsgError("PDF", pdfEx.Message);
                }

                var mensaje = $"Factura generada: {factura.Numero}\nTotal: ${factura.Total:N2}\nDisponible para cobrar en Pagos.";
                if (pdfGenerado)
                    mensaje += "\nPDF generado correctamente.";

                MsgInfo("Exito", mensaje);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private List<DetalleFacturaBE> ConstruirDetallesFactura()
        {
            var detalles = new List<DetalleFacturaBE>();

            foreach (DataGridViewRow row in gridItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var descripcion = row.Cells[0].Value?.ToString();
                decimal.TryParse(row.Cells[1].Value?.ToString(), out var precioUnitario);
                int.TryParse(row.Cells[2].Value?.ToString(), out var cantidad);
                decimal.TryParse(row.Cells[3].Value?.ToString(), out var subtotal);

                detalles.Add(new DetalleFacturaBE
                {
                    Id = detalles.Count + 1,
                    Descripcion = descripcion,
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = subtotal
                });
            }

            return detalles;
        }

        private bool GuardarPdfFactura(FacturaBE factura)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar factura PDF";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"{factura.Numero}.pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return false;

                _ctrlFacturas.GenerarPdf(factura.Id, dialog.FileName);
                return true;
            }
        }

        private void LimpiarFormulario()
        {
            _pedidoSeleccionado = null;
            _subtotal = 0;
            _descuento = 0;
            _descuentoPromociones = 0;
            _descuentoManual = 0;
            _total = 0;
            gridItems.Rows.Clear();
            txtDescuentoPorcentaje.Clear();
            LimpiarItem();
            ActualizarTotal();
            CargarClientes();
            CargarPedidosFacturables();
        }

        private void LimpiarItemsFactura()
        {
            _subtotal = 0;
            _descuento = 0;
            _descuentoPromociones = 0;
            _descuentoClienteFrecuente = 0;
            _descuentoManual = 0;
            _total = 0;
            gridItems.Rows.Clear();
            txtDescuentoPorcentaje.Text = "0";
            ActualizarTotal();
        }

        private void HabilitarEdicionManual(bool habilitado)
        {
            txtDescripcion.Enabled = habilitado;
            txtPrecio.Enabled = habilitado;
            numCantidad.Enabled = habilitado;
            btnAgregar.Enabled = habilitado;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            AgregarItem();
        }

        private void BtnDescuento_Click(object sender, EventArgs e)
        {
            AplicarDescuento();
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            GenerarFactura();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void ComboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarCliente();
        }

        private void ComboPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarPedido();
        }

        private class PedidoFacturaOpcion
        {
            public PedidoFacturaOpcion(PedidoBE pedido)
            {
                Pedido = pedido;
            }

            public PedidoBE Pedido { get; }

            public string Descripcion
            {
                get
                {
                    if (Pedido == null || Pedido.Id == 0)
                        return "Manual / sin pedido";

                    var cliente = Pedido.Cliente?.Nombre ?? "N/A";
                    var total = Pedido.Detalles?.Sum(d => d.PrecioTotal) ?? 0;
                    return $"Pedido {Pedido.Id} - {cliente} - ${total:N2} - {Pedido.Estado}";
                }
            }
        }
    }
}

