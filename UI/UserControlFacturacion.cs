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
        private ClienteBE _clienteSeleccionado;
        private PedidoBE _pedidoSeleccionado;
        private decimal _subtotal = 0;
        private decimal _descuento = 0;
        private decimal _descuentoPromociones = 0;
        private decimal _descuentoClienteFrecuente = 0;
        private decimal _total = 0;

        public UserControlFacturacion()
        {
            InitializeComponent();
            _ctrlFacturas = new CtrlFacturas();

            ActualizarTotalesYLabels();
            CargarComboboxClientes();
            CargarComboboxPedidos();
        }

        private void CargarComboboxClientes()
        {
            comboCliente.DataSource = _ctrlFacturas.ObtenerClientes();
            comboCliente.DisplayMember = "NombreEmail";
            comboCliente.ValueMember = "Id";
            comboCliente.SelectedIndex = 0;
        }

        private void CargarComboboxPedidos()
        {
            var opciones = new List<PedidoFacturaOpcion>
            {
                new PedidoFacturaOpcion(null)
            };

            opciones.AddRange(
                _ctrlFacturas.ObtenerPedidosFacturables()
                    .Select(p => new PedidoFacturaOpcion(p)));

            comboPedido.DataSource = null;
            comboPedido.DataSource = opciones;
            comboPedido.DisplayMember = "Descripcion";
        }

        private void SeleccionarClienteDelPedido(PedidoBE pedido)
        {
            if (pedido.Cliente == null)
                return;

            // Busco el cliente en el combobox y lo selecciono
            foreach (var item in comboCliente.Items)
            {
                if (item is ClienteBE cliente && cliente.Id == pedido.Cliente.Id)
                {
                    comboCliente.SelectedItem = cliente;
                    return;
                }
            }

            _clienteSeleccionado = pedido.Cliente;
        }

        private void LimpiarItem()
        {
            txtDescripcion.Clear();
            txtPrecio.Clear();
            numCantidad.Value = 1;
        }

        private void ActualizarTotalesYLabels()
        {
            _ctrlFacturas.CalcularDescuentos(
                _clienteSeleccionado,
                txtDescuentoPorcentaje.Text,
                _subtotal,
                _descuentoPromociones,
                out _descuentoClienteFrecuente,
                out _descuento,
                out _total);

            lblSubtotal.Text = $"Subtotal: ${_subtotal:N2}";
            lblDescuento.Text = _descuentoClienteFrecuente > 0
                ? $"Descuento: ${_descuento:N2} (+5% cliente frecuente)"
                : $"Descuento: ${_descuento:N2}";
            lblTotal.Text = $"Total: ${_total:N2}";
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

        /// <summary>
        /// Muestra un diálogo para confirmar el guardado de la factura en PDF.
        /// </summary>
        /// <param name="factura"></param>
        /// <returns></returns>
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
            _total = 0;
            gridItems.Rows.Clear();
            txtDescuentoPorcentaje.Clear();
            LimpiarItem();
            ActualizarTotalesYLabels();
            CargarComboboxClientes();
            CargarComboboxPedidos();
        }

        private void LimpiarItemsFactura()
        {
            _subtotal = 0;
            _descuento = 0;
            _descuentoPromociones = 0;
            _descuentoClienteFrecuente = 0;
            _total = 0;
            gridItems.Rows.Clear();
            txtDescuentoPorcentaje.Text = "0";
            ActualizarTotalesYLabels();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            try
            {

                // Agrego el subtotal del item al subtotal general
                decimal subtotalItem = _ctrlFacturas.CalcularSubtotalItem(
                    txtDescripcion.Text, 
                    txtPrecio.Text, 
                    numCantidad.Text, 
                    out decimal precio, 
                    out int cantidad);

                _subtotal += subtotalItem;

                // Agrego el item al grid y actualizo los totales
                gridItems.Rows.Add(
                    txtDescripcion.Text,
                    precio.ToString("N2"),
                    cantidad,
                    subtotalItem.ToString("N2")
                );

                LimpiarItem();
                ActualizarTotalesYLabels();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnDescuento_Click(object sender, EventArgs e)
        {
            if (!_ctrlFacturas.TryParsePorcentaje(txtDescuentoPorcentaje.Text, out var porcentaje) || porcentaje < 0 || porcentaje > 100)
            {
                MsgError("Validacion", "Porcentaje de descuento invalido.");
                return;
            }

            ActualizarTotalesYLabels();
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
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
                {
                    mensaje += "\nPDF generado correctamente.";
                }

                MsgInfo("Exito", mensaje);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void ComboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            _clienteSeleccionado = comboCliente.SelectedItem as ClienteBE;
            ActualizarTotalesYLabels();
        }

        private void ComboPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            var opcion = comboPedido.SelectedItem as PedidoFacturaOpcion;
            _pedidoSeleccionado = opcion?.Pedido;

            LimpiarItemsFactura();

            if (_pedidoSeleccionado == null || _pedidoSeleccionado.Id == 0)
            {
                return;
            }

            // Selecciono el cliente del pedido en el combobox automáticamente
            SeleccionarClienteDelPedido(_pedidoSeleccionado);

            // Cargo los items del pedido en el DGV
            foreach (var detalle in _pedidoSeleccionado.Detalles ?? new List<DetallePedidoBE>())
            {
                decimal precioUnitario = detalle.Cantidad == 0 ? 0 : (decimal)detalle.Item.Precio;
                var subtotalItem = (decimal)detalle.PrecioTotal;
                _subtotal += subtotalItem;

                if (_ctrlFacturas.EsDescuentoVigente(detalle.Item?.Descuento, DateTime.Now))
                {
                    _descuentoPromociones += subtotalItem * (decimal)detalle.Item.Descuento.Valor / 100m;
                }

                string _nombre = detalle.Item?.Nombre ?? "N/A";
                string _precioUnitario = precioUnitario.ToString("N2", CultureInfo.InvariantCulture);
                string _cantidad = detalle.Cantidad.ToString();
                string _subtotalItem = subtotalItem.ToString("N2", CultureInfo.InvariantCulture);

                gridItems.Rows.Add(_nombre, _precioUnitario, _cantidad, _subtotalItem);
            }

            txtDescuentoPorcentaje.Text = "0";
            _descuentoClienteFrecuente = 0;
            ActualizarTotalesYLabels();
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

