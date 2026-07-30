using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;
using CTRL_UI;

namespace UI
{
    public partial class UserControlPedidos : RestFlowUserControl
    {
        private readonly CtrlPedidos _controlador;

        private List<MesaBE> _mesas = new List<MesaBE>();
        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private List<ItemMenuBE> _itemsMenu = new List<ItemMenuBE>();
        private List<PedidoBE> _pedidos = new List<PedidoBE>();
        private readonly List<DetallePedidoBE> _detalles = new List<DetallePedidoBE>();
        private PedidoBE _pedidoSeleccionado;

        public UserControlPedidos()
        {
            InitializeComponent();
            btnCompletar.Text = "Entregar pedido";

            _controlador = new CtrlPedidos();
            CargarCombos();
            CargarPedidos();
            RecargarDetalle();
        }

        private void CargarCombos()
        {
            _mesas = _controlador.ObtenerMesasDisponibles();
            // Si no hay mesas, agregamos una opción por defecto para evitar errores en el combo
            if (!_mesas.Any())
            {
                _mesas.Add(new MesaBE { Id = 0, NroMesa = 0, Estado = "Sin mesa", Capacidad = 0 });
            }

            comboMesa.DataSource = _mesas;
            comboMesa.DisplayMember = "NroMesa";
            comboMesa.ValueMember = "Id";
            // Configuramos el evento "Format" para mostrar el estado de la mesa en el combo
            comboMesa.Format -= ComboMesa_Format;
            comboMesa.Format += ComboMesa_Format;

            _clientes = _controlador.ObtenerClientes();
            if (!_clientes.Any())
            {
                _clientes.Add(new ClienteBE { Id = 0, Nombre = "Consumidor Final", Telefono = "-", Email = string.Empty, FechaNacimiento = DateTime.Now });
            }

            comboCliente.DataSource = _clientes;
            comboCliente.DisplayMember = "NombreEmail";
            comboCliente.ValueMember = "Id";

            _itemsMenu = _controlador.ObtenerItemsMenu();
            if (!_itemsMenu.Any())
                _itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados", Precio = 0, TiempoPreparacion = 10, Categoria = "N/A" });

            comboItem.DataSource = _itemsMenu;
            comboItem.DisplayMember = "Nombre";
            comboItem.ValueMember = "Id";
            SeleccionarItemMenu();
        }

        /// <summary>
        /// Evento para formatear la vista de las mesas en el combobox, mostrando el número de mesa y su estado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ComboMesa_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is MesaBE mesa)
            {
                if (mesa.Id == 0)
                {
                    e.Value = "Sin mesa";
                }
                else
                {
                    e.Value = $"Mesa {mesa.NroMesa}";
                }
            }
        }

        /// <summary>
        /// Carga los pedidos activos en DGVPedidos
        /// </summary>
        private void CargarPedidos()
        {
            _pedidos = _controlador.ObtenerActivos();
            DGVPedidos.DataSource = _pedidos.Select(p => new
            {
                p.Id,
                Mesa = p.Mesa == null || p.Mesa.Id == 0 ? "N/A" : $"Mesa {p.Mesa.NroMesa}",
                Cliente = p.Cliente?.Nombre ?? "N/A",
                p.Estado,
                Total = _controlador.CalcularTotal(p).ToString("N2"),
                Fecha = p.FechaHora.ToString("dd/MM/yyyy HH:mm")
            }).ToList();
        }

        /// <summary>
        /// Recarga el gridDetalle con los detalles del pedido que esté en curso y actualiza el total
        /// </summary>
        private void RecargarDetalle()
        {
            DGVDetalle.DataSource = _detalles.Select(d => new
            {
                d.Id,
                Item = d.Item?.Nombre ?? "N/A",
                d.Cantidad,
                Precio = d.Item?.Precio.ToString("N2") ?? "0.00",
                Subtotal = d.PrecioTotal.ToString("N2"),
                Tiempo = d.TiempoEstimadoTotal
            }).ToList();

            lblTotal.Text = $"Total: ${_detalles.Sum(d => d.PrecioTotal):N2}";
        }

        private void LimpiarNuevoPedido()
        {
            _detalles.Clear();
            SeleccionarItemMenu();
            numCantidad.Value = 1;
            RecargarDetalle();
        }

        private void SeleccionarItemMenu()
        {
            if (comboItem.SelectedItem is not ItemMenuBE item)
            {
                txtPrecio.Clear();
                numTiempo.Value = 10;
                return;
            }

            txtPrecio.Text = item.Precio.ToString("N2");
            var tiempo = item.TiempoPreparacion <= 0 ? 10 : item.TiempoPreparacion;
            numTiempo.Value = Math.Max(numTiempo.Minimum, Math.Min(numTiempo.Maximum, tiempo));
        }

        /// <summary>
        /// Clona los detalles del pedido actual para crear un nuevo pedido sin referencias a los objetos originales
        /// </summary>
        /// <returns></returns>
        private List<DetallePedidoBE> ClonarDetalles()
        {
            return _detalles.Select(d => new DetallePedidoBE
            {
                Id = d.Id,
                Cantidad = d.Cantidad,
                PrecioTotal = d.PrecioTotal,
                TiempoEstimadoTotal = d.TiempoEstimadoTotal,
                Item = new ItemMenuBE
                {
                    Id = d.Item.Id,
                    Nombre = d.Item.Nombre,
                    Descripcion = d.Item.Descripcion,
                    Categoria = d.Item.Categoria,
                    Precio = d.Item.Precio,
                    TiempoPreparacion = d.Item.TiempoPreparacion,
                    Descuento = _controlador.ClonarDescuento(d.Item.Descuento)
                }
            }).ToList();
        }

        /// <summary>
        /// Agrega un item al detalle del pedido actual, validando que se haya seleccionado un item y que el precio sea válido
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAgregarItem_Click(object sender, EventArgs e)
        {
            if (comboItem.SelectedItem is not ItemMenuBE itemSeleccionado || itemSeleccionado.Id == 0)
            {
                MsgError("Validacion", "Seleccione un item del menu.");
                return;
            }

            if (!_controlador.TryParseMonto(txtPrecio.Text, out var precio) || precio <= 0)
            {
                MsgError("Validacion", "Precio invalido.");
                return;
            }

            var cantidad = (int)numCantidad.Value;
            var tiempo = (int)numTiempo.Value;
            var item = new ItemMenuBE
            {
                Id = itemSeleccionado.Id,
                Nombre = itemSeleccionado.Nombre,
                Descripcion = itemSeleccionado.Descripcion,
                Categoria = itemSeleccionado.Categoria,
                Precio = (float)precio,
                TiempoPreparacion = tiempo,
                Descuento = _controlador.ClonarDescuento(itemSeleccionado.Descuento)
            };

            _detalles.Add(new DetallePedidoBE
            {
                Id = _detalles.Count + 1,
                Cantidad = cantidad,
                Item = item,
                PrecioTotal = (float)(precio * cantidad),
                TiempoEstimadoTotal = tiempo * cantidad
            });

            SeleccionarItemMenu();
            numCantidad.Value = 1;
            RecargarDetalle();
        }

        private void BtnQuitarItem_Click(object sender, EventArgs e)
        {
            if (DGVDetalle.CurrentRow == null) return;

            // Obtengo el Id del detalle seleccionado y lo elimino de la lista de detalles
            var id = Convert.ToInt32(DGVDetalle.CurrentRow.Cells["Id"].Value);
            _detalles.RemoveAll(d => d.Id == id);

            // Reordeno los Ids de los detalles para que sean consecutivos
            for (var i = 0; i < _detalles.Count; i++)
            {
                _detalles[i].Id = i + 1;
            }

            RecargarDetalle();
        }

        private void BtnCrearPedido_Click(object sender, EventArgs e)
        {
            if (!_detalles.Any())
            {
                MsgError("Validacion", "Agregue al menos un item.");
                return;
            }

            try
            {
                var pedido = new PedidoBE
                {
                    Id = 0,
                    Mesa = comboMesa.SelectedItem as MesaBE,
                    Cliente = comboCliente.SelectedItem as ClienteBE,
                    Mozo = CtrlSesionUsuario.UsuarioActual,
                    Detalles = ClonarDetalles()
                };

                _controlador.CrearPedido(pedido);
                MsgInfo("Exito", $"Pedido Nro {pedido.Id} creado.");
                LimpiarNuevoPedido();
                CargarCombos();
                CargarPedidos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnCompletar_Click(object sender, EventArgs e)
        {
            if (_pedidoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un pedido.");
                return;
            }

            try
            {
                _controlador.Entregar(_pedidoSeleccionado.Id);
                MsgInfo("Exito", "Pedido entregado al cliente.");
                CargarCombos();
                CargarPedidos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (_pedidoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un pedido.");
                return;
            }

            try
            {
                _controlador.Cancelar(_pedidoSeleccionado.Id);
                MsgInfo("Exito", "Pedido cancelado.");
                CargarCombos();
                CargarPedidos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarNuevoPedido();
        }

        private void GridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVPedidos.CurrentRow == null || DGVPedidos.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(DGVPedidos.CurrentRow.Cells["Id"].Value);
            _pedidoSeleccionado = _pedidos.FirstOrDefault(p => p.Id == id);
            if (_pedidoSeleccionado == null)
            {
                lblPedidoSeleccionado.Text = "Pedido seleccionado: ninguno";
            } else
            {
                lblPedidoSeleccionado.Text = $"Pedido seleccionado: Nro {_pedidoSeleccionado.Id} - {_pedidoSeleccionado.Estado}";
            }
            btnCompletar.Enabled = _pedidoSeleccionado != null && PedidoBLL.EsFinalizado(_pedidoSeleccionado.Estado);
            btnCancelar.Enabled = _pedidoSeleccionado != null;
        }

        private void ComboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarItemMenu();
        }
    }
}

