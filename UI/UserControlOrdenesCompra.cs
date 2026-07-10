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
        private readonly List<DetalleRecepcionVista> _detallesRecepcion = new List<DetalleRecepcionVista>();
        private OrdenCompraBE _ordenSeleccionada;
        private DetalleRecepcionVista _detalleRecepcionSeleccionado;

        public UserControlOrdenesCompra(UsuarioBE usuario)
        {
            _controlador = new CtrlOrdenesCompra(usuario);

            InitializeComponent();
            AjustarLayoutResponsive();
            ConfigurarGrids();
            CargarCombos();
            CargarOrdenes();
            RefrescarDetalleNuevo();
            LimpiarDetalleOrden();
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
            gridOrdenes.Left = margen;
            gridOrdenes.Width = anchoMitad;
            gridDetalleOrden.Left = gridOrdenes.Right + separacion;
            gridDetalleOrden.Width = anchoMitad;

            var filaIndicadoresY = filaAccionesY + 44;
            var bloqueRecepcionX = gridDetalleOrden.Left;

            lblOrdenSeleccionada.MaximumSize = new System.Drawing.Size(Math.Max(240, anchoMitad - 12), 0);
            lblOrdenSeleccionada.Left = bloqueRecepcionX;
            lblOrdenSeleccionada.Top = filaIndicadoresY;

            lblDetalleRecepcion.MaximumSize = new System.Drawing.Size(Math.Max(240, anchoMitad - 12), 0);
            lblDetalleRecepcion.Left = bloqueRecepcionX;
            lblDetalleRecepcion.Top = lblOrdenSeleccionada.Bottom + 4;

            lblCantidadRecibidaRecepcion.Left = bloqueRecepcionX;
            lblCantidadRecibidaRecepcion.Top = lblDetalleRecepcion.Bottom + 10;
            txtCantidadRecibidaRecepcion.Left = lblCantidadRecibidaRecepcion.Right + 10;
            txtCantidadRecibidaRecepcion.Top = lblCantidadRecibidaRecepcion.Top - 2;
            btnAplicarRecepcion.Left = txtCantidadRecibidaRecepcion.Right + 12;
            btnAplicarRecepcion.Top = txtCantidadRecibidaRecepcion.Top - 8;

            lblTotal.Left = bloqueRecepcionX;
            lblTotal.Top = Math.Max(btnAplicarRecepcion.Bottom, txtCantidadRecibidaRecepcion.Bottom) + 10;

            var inicioGrillasInferiores = Math.Max(gridDetalle.Bottom + 66, lblTotal.Bottom) + 12;
            gridOrdenes.Top = inicioGrillasInferiores;
            gridDetalleOrden.Top = inicioGrillasInferiores;

            var altoInferior = Math.Max(220, Height - gridOrdenes.Top - 36);
            gridOrdenes.Height = altoInferior;
            gridDetalleOrden.Height = altoInferior;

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
            gridOrdenes.MultiSelect = false;
            gridOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetalleId", HeaderText = "Id", DataPropertyName = "Id", Width = 45 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInsumo", HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 180 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 85 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrecio", HeaderText = "Precio Unitario", DataPropertyName = "Precio", Width = 120 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubtotal", HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 100 });

            gridDetalleOrden.AutoGenerateColumns = false;
            gridDetalleOrden.Columns.Clear();
            gridDetalleOrden.ReadOnly = true;
            gridDetalleOrden.MultiSelect = false;
            gridDetalleOrden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRecepcionId", DataPropertyName = "Id", Visible = false });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 180, ReadOnly = true });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Solicitado", DataPropertyName = "Cantidad", Width = 85, ReadOnly = true });
            gridDetalleOrden.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidadRecibida", HeaderText = "Recibido", DataPropertyName = "CantidadRecibida", Width = 85, ReadOnly = true });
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
                MsgError("Validacion", "Seleccione un insumo.");
                return;
            }

            if (!TryParseMonto(txtPrecioUnitario.Text, out var precio) || precio <= 0)
            {
                MsgError("Validacion", "Precio invalido.");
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
                MsgError("Validacion", "Seleccione un proveedor.");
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
                MsgInfo("Exito", $"Órden de compra Nro {orden.Id} creada.");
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
                MsgError("Seleccion", "Seleccione una órden de compra.");
                return;
            }

            try
            {
                if (!AplicarCantidadRecibidaSeleccionada(false))
                    return;

                var cantidades = _detallesRecepcion.ToDictionary(d => d.Id, d => d.CantidadRecibida);

                _controlador.Recibir(_ordenSeleccionada.Id, cantidades);
                MsgInfo("Exito", "Recepcion registrada y stock actualizado.");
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
                MsgError("Seleccion", "Seleccione una órden de compra.");
                return;
            }

            try
            {
                var resultado = _controlador.Enviar(_ordenSeleccionada.Id);
                CargarOrdenes();
                if (resultado.Enviada)
                    MsgInfo("Orden enviada", resultado.Mensaje);
                else
                    MsgWarning("Orden emitida", $"La orden quedo como enviada, pero el correo no pudo entregarse.\n{resultado.Mensaje}");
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
                MsgError("Seleccion", "Seleccione una órden de compra.");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar órden de compra PDF";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"OC-{_ordenSeleccionada.Id:000000}.pdf";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    _controlador.GenerarPdf(_ordenSeleccionada.Id, dialog.FileName);
                    MsgInfo("PDF", "Órden de compra generada correctamente.");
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
                MsgError("Seleccion", "Seleccione una órden de compra.");
                return;
            }

            try
            {
                _controlador.Cancelar(_ordenSeleccionada.Id);
                MsgInfo("Exito", "Órden de compra cancelada.");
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

            lblOrdenSeleccionada.Text = $"Órden de compra seleccionada: {_ordenSeleccionada.Id} - {_ordenSeleccionada.EstadoDescripcion}";
            _detallesRecepcion.Clear();
            _detallesRecepcion.AddRange((_ordenSeleccionada.Detalles ?? new List<DetalleOrdenCompraBE>())
                .Select(d => new DetalleRecepcionVista
                {
                    Id = d.Id,
                    Insumo = d.Insumo?.Nombre ?? "N/A",
                    Cantidad = d.Cantidad,
                    CantidadRecibida = d.CantidadRecibida,
                    CantidadRecibidaOriginal = d.CantidadRecibida,
                    Subtotal = d.PrecioTotal.ToString("N2")
                }));

            _detalleRecepcionSeleccionado = null;
            ActualizarGridDetalleOrden();
            SeleccionarPrimerDetalleRecepcion();
            AjustarLayoutResponsive();
        }

        private void ActualizarGridDetalleOrden()
        {
            var detalleSeleccionadoId = _detalleRecepcionSeleccionado?.Id ?? 0;
            gridDetalleOrden.DataSource = null;
            gridDetalleOrden.DataSource = _detallesRecepcion.ToList();

            if (detalleSeleccionadoId <= 0)
                return;

            foreach (DataGridViewRow fila in gridDetalleOrden.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                if (Convert.ToInt32(fila.Cells["colRecepcionId"].Value) != detalleSeleccionadoId)
                    continue;

                fila.Selected = true;
                gridDetalleOrden.CurrentCell = fila.Cells["colCantidadRecibida"];
                break;
            }
        }

        private void SeleccionarPrimerDetalleRecepcion()
        {
            if (gridDetalleOrden.Rows.Count == 0)
            {
                ActualizarControlesRecepcion();
                return;
            }

            foreach (DataGridViewRow fila in gridDetalleOrden.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                fila.Selected = true;
                gridDetalleOrden.CurrentCell = fila.Cells["colCantidadRecibida"];
                break;
            }

            SeleccionarDetalleRecepcion();
        }

        private void SeleccionarDetalleRecepcion()
        {
            if (_ordenSeleccionada == null || gridDetalleOrden.CurrentRow == null || gridDetalleOrden.CurrentRow.IsNewRow)
            {
                _detalleRecepcionSeleccionado = null;
                ActualizarControlesRecepcion();
                return;
            }

            var detalleId = Convert.ToInt32(gridDetalleOrden.CurrentRow.Cells["colRecepcionId"].Value);
            _detalleRecepcionSeleccionado = _detallesRecepcion.FirstOrDefault(d => d.Id == detalleId);
            ActualizarControlesRecepcion();
        }

        private void ActualizarControlesRecepcion()
        {
            var ordenRecibible = _ordenSeleccionada?.Estado == OrdenCompraBE.EstadoEnviada;
            var detalleDisponible = ordenRecibible && _detalleRecepcionSeleccionado != null;

            lblDetalleRecepcion.Text = detalleDisponible
                ? $"Detalle seleccionado: {_detalleRecepcionSeleccionado.Insumo} (Pendiente: {_detalleRecepcionSeleccionado.CantidadPendiente})"
                : "Detalle seleccionado: ninguno";

            txtCantidadRecibidaRecepcion.Enabled = detalleDisponible;
            btnAplicarRecepcion.Enabled = detalleDisponible;

            if (detalleDisponible)
                txtCantidadRecibidaRecepcion.Text = _detalleRecepcionSeleccionado.CantidadRecibida.ToString();
            else
                txtCantidadRecibidaRecepcion.Clear();
        }

        private bool AplicarCantidadRecibidaSeleccionada(bool mostrarMensajes)
        {
            if (_ordenSeleccionada?.Estado != OrdenCompraBE.EstadoEnviada)
                return true;

            if (_detalleRecepcionSeleccionado == null)
            {
                if (mostrarMensajes)
                    MsgWarning("Recepcion", "Selecciona un detalle para informar la cantidad recibida.");

                return false;
            }

            if (!int.TryParse(txtCantidadRecibidaRecepcion.Text, out var cantidadTotalRecibida))
            {
                MsgError("Validacion", "Ingresa una cantidad recibida valida.");
                txtCantidadRecibidaRecepcion.Focus();
                return false;
            }

            if (cantidadTotalRecibida < _detalleRecepcionSeleccionado.CantidadRecibidaOriginal)
            {
                MsgError("Validacion", "La cantidad recibida no puede ser menor a la ya registrada.");
                txtCantidadRecibidaRecepcion.Focus();
                return false;
            }

            if (cantidadTotalRecibida > _detalleRecepcionSeleccionado.Cantidad)
            {
                MsgError("Validacion", "La cantidad recibida no puede superar la solicitada.");
                txtCantidadRecibidaRecepcion.Focus();
                return false;
            }

            _detalleRecepcionSeleccionado.CantidadRecibida = cantidadTotalRecibida;
            ActualizarGridDetalleOrden();
            ActualizarControlesRecepcion();
            return true;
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
            _detalleRecepcionSeleccionado = null;
            _detallesRecepcion.Clear();
            lblOrdenSeleccionada.Text = "Órden de compra seleccionada: ninguna";
            lblDetalleRecepcion.Text = "Detalle seleccionado: ninguno";
            txtCantidadRecibidaRecepcion.Clear();
            txtCantidadRecibidaRecepcion.Enabled = false;
            btnAplicarRecepcion.Enabled = false;
            gridDetalleOrden.DataSource = new List<object>();
            btnEnviar.Enabled = false;
            btnRecibir.Enabled = false;
            btnCancelarOrden.Enabled = false;
            btnGenerarPdf.Enabled = false;
            AjustarLayoutResponsive();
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

        private void BtnAgregarDetalle_Click(object sender, EventArgs e)
        {
            AgregarDetalle();
        }

        private void BtnQuitarDetalle_Click(object sender, EventArgs e)
        {
            QuitarDetalle();
        }

        private void BtnAgregarBajoStock_Click(object sender, EventArgs e)
        {
            AgregarBajoStock();
        }

        private void BtnCrearOrden_Click(object sender, EventArgs e)
        {
            CrearOrden();
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            EnviarOrden();
        }

        private void BtnRecibir_Click(object sender, EventArgs e)
        {
            RecibirOrden();
        }

        private void BtnGenerarPdf_Click(object sender, EventArgs e)
        {
            GenerarPdfOrden();
        }

        private void BtnCancelarOrden_Click(object sender, EventArgs e)
        {
            CancelarOrden();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarNuevaOrden();
        }

        private void BtnAplicarRecepcion_Click(object sender, EventArgs e)
        {
            AplicarCantidadRecibidaSeleccionada(true);
        }

        private void ComboInsumo_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarInsumo();
        }

        private void GridOrdenes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarOrden();
        }

        private void GridDetalleOrden_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarDetalleRecepcion();
        }

        private class DetalleRecepcionVista
        {
            public int Id { get; set; }
            public string Insumo { get; set; }
            public int Cantidad { get; set; }
            public int CantidadRecibidaOriginal { get; set; }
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
