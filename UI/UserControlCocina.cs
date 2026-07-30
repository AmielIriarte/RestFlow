using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;
using CTRL_UI;

namespace UI
{
    public partial class UserControlCocina : RestFlowUserControl
    {
        private readonly CtrlPedidos _controlador;
        private List<PedidoBE> _pedidos = new List<PedidoBE>();
        private PedidoBE _pedidoSeleccionado;

        public UserControlCocina()
        {
            InitializeComponent();

            // Uso el CtrlPedidos para manejar la lógica relacionada con los pedidos disponibles
            _controlador = new CtrlPedidos();
            CargarPedidos();
        }

        private void CargarPedidos()
        {
            _pedidos = _controlador.ObtenerPedidosEnCocina();
            DGVPedidos.DataSource = _pedidos.Select(p => new
            {
                p.Id,
                Mesa = p.Mesa == null || p.Mesa.Id == 0 ? "N/A" : $"Mesa {p.Mesa.NroMesa}",
                p.Estado,
                Items = p.Detalles?.Sum(d => d.Cantidad) ?? 0,
                Tiempo = p.Detalles?.Sum(d => d.TiempoEstimadoTotal) ?? 0,
                Fecha = p.FechaHora.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            DGVPedidos.Columns["Tiempo"].HeaderText = "Tiempo Total Min.";

            // Si no hay pedidos, limpio el detalle
            if (!DGVPedidos.Rows.Cast<DataGridViewRow>().Any())
                LimpiarDetalle();
        }

        private void LimpiarDetalle()
        {
            _pedidoSeleccionado = null;
            lblPedido.Text = "Detalle de pedido seleccionado: ninguno";
            DGVDetalle.DataSource = new List<object>();
            btnPreparacion.Enabled = false;
            btnListo.Enabled = false;
        }

        private void BtnPreparacion_Click(object sender, EventArgs e)
        {
            if (_pedidoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un pedido.");
                return;
            }

            try
            {
                _controlador.CambiarEstado(_pedidoSeleccionado.Id, PedidoBE.EstadoEnPreparacion);
                CargarPedidos();
                MsgInfo("Exito", $"Pedido actualizado a {PedidoBE.EstadoEnPreparacion}.");
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnListo_Click(object sender, EventArgs e)
        {
            if (_pedidoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un pedido.");
                return;
            }

            try
            {
                _controlador.Finalizar(_pedidoSeleccionado.Id);
                LimpiarDetalle();
                CargarPedidos();
                MsgInfo("Exito", "Pedido finalizado y stock actualizado.");
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void GridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVPedidos.CurrentRow == null || DGVPedidos.CurrentRow.IsNewRow)
                return;

            // Obtengo el pedido seleccionado según en el Id de la fila seleccionada
            var id = Convert.ToInt32(DGVPedidos.CurrentRow.Cells["Id"].Value);
            _pedidoSeleccionado = _pedidos.FirstOrDefault(p => p.Id == id);

            // Habilito o deshabilito los botones según el estado del pedido
            btnPreparacion.Enabled = _pedidoSeleccionado?.Estado == PedidoBE.EstadoPendiente;
            btnListo.Enabled = _pedidoSeleccionado?.Estado == PedidoBE.EstadoEnPreparacion;

            // Limpio el detalle si no hay pedido
            if (_pedidoSeleccionado == null)
            {
                LimpiarDetalle();
                return;
            }

            // Muestro el detalle del pedido seleccionado en el DGV y lblPedido
            lblPedido.Text = $"Detalle de pedido seleccionado: {_pedidoSeleccionado.Id} - {_pedidoSeleccionado.Estado}";
            DGVDetalle.DataSource = (_pedidoSeleccionado.Detalles ?? new List<DetallePedidoBE>())
                .Select(d => new
                {
                    Item = d.Item?.Nombre ?? "N/A",
                    d.Cantidad,
                    Tiempo = d.TiempoEstimadoTotal
                })
                .ToList();

            DGVDetalle.Columns["Tiempo"].HeaderText = "Tiempo Min.";
        }
    }
}

