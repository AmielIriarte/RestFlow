using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlOrdenesCompra : RestFlowUserControl
    {
        public UserControlOrdenesCompra()
        {
            InitializeComponent();
        }

        private readonly CtrlOrdenesCompra _controlador;

        private List<OrdenCompraBE> _ordenes = new List<OrdenCompraBE>();
        private List<ProveedorBE> _proveedores = new List<ProveedorBE>();
        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private readonly List<DetalleOrdenCompraBE> _detalles = new List<DetalleOrdenCompraBE>();
        private OrdenCompraBE _ordenSeleccionada;

        public UserControlOrdenesCompra(UsuarioBE usuario)
        {
            _controlador = new CtrlOrdenesCompra(usuario);

            InitializeComponent();
            AjustarLayoutResponsive();
            ConfigurarGrids();
            CargarCombos();
            CargarOrdenes();
            RefrescarDetalleNuevo();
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
            if (EnModoDisenio || gridDetalle == null || gridOrdenes == null || gridDetalleOrden == null)
                return;

            SuspendLayout();

            var anchoDisponible = Math.Max(960, Width);
            gridDetalle.Width = Math.Max(710, anchoDisponible - gridDetalle.Left - 40);

            var anchoDetalleOrden = Math.Max(360, (anchoDisponible - 80) / 3);
            gridOrdenes.Width = Math.Max(620, anchoDisponible - anchoDetalleOrden - 80);
            gridDetalleOrden.Left = gridOrdenes.Right + 20;
            gridDetalleOrden.Width = Math.Max(320, anchoDisponible - gridDetalleOrden.Left - 40);

            var altoInferior = Math.Max(220, Height - gridOrdenes.Top - 36);
            gridOrdenes.Height = altoInferior;
            gridDetalleOrden.Height = altoInferior;

            lblOrdenSeleccionada.Left = gridDetalleOrden.Left;
            lblTotal.Left = Math.Max(560, gridDetalle.Right - lblTotal.Width - 40);

            ResumeLayout(false);
        }

        private void ConfigurarGrids()
        {
            gridOrdenes.AutoGenerateColumns = false;
            gridOrdenes.Columns.Clear();
            gridOrdenes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOrdenId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridOrdenes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProveedor", HeaderText = "Proveedor", DataPropertyName = "Proveedor", Width = 180 });
            gridOrdenes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 110 });
            gridOrdenes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total", DataPropertyName = "Total", Width = 100 });
            gridOrdenes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 140 });

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetalleId", HeaderText = "Id", DataPropertyName = "Id", Width = 45 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInsumo", HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 180 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cant.", DataPropertyName = "Cantidad", Width = 70 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrecio", HeaderText = "P. Unit.", DataPropertyName = "Precio", Width = 90 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubtotal", HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 100 });

            gridDetalleOrden.AutoGenerateColumns = false;
            gridDetalleOrden.Columns.Clear();
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 180 });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cant.", DataPropertyName = "Cantidad", Width = 70 });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 100 });
        }

        private void CargarCombos()
        {
            _proveedores = _controlador.ObtenerProveedores();
            comboProveedor.DataSource = _proveedores;
            comboProveedor.DisplayMember = "Nombre";
            comboProveedor.ValueMember = "Id";

            _insumos = _controlador.ObtenerInsumos();
            comboInsumo.DataSource = _insumos;
            comboInsumo.DisplayMember = "Nombre";
            comboInsumo.ValueMember = "Id";

            if (comboInsumo.Items.Count > 0)
                SeleccionarInsumo();
        }

        private void CargarOrdenes()
        {
            _ordenes = _controlador.ObtenerTodos();
            gridOrdenes.DataSource = _ordenes.Select(o => new
            {
                o.Id,
                Proveedor = o.Proveedor?.Nombre ?? "N/A",
                Estado = o.EstadoDescripcion,
                Total = CalcularTotal(o).ToString("N2"),
                Fecha = o.Fecha.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            if (gridOrdenes.Rows.Count == 0)
                LimpiarDetalleOrden();
        }

        private void SeleccionarInsumo()
        {
            if (comboInsumo.SelectedItem is InsumoBE insumo)
                txtPrecioUnitario.Text = insumo.PrecioUnitario.ToString("N2");
        }

        private void AgregarDetalle()
        {
            if (comboInsumo.SelectedItem is not InsumoBE insumo)
            {
                MsgError("Validación", "Seleccione un insumo.");
                return;
            }

            if (!TryParseMonto(txtPrecioUnitario.Text, out var precio) || precio <= 0)
            {
                MsgError("Validación", "Precio inválido.");
                return;
            }

            var cantidad = (int)numCantidad.Value;
            _detalles.Add(new DetalleOrdenCompraBE
            {
                Id = _detalles.Count + 1,
                Cantidad = cantidad,
                Insumo = insumo,
                PrecioTotal = (float)(precio * cantidad)
            });

            RefrescarDetalleNuevo();
        }

        private void QuitarDetalle()
        {
            if (gridDetalle.CurrentRow == null || gridDetalle.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridDetalle.CurrentRow.Cells["colDetalleId"].Value);
            _detalles.RemoveAll(d => d.Id == id);
            ReordenarDetalles();
            RefrescarDetalleNuevo();
        }

        private void CrearOrden()
        {
            if (comboProveedor.SelectedItem is not ProveedorBE proveedor)
            {
                MsgError("Validación", "Seleccione un proveedor.");
                return;
            }

            try
            {
                var orden = new OrdenCompraBE
                {
                    Fecha = DateTime.Now,
                    Proveedor = proveedor,
                    Detalles = ClonarDetalles()
                };

                _controlador.Crear(orden);
                MsgInfo("Éxito", $"Orden de compra Nro {orden.Id} creada.");
                LimpiarNuevaOrden();
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void RecibirOrden()
        {
            if (_ordenSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una orden.");
                return;
            }

            try
            {
                _controlador.Recibir(_ordenSeleccionada.Id);
                MsgInfo("Éxito", "Orden recibida y stock actualizado.");
                CargarCombos();
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void CancelarOrden()
        {
            if (_ordenSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una orden.");
                return;
            }

            try
            {
                _controlador.Cancelar(_ordenSeleccionada.Id);
                MsgInfo("Éxito", "Orden cancelada.");
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void SeleccionarOrden()
        {
            if (gridOrdenes.CurrentRow == null || gridOrdenes.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridOrdenes.CurrentRow.Cells["colOrdenId"].Value);
            _ordenSeleccionada = _ordenes.FirstOrDefault(o => o.Id == id);
            CargarDetalleOrden();
        }

        private void CargarDetalleOrden()
        {
            if (_ordenSeleccionada == null)
            {
                LimpiarDetalleOrden();
                return;
            }

            lblOrdenSeleccionada.Text = $"Orden seleccionada: {_ordenSeleccionada.Id} - {_ordenSeleccionada.EstadoDescripcion}";
            gridDetalleOrden.DataSource = (_ordenSeleccionada.Detalles ?? new List<DetalleOrdenCompraBE>())
                .Select(d => new
                {
                    Insumo = d.Insumo?.Nombre ?? "N/A",
                    d.Cantidad,
                    Subtotal = d.PrecioTotal.ToString("N2")
                })
                .ToList();
        }

        private void RefrescarDetalleNuevo()
        {
            gridDetalle.DataSource = _detalles.Select(d =>
            {
                var precioUnitario = d.Cantidad == 0 ? 0 : d.PrecioTotal / d.Cantidad;
                return new
                {
                    d.Id,
                    Insumo = d.Insumo?.Nombre ?? "N/A",
                    d.Cantidad,
                    Precio = precioUnitario.ToString("N2"),
                    Subtotal = d.PrecioTotal.ToString("N2")
                };
            }).ToList();

            lblTotal.Text = $"Total: ${_detalles.Sum(d => d.PrecioTotal):N2}";
        }

        private void LimpiarNuevaOrden()
        {
            _detalles.Clear();
            numCantidad.Value = 1;
            if (comboInsumo.Items.Count > 0)
                comboInsumo.SelectedIndex = 0;
            RefrescarDetalleNuevo();
        }

        private void LimpiarDetalleOrden()
        {
            _ordenSeleccionada = null;
            lblOrdenSeleccionada.Text = "Orden seleccionada: ninguna";
            gridDetalleOrden.DataSource = new List<object>();
        }

        private void ReordenarDetalles()
        {
            for (var i = 0; i < _detalles.Count; i++)
                _detalles[i].Id = i + 1;
        }

        private List<DetalleOrdenCompraBE> ClonarDetalles()
        {
            return _detalles.Select(d => new DetalleOrdenCompraBE
            {
                Id = d.Id,
                Cantidad = d.Cantidad,
                PrecioTotal = d.PrecioTotal,
                Insumo = d.Insumo
            }).ToList();
        }

        private decimal CalcularTotal(OrdenCompraBE orden)
        {
            return (decimal)(orden.Detalles?.Sum(d => d.PrecioTotal) ?? 0);
        }

        private bool TryParseMonto(string texto, out decimal monto)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
        }

        private void BtnAgregarDetalle_Click(object sender, EventArgs e) => AgregarDetalle();
        private void BtnQuitarDetalle_Click(object sender, EventArgs e) => QuitarDetalle();
        private void BtnCrearOrden_Click(object sender, EventArgs e) => CrearOrden();
        private void BtnRecibir_Click(object sender, EventArgs e) => RecibirOrden();
        private void BtnCancelarOrden_Click(object sender, EventArgs e) => CancelarOrden();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarNuevaOrden();
        private void ComboInsumo_SelectedIndexChanged(object sender, EventArgs e) => SeleccionarInsumo();
        private void GridOrdenes_SelectionChanged(object sender, EventArgs e) => SeleccionarOrden();
    }
}
