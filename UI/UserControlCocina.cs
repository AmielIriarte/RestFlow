using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlCocina : RestFlowUserControl
    {
        private readonly CtrlPedidos _controlador;
        private List<PedidoBE> _pedidos = new List<PedidoBE>();
        private PedidoBE _pedidoSeleccionado;

        public UserControlCocina(UsuarioBE usuario)
        {
            _controlador = new CtrlPedidos(usuario);

            InitializeComponent();
            btnListo.Text = "Finalizar pedido";
            ConfigurarGrids();
            AjustarLayoutResponsive();
            CargarPedidos();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AjustarLayoutResponsive();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || gridPedidos == null || gridDetalle == null)
                return;

            var ancho = Math.Max(500, Width - 40);
            var altoPedidos = Math.Max(220, (Height - 200) * 45 / 100);

            gridPedidos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridPedidos.SetBounds(20, 120, ancho, altoPedidos);
            lblPedido.SetBounds(20, gridPedidos.Bottom + 14, ancho, lblPedido.Height);
            gridDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridDetalle.SetBounds(20, lblPedido.Bottom + 10, ancho, Math.Max(160, Height - lblPedido.Bottom - 30));
        }

        private void ConfigurarGrids()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMesa", HeaderText = "Mesa", DataPropertyName = "Mesa", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 120 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItems", HeaderText = "Items", DataPropertyName = "Items", Width = 70 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTiempo", HeaderText = "Min.", DataPropertyName = "Tiempo", Width = 70 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 140 });

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItem", HeaderText = "Item", DataPropertyName = "Item", Width = 240 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cant.", DataPropertyName = "Cantidad", Width = 70 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTiempoDetalle", HeaderText = "Min.", DataPropertyName = "Tiempo", Width = 70 });
        }

        private void CargarPedidos()
        {
            _pedidos = _controlador.ObtenerActivos()
                .Where(p => p.Estado == PedidoBE.EstadoPendiente
                    || p.Estado == PedidoBE.EstadoEnPreparacion
                    || PedidoBE.EsFinalizado(p.Estado))
                .OrderBy(p => p.FechaHora)
                .ToList();

            gridPedidos.DataSource = _pedidos.Select(p => new
            {
                p.Id,
                Mesa = p.Mesa == null || p.Mesa.Id == 0 ? "N/A" : $"Mesa {p.Mesa.NroMesa}",
                p.Estado,
                Items = p.Detalles?.Sum(d => d.Cantidad) ?? 0,
                Tiempo = p.Detalles?.Sum(d => d.TiempoEstimadoTotal) ?? 0,
                Fecha = p.FechaHora.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            if (!gridPedidos.Rows.Cast<DataGridViewRow>().Any())
                LimpiarDetalle();
        }

        private void SeleccionarPedido()
        {
            if (gridPedidos.CurrentRow == null || gridPedidos.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridPedidos.CurrentRow.Cells["colId"].Value);
            _pedidoSeleccionado = _pedidos.FirstOrDefault(p => p.Id == id);
            btnPreparacion.Enabled = _pedidoSeleccionado?.Estado == PedidoBE.EstadoPendiente;
            btnListo.Enabled = _pedidoSeleccionado?.Estado == PedidoBE.EstadoEnPreparacion;
            CargarDetalle();
        }

        private void CargarDetalle()
        {
            if (_pedidoSeleccionado == null)
            {
                LimpiarDetalle();
                return;
            }

            lblPedido.Text = $"Pedido Nro {_pedidoSeleccionado.Id} - {_pedidoSeleccionado.Estado}";
            gridDetalle.DataSource = (_pedidoSeleccionado.Detalles ?? new List<DetallePedidoBE>())
                .Select(d => new
                {
                    Item = d.Item?.Nombre ?? "N/A",
                    d.Cantidad,
                    Tiempo = d.TiempoEstimadoTotal
                })
                .ToList();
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
                CargarPedidos();
                MsgInfo("Exito", $"Pedido actualizado a {estado}.");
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

        private void LimpiarDetalle()
        {
            _pedidoSeleccionado = null;
            lblPedido.Text = "Pedido seleccionado: ninguno";
            gridDetalle.DataSource = new List<object>();
            btnPreparacion.Enabled = false;
            btnListo.Enabled = false;
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarPedidos();
        }

        private void BtnPreparacion_Click(object sender, EventArgs e)
        {
            CambiarEstado(PedidoBE.EstadoEnPreparacion);
        }

        private void BtnListo_Click(object sender, EventArgs e)
        {
            CompletarPedido();
        }

        private void GridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarPedido();
        }
    }
}

