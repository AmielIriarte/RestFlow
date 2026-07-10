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
            gridDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridDetalle.Width = Math.Max(710, anchoDisponible - gridDetalle.Left - 20);
            gridDetalle.Height = 180;

            var filaAccionesY = gridDetalle.Bottom + 12;
            btnCrearOrden.Top = filaAccionesY;
            btnEnviar.Top = filaAccionesY;
            btnRecibir.Top = filaAccionesY;
            btnGenerarPdf.Top = filaAccionesY;
            btnCancelarOrden.Top = filaAccionesY;
            btnLimpiar.Top = filaAccionesY;

            const int margen = 20;
            const int separacion = 20;
            var anchoMitad = Math.Max(420, (anchoDisponible - (margen * 2) - separacion) / 2);
            var inicioGrillasInferiores = btnCrearOrden.Bottom + 18;
            gridOrdenes.Left = margen;
            gridOrdenes.Top = inicioGrillasInferiores;
            gridOrdenes.Width = anchoMitad;
            gridDetalleOrden.Left = gridOrdenes.Right + 20;
            gridDetalleOrden.Top = inicioGrillasInferiores;
            gridDetalleOrden.Width = anchoMitad;

            var altoInferior = Math.Max(220, Height - gridOrdenes.Top - 36);
            gridOrdenes.Height = altoInferior;
            gridDetalleOrden.Height = altoInferior;

            lblOrdenSeleccionada.Left = gridDetalleOrden.Left;
            lblOrdenSeleccionada.Top = filaAccionesY + 8;
            lblTotal.Left = Math.Max(560, gridDetalle.Right - lblTotal.Width - 40);
            lblTotal.Top = filaAccionesY + 8;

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
            gridDetalleOrden.ReadOnly = false;
            gridDetalleOrden.Tag = "Editable";
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRecepcionId", DataPropertyName = "Id", Visible = false });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 180, ReadOnly = true });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Solicitado", DataPropertyName = "Cantidad", Width = 85, ReadOnly = true });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidadRecibida", HeaderText = "Recibido", DataPropertyName = "CantidadRecibida", Width = 85, ReadOnly = false });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "CantidadPendiente", Width = 85, ReadOnly = true });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 100, ReadOnly = true });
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

        private void AgregarBajoStock()
        {
            var existentes = new HashSet<int>(_detalles.Where(d => d.Insumo != null).Select(d => d.Insumo.Id));
            var agregados = 0;
            foreach (var insumo in _controlador.ObtenerInsumosBajoStock().Where(i => !existentes.Contains(i.Id)))
            {
                if (insumo.PrecioUnitario <= 0)
                    continue;

                var cantidad = Math.Min(100, Math.Max(1, insumo.StockMinimo * 2 - insumo.StockActual));
                _detalles.Add(new DetalleOrdenCompraBE
                {
                    Id = _detalles.Count + 1,
                    Cantidad = cantidad,
                    Insumo = insumo,
                    PrecioTotal = insumo.PrecioUnitario * cantidad
                });
                agregados++;
            }

            RefrescarDetalleNuevo();
            if (agregados == 0)
                MsgInfo("Stock", "No hay nuevos insumos bajo stock para agregar.");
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
                gridDetalleOrden.EndEdit();
                var cantidades = gridDetalleOrden.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .ToDictionary(
                        r => Convert.ToInt32(r.Cells["colRecepcionId"].Value),
                        r => Convert.ToInt32(r.Cells["colCantidadRecibida"].Value));

                _controlador.Recibir(_ordenSeleccionada.Id, cantidades);
                MsgInfo("Éxito", "Recepción registrada y stock actualizado.");
                CargarCombos();
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void EnviarOrden()
        {
            if (_ordenSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una orden.");
                return;
            }

            try
            {
                var resultado = _controlador.Enviar(_ordenSeleccionada.Id);
                CargarOrdenes();
                if (resultado.Enviada)
                    MsgInfo("Orden enviada", resultado.Mensaje);
                else
                    MsgWarning("Orden emitida", $"La orden quedó como enviada, pero el correo no pudo entregarse.\n{resultado.Mensaje}");
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void GenerarPdfOrden()
        {
            if (_ordenSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una orden.");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar orden de compra PDF";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"OC-{_ordenSeleccionada.Id:000000}.pdf";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    _controlador.GenerarPdf(_ordenSeleccionada.Id, dialog.FileName);
                    MsgInfo("PDF", "Orden de compra generada correctamente.");
                }
                catch (Exception ex)
                {
                    MsgError("Error", ex.Message);
                }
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
            btnEnviar.Enabled = _ordenSeleccionada?.Estado == OrdenCompraBE.EstadoPendiente;
            btnRecibir.Enabled = _ordenSeleccionada?.Estado == OrdenCompraBE.EstadoEnviada;
            btnCancelarOrden.Enabled = _ordenSeleccionada != null
                && _ordenSeleccionada.Estado != OrdenCompraBE.EstadoRecibida
                && (_ordenSeleccionada.Detalles?.All(d => d.CantidadRecibida == 0) ?? true);
            btnGenerarPdf.Enabled = _ordenSeleccionada != null;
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
                .Select(d => new DetalleRecepcionVista
                {
                    Id = d.Id,
                    Insumo = d.Insumo?.Nombre ?? "N/A",
                    Cantidad = d.Cantidad,
                    CantidadRecibida = d.CantidadRecibida,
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
            btnEnviar.Enabled = false;
            btnRecibir.Enabled = false;
            btnCancelarOrden.Enabled = false;
            btnGenerarPdf.Enabled = false;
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
        private void BtnAgregarBajoStock_Click(object sender, EventArgs e) => AgregarBajoStock();
        private void BtnCrearOrden_Click(object sender, EventArgs e) => CrearOrden();
        private void BtnEnviar_Click(object sender, EventArgs e) => EnviarOrden();
        private void BtnRecibir_Click(object sender, EventArgs e) => RecibirOrden();
        private void BtnGenerarPdf_Click(object sender, EventArgs e) => GenerarPdfOrden();
        private void BtnCancelarOrden_Click(object sender, EventArgs e) => CancelarOrden();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarNuevaOrden();
        private void ComboInsumo_SelectedIndexChanged(object sender, EventArgs e) => SeleccionarInsumo();
        private void GridOrdenes_SelectionChanged(object sender, EventArgs e) => SeleccionarOrden();

        private class DetalleRecepcionVista
        {
            public int Id { get; set; }
            public string Insumo { get; set; }
            public int Cantidad { get; set; }
            public int CantidadRecibida { get; set; }
            public int CantidadPendiente
            {
                get
                {
                    return Cantidad - CantidadRecibida;
                }
            }
            public string Subtotal { get; set; }
        }
    }
}
