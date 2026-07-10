using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlPedidos : RestFlowUserControl
    {
        private readonly UsuarioBE _usuario;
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
            ConfigurarVista();
        }

        public UserControlPedidos(UsuarioBE usuario)
        {
            _usuario = usuario;
            _controlador = new CtrlPedidos(usuario);

            InitializeComponent();
            ConfigurarVista();
            CargarCombos();
            CargarPedidos();
            RefrescarDetalle();
        }

        private void ConfigurarVista()
        {
            btnCompletar.Text = "Entregar pedido";
            ConfigurarGrids();
        }

        private void ConfigurarGrids()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPedidoId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMesa", HeaderText = "Mesa", DataPropertyName = "Mesa", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCliente", HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 160 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 120 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total", DataPropertyName = "Total", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 140 });

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetalleId", HeaderText = "Id", DataPropertyName = "Id", Width = 45 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItem", HeaderText = "Item", DataPropertyName = "Item", Width = 180 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cant.", DataPropertyName = "Cantidad", Width = 60 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrecio", HeaderText = "Precio", DataPropertyName = "Precio", Width = 80 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubtotal", HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 90 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTiempo", HeaderText = "Min.", DataPropertyName = "Tiempo", Width = 60 });
        }

        private void CargarCombos()
        {
            _mesas = _controlador.ObtenerMesas();
            if (!_mesas.Any())
                _mesas.Add(new MesaBE { Id = 0, NroMesa = 0, Estado = "Sin mesa", Capacidad = 0 });

            comboMesa.DataSource = _mesas;
            comboMesa.DisplayMember = "NroMesa";
            comboMesa.ValueMember = "Id";
            comboMesa.Format -= ComboMesa_Format;
            comboMesa.Format += ComboMesa_Format;

            _clientes = _controlador.ObtenerClientes();
            if (!_clientes.Any())
                _clientes.Add(new ClienteBE { Id = 0, Nombre = "Consumidor Final", Telefono = "-", Email = string.Empty, FechaNacimiento = DateTime.Now });

            comboCliente.DataSource = _clientes;
            comboCliente.DisplayMember = "Nombre";
            comboCliente.ValueMember = "Id";

            _itemsMenu = _controlador.ObtenerItemsMenu();
            if (!_itemsMenu.Any())
                _itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados", Precio = 0, TiempoPreparacion = 10, Tipo = "N/A" });

            comboItem.DataSource = _itemsMenu;
            comboItem.DisplayMember = "Nombre";
            comboItem.ValueMember = "Id";
            SeleccionarItemMenu();
        }

        private void ComboMesa_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is MesaBE mesa)
                e.Value = mesa.Id == 0 ? "Sin mesa" : $"Mesa {mesa.NroMesa} ({mesa.Estado})";
        }

        private void CargarPedidos()
        {
            _pedidos = _controlador.ObtenerActivos();
            gridPedidos.DataSource = _pedidos.Select(p => new
            {
                p.Id,
                Mesa = p.Mesa == null || p.Mesa.Id == 0 ? "N/A" : $"Mesa {p.Mesa.NroMesa}",
                Cliente = p.Cliente?.Nombre ?? "N/A",
                p.Estado,
                Total = CalcularTotalLocal(p).ToString("N2"),
                Fecha = p.FechaHora.ToString("dd/MM/yyyy HH:mm")
            }).ToList();
        }

        private void AgregarItem()
        {
            if (comboItem.SelectedItem is not ItemMenuBE itemSeleccionado || itemSeleccionado.Id == 0)
            {
                MsgError("Validacion", "Seleccione un item del menu.");
                return;
            }

            if (!TryParseMonto(txtPrecio.Text, out var precio) || precio <= 0)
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
                Tipo = itemSeleccionado.Tipo,
                Precio = (float)precio,
                TiempoPreparacion = tiempo,
                Descuento = ClonarDescuento(itemSeleccionado.Descuento)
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
            RefrescarDetalle();
        }

        private void QuitarItem()
        {
            if (gridDetalle.CurrentRow == null)
                return;

            var id = Convert.ToInt32(gridDetalle.CurrentRow.Cells["colDetalleId"].Value);
            _detalles.RemoveAll(d => d.Id == id);
            ReordenarDetalles();
            RefrescarDetalle();
        }

        private void CrearPedido()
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
                    Mozo = CrearMozoDesdeUsuario(),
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

        private void CambiarEstado(string estado)
        {
            if (_pedidoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un pedido.");
                return;
            }

            try
            {
                _controlador.CambiarEstado(_pedidoSeleccionado.Id, estado);
                MsgInfo("Exito", $"Pedido actualizado a {estado}.");
                CargarPedidos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void CompletarPedido()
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

        private void CancelarPedido()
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

        private void SeleccionarPedido()
        {
            if (gridPedidos.CurrentRow == null || gridPedidos.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridPedidos.CurrentRow.Cells["colPedidoId"].Value);
            _pedidoSeleccionado = _pedidos.FirstOrDefault(p => p.Id == id);
            lblPedidoSeleccionado.Text = _pedidoSeleccionado == null
                ? "Pedido seleccionado: ninguno"
                : $"Pedido seleccionado: Nro {_pedidoSeleccionado.Id} - {_pedidoSeleccionado.Estado}";
            btnCompletar.Enabled = _pedidoSeleccionado != null && PedidoBE.EsFinalizado(_pedidoSeleccionado.Estado);
            btnCancelar.Enabled = _pedidoSeleccionado != null;
        }

        private void RefrescarDetalle()
        {
            gridDetalle.DataSource = _detalles.Select(d => new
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
            RefrescarDetalle();
        }

        private void ReordenarDetalles()
        {
            for (var i = 0; i < _detalles.Count; i++)
                _detalles[i].Id = i + 1;
        }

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
                    Tipo = d.Item.Tipo,
                    Precio = d.Item.Precio,
                    TiempoPreparacion = d.Item.TiempoPreparacion,
                    Descuento = ClonarDescuento(d.Item.Descuento)
                }
            }).ToList();
        }

        private static DescuentoBE ClonarDescuento(DescuentoBE descuento)
        {
            if (descuento == null)
                return null;

            return new DescuentoBE
            {
                Id = descuento.Id,
                Condicion = descuento.Condicion,
                Valor = descuento.Valor,
                FechaDesde = descuento.FechaDesde,
                FechaHasta = descuento.FechaHasta
            };
        }

        private MozoBE CrearMozoDesdeUsuario()
        {
            return new MozoBE(_usuario.Id, _usuario.Nombre, _usuario.Telefono, _usuario.Clave);
        }

        private decimal CalcularTotalLocal(PedidoBE pedido)
        {
            return (decimal)(pedido.Detalles?.Sum(d => d.PrecioTotal) ?? 0);
        }

        private bool TryParseMonto(string texto, out decimal monto)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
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

        private void BtnAgregarItem_Click(object sender, EventArgs e)
        {
            AgregarItem();
        }

        private void BtnQuitarItem_Click(object sender, EventArgs e)
        {
            QuitarItem();
        }

        private void BtnCrearPedido_Click(object sender, EventArgs e)
        {
            CrearPedido();
        }

        private void BtnCompletar_Click(object sender, EventArgs e)
        {
            CompletarPedido();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            CancelarPedido();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarNuevoPedido();
        }

        private void GridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarPedido();
        }

        private void ComboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarItemMenu();
        }
    }
}

