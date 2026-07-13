using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BE;
using CTRL_UI;
using MaterialSkin.Controls;

namespace UI
{
    public partial class UserControlReportes : RestFlowUserControl
    {
        public UserControlReportes()
        {
            InitializeComponent();
            ConfigurarDashboardUi();
            ConfigurarGrids();
            AplicarPresentacionKpis();
        }

        private readonly CtrlReportes _controlador;
        private bool _dashboardConfigurado;

        public UserControlReportes(UsuarioBE usuario) : this()
        {
            _controlador = new CtrlReportes();
            CargarClientesFiltro();
            CargarReportes();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AplicarPresentacionKpis();
        }

        private void ConfigurarDashboardUi()
        {
            if (_dashboardConfigurado)
                return;

            _dashboardConfigurado = true;

            ConfigurarFiltroFechas();
            ConfigurarFiltrosAvanzados();
            ConfigurarContenedoresYTitulos();
            ConfigurarCharts();
        }

        private void ConfigurarFiltroFechas()
        {
            lblRango.Text = "Rango";
            lblDesde.Text = "Desde";
            lblHasta.Text = "Hasta";
            lblRango.Name = nameof(lblRango);
            lblDesde.Name = nameof(lblDesde);
            lblHasta.Name = nameof(lblHasta);
            lblRango.Depth = 0;
            lblDesde.Depth = 0;
            lblHasta.Depth = 0;
            lblRango.MouseState = MaterialSkin.MouseState.HOVER;
            lblDesde.MouseState = MaterialSkin.MouseState.HOVER;
            lblHasta.MouseState = MaterialSkin.MouseState.HOVER;

            comboRango.AutoResize = false;
            comboRango.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRango.DrawMode = DrawMode.OwnerDrawVariable;
            comboRango.FormattingEnabled = true;
            comboRango.IntegralHeight = false;
            comboRango.ItemHeight = 29;
            comboRango.Size = new Size(170, 35);
            comboRango.UseTallSize = false;
            comboRango.Items.Clear();
            comboRango.Items.AddRange(new object[] { "Hoy", "Ultimos 7 dias", "Ultimos 30 dias", "Personalizado" });
            comboRango.SelectedIndex = 2;
            comboRango.SelectedIndexChanged -= ComboRango_SelectedIndexChanged;
            comboRango.SelectedIndexChanged += ComboRango_SelectedIndexChanged;
            comboRango.Name = nameof(comboRango);

            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Size = new Size(110, 22);
            dtpDesde.Name = nameof(dtpDesde);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Size = new Size(110, 22);
            dtpHasta.Name = nameof(dtpHasta);

            btnAplicarFiltro.Text = "Aplicar";
            btnAplicarFiltro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAplicarFiltro.Type = MaterialButton.MaterialButtonType.Contained;
            btnAplicarFiltro.Size = new Size(78, 36);
            btnAplicarFiltro.Name = nameof(btnAplicarFiltro);
            btnAplicarFiltro.Click -= BtnAplicarFiltro_Click;
            btnAplicarFiltro.Click += BtnAplicarFiltro_Click;

            AplicarRangoSeleccionado();
        }

        private void ConfigurarFiltrosAvanzados()
        {
            lblOrden.AutoSize = true;
            lblEstado.AutoSize = true;
            lblMetodo.AutoSize = true;
            lblLimite.AutoSize = true;
            lblClienteFiltro.AutoSize = true;
            lblOrden.Text = "Orden";
            lblEstado.Text = "Estado";
            lblMetodo.Text = "Medio de pago";
            lblLimite.Text = "Mostrar";
            lblClienteFiltro.Text = "Cliente";
            lblOrden.Name = nameof(lblOrden);
            lblEstado.Name = nameof(lblEstado);
            lblMetodo.Name = nameof(lblMetodo);
            lblLimite.Name = nameof(lblLimite);
            lblClienteFiltro.Name = nameof(lblClienteFiltro);
            lblOrden.Depth = 0;
            lblEstado.Depth = 0;
            lblMetodo.Depth = 0;
            lblLimite.Depth = 0;
            lblClienteFiltro.Depth = 0;
            lblOrden.MouseState = MaterialSkin.MouseState.HOVER;
            lblEstado.MouseState = MaterialSkin.MouseState.HOVER;
            lblMetodo.MouseState = MaterialSkin.MouseState.HOVER;
            lblLimite.MouseState = MaterialSkin.MouseState.HOVER;
            lblClienteFiltro.MouseState = MaterialSkin.MouseState.HOVER;

            ConfigurarComboFiltro(comboOrden, 180, new[]
            {
                "Mayor a menor", "Menor a mayor", "Alfabetico A-Z", "Alfabetico Z-A"
            });
            ConfigurarComboFiltro(comboEstado, 135, new[]
            {
                "Todos", FacturaBE.EstadoPendiente, FacturaBE.EstadoParcial, FacturaBE.EstadoPagada
            });
            ConfigurarComboFiltro(comboMetodo, 145, new[]
            {
                "Todos", "Efectivo", "Tarjeta", "Transferencia"
            });
            ConfigurarComboFiltro(comboLimite, 95, new[] { "Top 5", "Top 10", "Top 20", "Todos" });
            ConfigurarComboFiltro(comboClienteFiltro, 220, Array.Empty<string>());

            comboOrden.SelectedIndex = 0;
            comboEstado.SelectedIndex = 0;
            comboMetodo.SelectedIndex = 0;
            comboLimite.SelectedIndex = 1;

            comboOrden.SelectedIndexChanged -= FiltroAvanzado_SelectedIndexChanged;
            comboEstado.SelectedIndexChanged -= FiltroAvanzado_SelectedIndexChanged;
            comboMetodo.SelectedIndexChanged -= FiltroAvanzado_SelectedIndexChanged;
            comboLimite.SelectedIndexChanged -= FiltroAvanzado_SelectedIndexChanged;
            comboClienteFiltro.SelectedIndexChanged -= FiltroAvanzado_SelectedIndexChanged;
            comboOrden.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboEstado.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboMetodo.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboLimite.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboClienteFiltro.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
        }

        private void CargarClientesFiltro()
        {
            var opciones = new List<ClienteFiltroReporteOpcion>
            {
                new ClienteFiltroReporteOpcion(0, "Todos")
            };

            opciones.AddRange(_controlador.ObtenerClientesDisponibles()
                .Select(c => new ClienteFiltroReporteOpcion(c.Id, c.Nombre)));

            comboClienteFiltro.DataSource = opciones;
            comboClienteFiltro.DisplayMember = "Nombre";
            comboClienteFiltro.ValueMember = "Id";
            comboClienteFiltro.SelectedIndex = 0;
        }

        private static void ConfigurarComboFiltro(MaterialComboBox combo, int ancho, string[] opciones)
        {
            combo.AutoResize = false;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.DrawMode = DrawMode.OwnerDrawVariable;
            combo.FormattingEnabled = true;
            combo.IntegralHeight = false;
            combo.ItemHeight = 29;
            combo.Size = new Size(ancho, 35);
            combo.UseTallSize = false;
            combo.Items.Clear();
            combo.Items.AddRange(opciones);
        }

        private void ConfigurarContenedoresYTitulos()
        {
            tabDashboard.BackColor = RestFlowTheme.FormBackColor;
            tabDetalle.BackColor = RestFlowTheme.FormBackColor;
            tabsReportes.Tag = "SkipResponsive";
            tabsDetalle.Tag = "SkipResponsive";
            lblFacturacionTitulo.Text = "Facturacion detallada";
            lblPagosMetodoTitulo.Text = "Cobros por medio de pago";
            lblProductosTitulo.Text = "Platos mas consumidos";
            lblClientesDetalleTitulo.Text = "Comportamiento de clientes";
            lblRentabilidadTitulo.Text = "Margen estimado segun ventas, recetas y costos actuales";
            lblPedidosTitulo.Text = "Pedidos por estado";
            lblHorariosTitulo.Text = "Actividad por horario";
            lblStockTitulo.Text = "Estado valorizado del stock";
            lblReservasPeriodoTitulo.Text = "Reservas por mes";
            lblComprasTitulo.Text = "Reposicion";
        }

        private void ConfigurarCharts()
        {
            ConfigurarChart(chartVentas, "Ventas valorizadas", SeriesChartType.Column);
            ConfigurarChart(chartClientes, "Clientes destacados", SeriesChartType.Doughnut);
            ConfigurarChart(chartProductosMas, "Platos mas consumidos", SeriesChartType.Bar);
            ConfigurarChart(chartProveedores, "Compras por proveedor", SeriesChartType.Column);
            ConfigurarChart(chartCategorias, "Distribucion de ventas por categoria", SeriesChartType.Doughnut);
            ConfigurarChart(chartClientesHorario, "Clientes por horario", SeriesChartType.Column);
        }

        private void ConfigurarChart(Chart chart, string titulo, SeriesChartType tipo)
        {
            chart.Dock = DockStyle.Fill;
            chart.Margin = Padding.Empty;
            chart.BackColor = Color.White;
            chart.BorderlineColor = Color.FromArgb(230, 230, 230);
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.Palette = ChartColorPalette.None;
            chart.PaletteCustomColors = new[]
            {
                Color.FromArgb(66, 133, 244),
                Color.FromArgb(244, 180, 0),
                Color.FromArgb(244, 123, 32),
                Color.FromArgb(0, 172, 193),
                Color.FromArgb(158, 158, 158),
                Color.FromArgb(67, 160, 71)
            };

            chart.ChartAreas.Clear();
            var area = new ChartArea("MainArea");
            area.BackColor = Color.White;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = tipo == SeriesChartType.Column ? -25 : 0;
            area.AxisX.LabelStyle.ForeColor = RestFlowTheme.MutedTextColor;
            area.AxisY.LabelStyle.ForeColor = RestFlowTheme.MutedTextColor;
            area.AxisX.LineColor = Color.FromArgb(220, 224, 230);
            area.AxisY.LineColor = Color.FromArgb(220, 224, 230);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;

            if (EsGraficoCircular(tipo))
            {
                area.AxisX.Enabled = AxisEnabled.False;
                area.AxisY.Enabled = AxisEnabled.False;
            }

            chart.ChartAreas.Add(area);

            chart.Legends.Clear();
            var legend = new Legend("MainLegend")
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                BackColor = Color.White,
                ForeColor = RestFlowTheme.MutedTextColor,
                Enabled = EsGraficoCircular(tipo)
            };
            chart.Legends.Add(legend);
            chart.Titles.Clear();
            chart.Titles.Add(new Title
            {
                Text = titulo,
                Docking = Docking.Top,
                Alignment = ContentAlignment.TopLeft,
                Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Pixel),
                ForeColor = RestFlowTheme.TextColor
            });
        }

        private static bool EsGraficoCircular(SeriesChartType tipo)
        {
            return tipo == SeriesChartType.Pie || tipo == SeriesChartType.Doughnut;
        }

        private void AplicarPresentacionKpis()
        {
            ConfigurarValorKpi(lblFacturado);
            ConfigurarValorKpi(lblCobrado);
            ConfigurarValorKpi(lblPendiente);
            ConfigurarValorKpi(lblFacturas);
            ConfigurarValorKpi(lblPedidos);
            ConfigurarValorKpi(lblStock);
            ConfigurarValorKpi(lblCompras);

            ConfigurarDetalleKpi(lblFacturadoDetalle);
            ConfigurarDetalleKpi(lblCobradoDetalle);
            ConfigurarDetalleKpi(lblPendienteDetalle);
            ConfigurarDetalleKpi(lblFacturasDetalle);
            ConfigurarDetalleKpi(lblPedidosDetalle);
            ConfigurarDetalleKpi(lblStockDetalle);
            ConfigurarDetalleKpi(lblComprasDetalle);
        }

        private static void ConfigurarValorKpi(MaterialLabel label)
        {
            label.AutoSize = false;
            label.Depth = 0;
            label.MouseState = MaterialSkin.MouseState.HOVER;
            label.BackColor = Color.White;
            label.ForeColor = RestFlowTheme.TextColor;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Roboto", 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            label.Margin = Padding.Empty;
            label.Tag = "PreserveLayout";
            label.Visible = true;
        }

        private static void ConfigurarDetalleKpi(Label label)
        {
            label.AutoSize = false;
            label.BackColor = Color.White;
            label.ForeColor = RestFlowTheme.MutedTextColor;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Roboto", 9F, FontStyle.Regular, GraphicsUnit.Pixel);
            label.Margin = Padding.Empty;
            label.AutoEllipsis = true;
            label.Visible = true;
        }

        private void ConfigurarGrids()
        {
            ConfigurarGridFacturacion();
            ConfigurarGridPedidos();
            ConfigurarGridStock();
            ConfigurarGridCompras();
            ConfigurarGridProductos();
            ConfigurarGridClientes();
            ConfigurarGridPagosMetodo();
            ConfigurarGridHorarios();
            ConfigurarGridRentabilidad();
            ConfigurarGridReservasPeriodo();
            AplicarEstiloGridsReportes();
        }

        private void CargarReportes()
        {
            if (_controlador == null)
                return;

            try
            {
                var filtro = ObtenerFiltroSeleccionado();

                CargarResumen(filtro);
                CargarDashboard(filtro);
                gridFacturacion.DataSource = _controlador.ObtenerFacturacion(filtro);
                gridPedidos.DataSource = _controlador.ObtenerPedidosPorEstado(filtro);
                gridStock.DataSource = _controlador.ObtenerStockDetalle(filtro);
                gridCompras.DataSource = _controlador.ObtenerCompras(filtro);
                gridProductos.DataSource = _controlador.ObtenerProductosVendidosDetalle(filtro);
                gridClientesDetalle.DataSource = _controlador.ObtenerClientesDetalle(filtro);
                gridPagosMetodo.DataSource = _controlador.ObtenerPagosPorMetodo(filtro);
                gridHorarios.DataSource = _controlador.ObtenerActividadHoraria(filtro);
                gridRentabilidad.DataSource = _controlador.ObtenerRentabilidadProductos(filtro);
                gridReservasPeriodo.DataSource = _controlador.ObtenerReservasPorPeriodo(filtro);
                AplicarPresentacionKpis();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar reportes", ex.Message);
            }
        }

        private void CargarResumen(ReporteFiltroDTO filtro)
        {
            var resumen = _controlador.ObtenerResumen(filtro);
            lblFacturado.Text = $"${resumen.TotalFacturado:N2}";
            lblFacturadoDetalle.Text = $"{resumen.CantidadFacturas:N0} facturas en el rango";
            lblCobrado.Text = $"${resumen.TotalCobrado:N2}";
            lblCobradoDetalle.Text = $"{resumen.FacturasPagadas:N0} facturas pagadas";
            lblPendiente.Text = $"${resumen.TotalPendiente:N2}";
            lblPendienteDetalle.Text = $"{resumen.FacturasPendientes:N0} facturas pendientes";
            lblFacturas.Text = resumen.CantidadFacturas.ToString("N0");
            lblFacturasDetalle.Text = $"Pagadas {resumen.FacturasPagadas} / Pendientes {resumen.FacturasPendientes}";
            lblPedidos.Text = (resumen.PedidosActivos + resumen.PedidosCompletados).ToString("N0");
            lblPedidosDetalle.Text = $"Activos {resumen.PedidosActivos} / Completados {resumen.PedidosCompletados}";
            lblStock.Text = resumen.StockBajo.ToString("N0");
            lblStockDetalle.Text = "Insumos por debajo del minimo";
            lblCompras.Text = (resumen.OrdenesPendientes + resumen.OrdenesRecibidas).ToString("N0");
            lblComprasDetalle.Text = $"Pendientes {resumen.OrdenesPendientes} / Recibidas {resumen.OrdenesRecibidas}";
        }

        private void CargarDashboard(ReporteFiltroDTO filtro)
        {
            CargarSerie(chartVentas, "Ventas", SeriesChartType.Column, _controlador.ObtenerVentasPorFecha(filtro), p => p.Valor);
            CargarSerie(chartClientes, "Clientes", SeriesChartType.Doughnut, _controlador.ObtenerClientesTop(filtro), p => p.Valor);
            CargarSerie(chartProductosMas, "Cantidad", SeriesChartType.Bar, _controlador.ObtenerProductosMasVendidos(filtro), p => p.Cantidad);
            CargarSerie(chartProveedores, "Compras", SeriesChartType.Column, _controlador.ObtenerProveedoresTop(filtro), p => p.Valor);
            CargarSerie(chartCategorias, "Ventas", SeriesChartType.Doughnut, _controlador.ObtenerVentasPorCategoria(filtro), p => p.Valor);
            CargarSerie(chartClientesHorario, "Clientes", SeriesChartType.Column, _controlador.ObtenerClientesPorHorario(filtro), p => p.Cantidad);
        }

        private void CargarSerie(Chart chart, string nombreSerie, SeriesChartType tipo, List<DashboardPuntoDTO> puntos, Func<DashboardPuntoDTO, decimal> obtenerValor)
        {
            chart.Series.Clear();
            var serie = chart.Series.Add(nombreSerie);
            serie.ChartType = tipo;
            serie.IsValueShownAsLabel = EsGraficoCircular(tipo);
            serie.ChartArea = "MainArea";
            serie.Font = new Font("Roboto", 10F, FontStyle.Regular, GraphicsUnit.Pixel);

            if (EsGraficoCircular(tipo))
            {
                serie["PieLabelStyle"] = "Outside";
                serie.LegendText = "#VALX";

                if (tipo == SeriesChartType.Doughnut)
                    serie["DoughnutRadius"] = "58";
            }

            if (puntos == null || puntos.Count == 0)
            {
                serie.Points.AddXY("Sin datos", 0);
                return;
            }

            foreach (var punto in puntos)
            {
                var valor = (double)obtenerValor(punto);
                var indice = serie.Points.AddXY(punto.Etiqueta, valor);
                serie.Points[indice].ToolTip = $"{punto.Etiqueta}: {valor:N2}";
            }
        }

        private void ConfigurarGridFacturacion()
        {
            gridFacturacion.AutoGenerateColumns = false;
            gridFacturacion.Columns.Clear();
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Factura", DataPropertyName = "Columna1", Width = 110 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Columna2", Width = 160 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedido", DataPropertyName = "Columna3", Width = 80 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Columna4", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descuento", DataPropertyName = "Columna5", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna6", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna7", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna8", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna9", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna10", Width = 130 });
        }

        private void ConfigurarGridPedidos()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna1", Width = 140 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedidos", DataPropertyName = "Columna2", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Items", DataPropertyName = "Columna3", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 110 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna5", Width = 120 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultimo", DataPropertyName = "Columna6", Width = 140 });
        }

        private void ConfigurarGridStock()
        {
            gridStock.AutoGenerateColumns = false;
            gridStock.Columns.Clear();
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Columna1", Width = 160 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actual", DataPropertyName = "Columna2", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Minimo", DataPropertyName = "Columna3", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Diferencia", DataPropertyName = "Columna4", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Columna5", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo unitario", DataPropertyName = "Columna6", Width = 110 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Valorizado", DataPropertyName = "Columna7", Width = 110 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna8", Width = 100 });
        }

        private void ConfigurarGridCompras()
        {
            gridCompras.AutoGenerateColumns = false;
            gridCompras.Columns.Clear();
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Orden", DataPropertyName = "Columna1", Width = 70 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Proveedor", DataPropertyName = "Columna2", Width = 150 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna3", Width = 100 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna5", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumos", DataPropertyName = "Columna6", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna7", Width = 130 });
        }

        private void ConfigurarGridProductos()
        {
            PrepararGrid(gridProductos);
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Plato", DataPropertyName = "Columna1", Width = 220 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna2", Width = 90 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ingresos", DataPropertyName = "Columna3", Width = 110 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio promedio", DataPropertyName = "Columna4", Width = 120 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% ventas", DataPropertyName = "Columna5", Width = 90 });
        }

        private void ConfigurarGridClientes()
        {
            PrepararGrid(gridClientesDetalle);
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Columna1", Width = 200 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Facturas", DataPropertyName = "Columna2", Width = 85 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Comprado", DataPropertyName = "Columna3", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna4", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna5", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna6", Width = 120 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultima compra", DataPropertyName = "Columna7", Width = 140 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Contacto", DataPropertyName = "Columna8", Width = 200 });
        }

        private void ConfigurarGridPagosMetodo()
        {
            PrepararGrid(gridPagosMetodo);
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Medio", DataPropertyName = "Columna1", Width = 150 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Operaciones", DataPropertyName = "Columna2", Width = 95 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna3", Width = 110 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Promedio", DataPropertyName = "Columna4", Width = 110 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% cobros", DataPropertyName = "Columna5", Width = 90 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultimo pago", DataPropertyName = "Columna6", Width = 140 });
        }

        private void ConfigurarGridHorarios()
        {
            PrepararGrid(gridHorarios);
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Horario", DataPropertyName = "Columna1", Width = 130 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Clientes", DataPropertyName = "Columna2", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedidos", DataPropertyName = "Columna3", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Items", DataPropertyName = "Columna4", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ventas", DataPropertyName = "Columna5", Width = 110 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna6", Width = 120 });
        }

        private void ConfigurarGridRentabilidad()
        {
            PrepararGrid(gridRentabilidad);
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Producto", DataPropertyName = "Columna1", Width = 220 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna2", Width = 90 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ingresos", DataPropertyName = "Columna3", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo unitario", DataPropertyName = "Columna4", Width = 120 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo total", DataPropertyName = "Columna5", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Margen", DataPropertyName = "Columna6", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% margen", DataPropertyName = "Columna7", Width = 90 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna8", Width = 130 });
        }

        private void ConfigurarGridReservasPeriodo()
        {
            PrepararGrid(gridReservasPeriodo);
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Periodo", DataPropertyName = "Columna1", Width = 110 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Reservas", DataPropertyName = "Columna2", Width = 90 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Confirmadas", DataPropertyName = "Columna3", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendientes", DataPropertyName = "Columna4", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Canceladas", DataPropertyName = "Columna5", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Clientes", DataPropertyName = "Columna6", Width = 90 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Prom. personas", DataPropertyName = "Columna7", Width = 120 });
        }

        private void AplicarEstiloGridsReportes()
        {
            foreach (var grid in ObtenerGridsReportes())
                RestFlowUserControl.ConfigurarGrilla(grid);
        }

        private IEnumerable<DataGridView> ObtenerGridsReportes()
        {
            yield return gridFacturacion;
            yield return gridPagosMetodo;
            yield return gridProductos;
            yield return gridClientesDetalle;
            yield return gridRentabilidad;
            yield return gridPedidos;
            yield return gridHorarios;
            yield return gridStock;
            yield return gridCompras;
            yield return gridReservasPeriodo;
        }

        private static void PrepararGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.Columns.Clear();
        }

        private ReporteFiltroDTO ObtenerFiltroSeleccionado()
        {
            var orden = ReporteOrden.MayorAMenor;

            if (comboOrden.SelectedIndex == 1)
                orden = ReporteOrden.MenorAMayor;
            else if (comboOrden.SelectedIndex == 2)
                orden = ReporteOrden.AlfabeticoAZ;
            else if (comboOrden.SelectedIndex == 3)
                orden = ReporteOrden.AlfabeticoZA;

            var limites = new[] { 5, 10, 20, int.MaxValue };
            var indiceLimite = comboLimite.SelectedIndex < 0 ? 1 : comboLimite.SelectedIndex;

            return new ReporteFiltroDTO
            {
                Desde = dtpDesde.Value.Date,
                Hasta = dtpHasta.Value.Date,
                ClienteId = (comboClienteFiltro.SelectedItem as ClienteFiltroReporteOpcion)?.Id ?? 0,
                EstadoFactura = comboEstado.SelectedItem?.ToString() ?? "Todos",
                MetodoPago = comboMetodo.SelectedItem?.ToString() ?? "Todos",
                Orden = orden,
                Limite = limites[indiceLimite]
            };
        }

        private void AplicarRangoSeleccionado()
        {
            var hoy = DateTime.Today;
            var personalizado = comboRango.SelectedIndex == 3;

            if (comboRango.SelectedIndex == 0)
            {
                dtpDesde.Value = hoy;
                dtpHasta.Value = hoy;
            }
            else if (comboRango.SelectedIndex == 1)
            {
                dtpDesde.Value = hoy.AddDays(-6);
                dtpHasta.Value = hoy;
            }
            else if (comboRango.SelectedIndex == 2)
            {
                dtpDesde.Value = hoy.AddDays(-29);
                dtpHasta.Value = hoy;
            }

            dtpDesde.Enabled = personalizado;
            dtpHasta.Enabled = personalizado;
        }

        private void ComboRango_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarRangoSeleccionado();
            CargarReportes();
        }

        private void FiltroAvanzado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void BtnAplicarFiltro_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Archivo CSV (*.csv)|*.csv";
                dialog.FileName = $"reportes_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _controlador.ExportarCsv(dialog.FileName, ObtenerFiltroSeleccionado());
                MsgInfo("Exportación completa", "Reporte exportado correctamente.");
            }
        }

        /// <summary>
        /// Clase interna para representar una opción de cliente en el filtro de reportes.
        /// </summary>
        private class ClienteFiltroReporteOpcion
        {
            public ClienteFiltroReporteOpcion(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }

            public int Id { get; }
            public string Nombre { get; }
        }
    }
}
