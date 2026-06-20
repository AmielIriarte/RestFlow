using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BE;
using BLL;
using CTRL_UI;

namespace UI
{
    public partial class UserControlFacturacion : RestFlowUserControl
    {
        private readonly UsuarioBE _usuario;
        private readonly ClienteBLL _clienteBLL;
        private readonly CtrlFacturas _ctrlFacturas;

        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private ClienteBE _clienteSeleccionado;
        private decimal _subtotal = 0;
        private decimal _descuento = 0;
        private decimal _total = 0;

        public UserControlFacturacion(UsuarioBE usuario)
        {
            _usuario = usuario;
            _clienteBLL = new ClienteBLL();
            _ctrlFacturas = new CtrlFacturas(usuario);

            InitializeComponent();
            gridItems.AllowUserToAddRows = false;
            CargarClientes();
        }

        private void CargarClientes()
        {
            _clientes = _clienteBLL.ObtenerTodos();
            comboCliente.DataSource = _clientes;
            comboCliente.DisplayMember = "Nombre";
            comboCliente.ValueMember = "Id";
        }

        private void SeleccionarCliente()
        {
            _clienteSeleccionado = comboCliente.SelectedItem as ClienteBE;
            if (_clienteSeleccionado != null)
            {
                lblClienteInfo.Text = $"Telefono: {_clienteSeleccionado.Telefono} | Email: {_clienteSeleccionado.Email}";
            }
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
            if (!decimal.TryParse(txtDescuentoPorcentaje.Text, out decimal porcentaje) || porcentaje < 0 || porcentaje > 100)
            {
                MsgError("Validacion", "Porcentaje de descuento invalido.");
                return;
            }

            _descuento = _subtotal * (porcentaje / 100);
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            _total = _subtotal - _descuento;
            lblSubtotal.Text = $"Subtotal: ${_subtotal:N2}";
            lblDescuento.Text = $"Descuento: ${_descuento:N2}";
            lblTotal.Text = $"Total: ${_total:N2}";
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
                    Numero = $"F-{DateTime.Now:yyyyMMddHHmmss}",
                    Fecha = DateTime.Now,
                    Cliente = _clienteSeleccionado,
                    Subtotal = _subtotal,
                    DescuentoAplicado = _descuento,
                    Total = _total
                };

                _ctrlFacturas.GenerarFactura(factura);
                MsgInfo("Exito", $"Factura generada: {factura.Numero}\nTotal: ${factura.Total:N2}");
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            _subtotal = 0;
            _descuento = 0;
            _total = 0;
            gridItems.Rows.Clear();
            txtDescuentoPorcentaje.Clear();
            ActualizarTotal();
            CargarClientes();
        }

        private void BtnAgregar_Click(object sender, EventArgs e) => AgregarItem();
        private void BtnDescuento_Click(object sender, EventArgs e) => AplicarDescuento();
        private void BtnGenerar_Click(object sender, EventArgs e) => GenerarFactura();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarFormulario();
        private void ComboCliente_SelectedIndexChanged(object sender, EventArgs e) => SeleccionarCliente();
    }
}

