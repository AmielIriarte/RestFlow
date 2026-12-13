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
            try
            {
                comboCliente.SelectedIndex = 0;
            } catch (Exception) { }
        }

        private void CargarComboboxPedidos()
        {
            comboPedido.DataSource = null;
            comboPedido.DataSource = _ctrlFacturas.ObtenerPedidosFacturables();
            comboPedido.DisplayMember = "Descripcion";
        }

        private void SeleccionarClienteDelPedido(PedidoBE pedido)
        {
            if (pedido.Cliente != null)
            {
                // Busco el cliente en el combobox y lo selecciono
                foreach (object item in comboCliente.Items)
                {
                    if (item is ClienteBE cliente && cliente.Id == pedido.Cliente.Id)
                    {
                        comboCliente.SelectedItem = cliente;
                        return;
                    }
                }

                _clienteSeleccionado = pedido.Cliente;
            }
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
            List<DetalleFacturaBE> detalles = new List<DetalleFacturaBE>();

            foreach (DataGridViewRow row in DGVItems.Rows)
            {
                if (!(row.IsNewRow))
                {
                    string descripcion = row.Cells[0].Value?.ToString();
                    decimal.TryParse(row.Cells[1].Value?.ToString(), out decimal precioUnitario);
                    int.TryParse(row.Cells[2].Value?.ToString(), out int cantidad);
                    decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal subtotal);

                    detalles.Add(new DetalleFacturaBE
                    {
                        Id = detalles.Count + 1,
                        Descripcion = descripcion,
                        Cantidad = cantidad,
                        PrecioUnitario = precioUnitario,
                        Subtotal = subtotal
                    });
                }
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
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar factura PDF";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"{factura.Numero}.pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return false;
                }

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
            DGVItems.Rows.Clear();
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
            DGVItems.Rows.Clear();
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
                DGVItems.Rows.Add(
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
            if (!_ctrlFacturas.TryParsePorcentaje(txtDescuentoPorcentaje.Text, out decimal porcentaje) ||
                porcentaje < 0 || porcentaje > 100)
            {
                MsgError("Validacion", "Porcentaje de descuento invalido.");
            } else
            {
                ActualizarTotalesYLabels();
            }
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un cliente.");
                return;
            }

            if (DGVItems.Rows.Count == 0)
            {
                MsgError("Items", "Agregue al menos un item.");
                return;
            }

            try
            {
                FacturaBE factura = new FacturaBE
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
                bool pdfGenerado = false;
                try
                {
                    pdfGenerado = GuardarPdfFactura(factura);
                }
                catch (Exception pdfEx)
                {
                    MsgError("PDF", pdfEx.Message);
                }

                string mensaje = $"Factura generada: {factura.Numero}\nTotal: ${factura.Total:N2}\nDisponible para cobrar en Pagos.";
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
            PedidoFacturaOpcionDTO opcion = comboPedido.SelectedItem as PedidoFacturaOpcionDTO;
            _pedidoSeleccionado = opcion?.Pedido;

            LimpiarItemsFactura();

            if (_pedidoSeleccionado == null || _pedidoSeleccionado.Id == 0)
            {
                return;
            }

            // Selecciono el cliente del pedido en el combobox automáticamente
            SeleccionarClienteDelPedido(_pedidoSeleccionado);

            // Cargo los items del pedido en el DGV
            foreach (DetallePedidoBE detalle in _pedidoSeleccionado.Detalles ?? new List<DetallePedidoBE>())
            {
                decimal precioUnitario = detalle.Cantidad == 0 ? 0 : (decimal)detalle.Item.Precio;
                decimal subtotalItem = (decimal)detalle.PrecioTotal;
                _subtotal += subtotalItem;

                if (_ctrlFacturas.EsDescuentoVigente(detalle.Item?.Descuento, DateTime.Now))
                {
                    _descuentoPromociones += subtotalItem * (decimal)detalle.Item.Descuento.Valor / 100m;
                }

                string _nombre = detalle.Item?.Nombre ?? "N/A";
                string _precioUnitario = precioUnitario.ToString("N2", CultureInfo.InvariantCulture);
                string _cantidad = detalle.Cantidad.ToString();
                string _subtotalItem = subtotalItem.ToString("N2", CultureInfo.InvariantCulture);

                DGVItems.Rows.Add(_nombre, _precioUnitario, _cantidad, _subtotalItem);
            }

            txtDescuentoPorcentaje.Text = "0";
            _descuentoClienteFrecuente = 0;
            ActualizarTotalesYLabels();
        }
    }
}

