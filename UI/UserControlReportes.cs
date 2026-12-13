using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlReportes : RestFlowUserControl
    {
        private CtrlReportes _controlador;

        public UserControlReportes()
        {
            InitializeComponent();
            _controlador = new CtrlReportes();

            // Configuro los charts
            ConfigurarCharts();

            // Configuro filtros de fechas
            comboRango.SelectedIndex = 2;
            AplicarRangoSeleccionado();

            // Configuro los index de los otros combobox
            comboOrden.SelectedIndex = 0;
            comboEstado.SelectedIndex = 0;
            comboMetodo.SelectedIndex = 0;
            comboLimite.SelectedIndex = 1;

            // Cargo los clientes disponibles para el filtro
            CargarClientesCombo();
            // Cargo los reportes iniciales
            CargarReportes();
        }

        private void AplicarRangoSeleccionado()
        {
            DateTime hoy = DateTime.Today;
            bool personalizado = comboRango.SelectedIndex == 3;

            dtpHasta.Value = hoy;
            if (comboRango.SelectedIndex == 0)
            {
                dtpDesde.Value = hoy;
            }
            else if (comboRango.SelectedIndex == 1)
            {
                dtpDesde.Value = hoy.AddDays(-6);
            }
            else if (comboRango.SelectedIndex == 2)
            {
                dtpDesde.Value = hoy.AddDays(-29);
            }

            dtpDesde.Enabled = personalizado;
            dtpHasta.Enabled = personalizado;
        }

        private void CargarClientesCombo()
        {
            List<ClienteBE> opciones = new List<ClienteBE>
            {
                new ClienteBE() { Id = 0, Nombre = "Todos" }
            };

            opciones.AddRange(_controlador.ObtenerClientesDisponibles());

            comboClienteFiltro.DataSource = opciones;
            comboClienteFiltro.DisplayMember = "NombreEmail";
            comboClienteFiltro.ValueMember = "Id";
            comboClienteFiltro.SelectedIndex = 0;
        }

        private void CargarReportes()
        {
            try
            {
                ReporteFiltroDTO filtro = ObtenerFiltroSeleccionado();

                CargarKPIs(filtro);
                CargarCharts(filtro);
                CargarDetallesDGV(filtro);
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar reportes", ex.Message);
            }
        }

        private void CargarDetallesDGV(ReporteFiltroDTO filtro)
        {
            DGVFacturacion.DataSource = _controlador.ObtenerFacturacion(filtro);
            DGVPedidos.DataSource = _controlador.ObtenerPedidosPorEstado(filtro);
            DGVStock.DataSource = _controlador.ObtenerStockDetalle(filtro);
            DGVCompras.DataSource = _controlador.ObtenerCompras(filtro);
            DGVProductos.DataSource = _controlador.ObtenerProductosVendidosDetalle(filtro);
            DGVClientesDetalle.DataSource = _controlador.ObtenerClientesDetalle(filtro);
            DGVPagosMetodo.DataSource = _controlador.ObtenerPagosPorMetodo(filtro);
            DGVHorarios.DataSource = _controlador.ObtenerActividadHoraria(filtro);
            DGVRentabilidad.DataSource = _controlador.ObtenerRentabilidadProductos(filtro);
            DGVReservasPeriodo.DataSource = _controlador.ObtenerReservasPorPeriodo(filtro);
        }

        private void CargarKPIs(ReporteFiltroDTO filtro)
        {
            DashboardResumenDTO resumen = _controlador.ObtenerResumenKPIs(filtro);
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

        private void CargarCharts(ReporteFiltroDTO filtro)
        {
            CargarChart(chartVentas, "Ventas", _controlador.ObtenerVentasPorFecha(filtro), p => p.Valor);
            CargarChart(chartClientes, "Clientes", _controlador.ObtenerClientesTop(filtro), p => p.Valor);
            CargarChart(chartCategorias, "Ventas", _controlador.ObtenerVentasPorCategoria(filtro), p => p.Valor);
            CargarChart(chartClientesHorario, "Clientes", _controlador.ObtenerClientesPorHorario(filtro), p => p.Cantidad);
            CargarChart(chartProductosMas, "Cantidad", _controlador.ObtenerProductosMasVendidos(filtro), p => p.Cantidad);
            CargarChart(chartRentabilidad, "Importe", _controlador.ObtenerResumenRentabilidad(filtro), p => p.Valor);
        }

        private void ConfigurarCharts()
        {
            ConfigurarChartBase(chartVentas, "Ventas", "Ventas valorizadas por fecha", SeriesChartType.Column, false);
            ConfigurarChartBase(chartClientes, "Clientes", "Clientes destacados", SeriesChartType.Pie, true);
            ConfigurarChartBase(chartCategorias, "Ventas", "Distribución de ventas por categoría", SeriesChartType.Pie, true);
            ConfigurarChartBase(chartClientesHorario, "Clientes", "Clientes por horario", SeriesChartType.Column, false);
            ConfigurarChartBase(chartProductosMas, "Cantidad", "Platos más consumidos", SeriesChartType.Bar, false);
            ConfigurarChartBase(chartRentabilidad, "Importe", "Rentabilidad estimada", SeriesChartType.Bar, false);
            chartRentabilidad.Titles.Add(new Title("Solo productos con receta identificada")
            {
                Alignment = ContentAlignment.TopLeft,
                Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Pixel),
            });
        }

        private void ConfigurarChartBase(
            Chart chart, string nombreSerie, string titulo, SeriesChartType tipo, bool mostrarLeyenda)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();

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

            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.White;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(96, 125, 139);
            area.AxisX.LineColor = Color.FromArgb(220, 224, 230);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(96, 125, 139);
            area.AxisY.LineColor = Color.FromArgb(220, 224, 230);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            area.AxisY.MajorTickMark.Enabled = false;

            // Si es un grafico de barras, roto las etiquetas del eje X para que no se superpongan
            if (tipo == SeriesChartType.Column)
            {
                area.AxisX.LabelStyle.Angle = -25;
            }
            // Oculto los ejes si muestra una leyenda (para graficos de torta)
            if (mostrarLeyenda)
            {
                area.AxisX.Enabled = AxisEnabled.False;
                area.AxisY.Enabled = AxisEnabled.False;
            }

            chart.ChartAreas.Add(area);

            Legend legend = new Legend("MainLegend");
            legend.Alignment = StringAlignment.Center;
            legend.BackColor = Color.White;
            legend.Docking = Docking.Bottom;
            legend.ForeColor = Color.FromArgb(96, 125, 139);
            legend.Enabled = mostrarLeyenda;
            chart.Legends.Add(legend);

            Series serie = new Series(nombreSerie);
            serie.ChartArea = "MainArea";
            serie.Legend = "MainLegend";
            serie.ChartType = tipo;
            serie.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Pixel);

            // Si es un gráfico de torta, configuro el radio y muestro los valores como etiquetas
            if (tipo == SeriesChartType.Pie)
            {
                serie.CustomProperties = "DoughnutRadius=58, PieLabelStyle=Outside";
                serie.IsValueShownAsLabel = true;
            }

            chart.Series.Add(serie);

            Title title = new Title(titulo);
            title.Alignment = ContentAlignment.TopLeft;
            title.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            title.ForeColor = Color.FromArgb(33, 33, 33);
            chart.Titles.Add(title);
        }

        private void CargarChart(
            Chart chart, string nombreSerie, List<DashboardPuntoDTO> puntos, Func<DashboardPuntoDTO, decimal> obtenerValor)
        {
            if (chart == null || obtenerValor == null) return;

            Series serie = chart.Series[nombreSerie];
            if (serie == null) return;

            serie.Points.Clear();

            // Si no hay datos para mostrar, configuro el texto
            if (puntos == null || puntos.Count == 0)
            {
                serie.Points.AddXY("Sin datos", 0);
                return;
            }

            // Agrego los puntos al chart
            foreach (DashboardPuntoDTO punto in puntos)
            {
                double valor = (double)obtenerValor(punto);
                int indice = serie.Points.AddXY(punto.Etiqueta, valor);
                serie.Points[indice].ToolTip = $"{punto.Etiqueta}: {valor:N2}";
            }
        }

        private ReporteFiltroDTO ObtenerFiltroSeleccionado()
        {
            ReporteOrden orden = ReporteOrden.MayorAMenor;

            if (comboOrden.SelectedIndex == 1)
            {
                orden = ReporteOrden.MenorAMayor;
            }
            else if (comboOrden.SelectedIndex == 2)
            {
                orden = ReporteOrden.AlfabeticoAZ;
            }
            else if (comboOrden.SelectedIndex == 3)
            {
                orden = ReporteOrden.AlfabeticoZA;
            }

            int[] limitesTop = new[] { 5, 10, 20, int.MaxValue };
            int indiceLimite = comboLimite.SelectedIndex < 0 ? 1 : comboLimite.SelectedIndex;

            return new ReporteFiltroDTO
            {
                Desde = dtpDesde.Value.Date,
                Hasta = dtpHasta.Value.Date,
                ClienteId = (comboClienteFiltro.SelectedItem as ClienteBE)?.Id ?? 0,
                EstadoFactura = comboEstado.SelectedItem?.ToString() ?? "Todos",
                MetodoPago = comboMetodo.SelectedItem?.ToString() ?? "Todos",
                Orden = orden,
                TopLimite = limitesTop[indiceLimite]
            };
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
    }
}
