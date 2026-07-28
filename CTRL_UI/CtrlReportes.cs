using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BLL;
using BE;

namespace CTRL_UI
{
    public class CtrlReportes
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly PedidoBLL _pedidoBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly OrdenCompraBLL _ordenCompraBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly RecetaBLL _recetaBLL;
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly CsvExportadorService _csvExportadorService;
        private List<FacturaBE> _facturasActivasCache;
        private List<PedidoBE> _pedidosCache;
        private List<ClienteBE> _clientesCache;
        private List<InsumoBE> _insumosCache;
        private List<OrdenCompraBE> _ordenesCache;
        private List<ReservaBE> _reservasCache;
        private List<RecetaBE> _recetasCache;
        private List<ItemMenuBE> _itemsCache;
        private string _ultimaClaveFiltro = string.Empty;
        private List<FacturaBE> _facturasFiltradasCache;
        private List<PedidoBE> _pedidosFiltradosCache;
        private List<OrdenCompraBE> _ordenesFiltradasCache;
        private List<ReservaBE> _reservasFiltradasCache;
        private List<DashboardPuntoDTO> _productosVendidosCache;

        public CtrlReportes()
        {
            _facturaBLL = new FacturaBLL();
            _pedidoBLL = new PedidoBLL();
            _clienteBLL = new ClienteBLL();
            _insumoBLL = new InsumoBLL();
            _ordenCompraBLL = new OrdenCompraBLL();
            _reservaBLL = new ReservaBLL();
            _recetaBLL = new RecetaBLL();
            _itemMenuBLL = new ItemMenuBLL();
            _csvExportadorService = new CsvExportadorService();
        }

        public List<ClienteBE> ObtenerClientesDisponibles()
        {
            return ObtenerClientesBase()
                .OrderBy(c => c.Nombre)
                .ToList();
        }

        public void InvalidarCache()
        {
            _facturasActivasCache = null;
            _pedidosCache = null;
            _clientesCache = null;
            _insumosCache = null;
            _ordenesCache = null;
            _reservasCache = null;
            _recetasCache = null;
            _itemsCache = null;
            _ultimaClaveFiltro = string.Empty;
            _facturasFiltradasCache = null;
            _pedidosFiltradosCache = null;
            _ordenesFiltradasCache = null;
            _reservasFiltradasCache = null;
            _productosVendidosCache = null;
        }

        public ReporteResumenDTO ObtenerResumen()
        {
            return ObtenerResumen(DateTime.MinValue, DateTime.MaxValue);
        }

        public ReporteResumenDTO ObtenerResumen(DateTime desde, DateTime hasta)
        {
            return ObtenerResumen(CrearFiltro(desde, hasta));
        }

        public ReporteResumenDTO ObtenerResumen(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var facturas = ObtenerFacturasFiltradas(filtro);
            var pedidos = ObtenerPedidosEnRango(filtro);
            var insumos = ObtenerInsumosBase();
            var ordenes = ObtenerOrdenesEnRango(filtro);

            return new ReporteResumenDTO
            {
                TotalFacturado = facturas.Sum(f => f.Total),
                TotalCobrado = facturas.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                TotalPendiente = facturas.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                CantidadFacturas = facturas.Count,
                FacturasPagadas = facturas.Count(f => _facturaBLL.ObtenerEstadoPago(f) == FacturaBE.EstadoPagada),
                FacturasPendientes = facturas.Count(f => _facturaBLL.CalcularSaldoPendiente(f) > 0),
                PedidosActivos = pedidos.Count(p => !PedidoBLL.EsEntregado(p.Estado) && p.Estado != PedidoBE.EstadoCancelado),
                PedidosCompletados = pedidos.Count(p => PedidoBLL.EsEntregado(p.Estado)),
                StockBajo = insumos.Count(i => i.StockActual <= i.StockMinimo),
                OrdenesPendientes = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoPendiente || o.Estado == OrdenCompraBE.EstadoEnviada),
                OrdenesRecibidas = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoRecibida)
            };
        }

        public List<ReporteFilaDTO> ObtenerFacturacion()
        {
            return ObtenerFacturacion(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerFacturacion(DateTime desde, DateTime hasta)
        {
            return ObtenerFacturacion(CrearFiltro(desde, hasta));
        }

        public List<ReporteFilaDTO> ObtenerFacturacion(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var facturas = OrdenarFacturas(ObtenerFacturasFiltradas(filtro), filtro.Orden);

            return facturas
                .Select(f => new ReporteFilaDTO
                {
                    Columna1 = f.Numero,
                    Columna2 = f.Cliente?.Nombre ?? "N/A",
                    Columna3 = f.Pedido?.Id > 0 ? f.Pedido.Id.ToString() : "Manual",
                    Columna4 = f.Subtotal.ToString("N2"),
                    Columna5 = f.DescuentoAplicado.ToString("N2"),
                    Columna6 = f.Total.ToString("N2"),
                    Columna7 = _facturaBLL.CalcularTotalPagado(f).ToString("N2"),
                    Columna8 = _facturaBLL.CalcularSaldoPendiente(f).ToString("N2"),
                    Columna9 = _facturaBLL.ObtenerEstadoPago(f),
                    Columna10 = f.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado()
        {
            return ObtenerPedidosPorEstado(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado(DateTime desde, DateTime hasta)
        {
            return ObtenerPedidosPorEstado(CrearFiltro(desde, hasta));
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerPedidosEnRango(filtro)
                .GroupBy(p => p.Estado ?? "Sin estado")
                .Select(g => new ReporteFilaDTO
                {
                    Columna1 = g.Key,
                    Columna2 = g.Count().ToString(),
                    Columna3 = g.Sum(p => p.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                    Columna4 = g.Sum(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2"),
                    Columna5 = g.Any() ? g.Average(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2") : "0,00",
                    Columna6 = g.Max(p => p.FechaHora).ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Columna4));
        }

        public List<ReporteFilaDTO> ObtenerStockBajo()
        {
            return ObtenerInsumosBase()
                .Where(i => i.StockActual <= i.StockMinimo)
                .OrderBy(i => i.StockActual)
                .Select(i => new ReporteFilaDTO
                {
                    Columna1 = i.Nombre,
                    Columna2 = i.StockActual.ToString(),
                    Columna3 = i.StockMinimo.ToString(),
                    Columna4 = i.UnidadMedida,
                    Columna5 = i.Estado
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerStockDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerInsumosBase()
                .Select(i => new ReporteFilaDTO
                {
                    Columna1 = i.Nombre,
                    Columna2 = i.StockActual.ToString(),
                    Columna3 = i.StockMinimo.ToString(),
                    Columna4 = (i.StockActual - i.StockMinimo).ToString(),
                    Columna5 = i.UnidadMedida,
                    Columna6 = i.PrecioUnitario.ToString("N2"),
                    Columna7 = (i.StockActual * i.PrecioUnitario).ToString("N2"),
                    Columna8 = i.Estado
                })
                .ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Columna7));
        }

        public List<ReporteFilaDTO> ObtenerCompras()
        {
            return ObtenerCompras(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerCompras(DateTime desde, DateTime hasta)
        {
            return ObtenerCompras(CrearFiltro(desde, hasta));
        }

        public List<ReporteFilaDTO> ObtenerCompras(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var ordenes = ObtenerOrdenesEnRango(filtro.Desde, filtro.Hasta);

            ordenes = OrdenarOrdenes(ordenes, filtro.Orden);

            return ordenes
                .Select(o => new ReporteFilaDTO
                {
                    Columna1 = o.Id.ToString(),
                    Columna2 = o.Proveedor?.Nombre ?? "N/A",
                    Columna3 = OrdenCompraBLL.ObtenerDescripcionEstado(o),
                    Columna4 = (o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2"),
                    Columna5 = (o.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                    Columna6 = (o.Detalles?.Count ?? 0).ToString(),
                    Columna7 = o.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerProductosVendidosDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var productos = OrdenarPuntos(ObtenerProductosVendidos(filtro), filtro.Orden, true).ToList();
            var totalVentas = productos.Sum(p => p.Valor);

            return AplicarLimite(productos, filtro.Limite)
                .Select(p => new ReporteFilaDTO
                {
                    Columna1 = p.Etiqueta,
                    Columna2 = p.Cantidad.ToString(),
                    Columna3 = p.Valor.ToString("N2"),
                    Columna4 = (p.Cantidad > 0 ? p.Valor / p.Cantidad : 0).ToString("N2"),
                    Columna5 = (totalVentas > 0 ? p.Valor * 100 / totalVentas : 0).ToString("N2") + "%"
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerRentabilidadProductos(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var productos = ObtenerProductosVendidos(filtro);
            var items = ObtenerItemsBase();
            var recetas = ObtenerRecetasBase();
            var insumos = ObtenerInsumosBase().ToDictionary(i => i.Id);

            var rentabilidades = productos.Select(producto =>
            {
                var item = items.FirstOrDefault(i => CoincideNombre(i.Nombre, producto.Etiqueta));
                var receta = recetas.FirstOrDefault(r => item?.Id > 0 && r.ItemMenu?.Id == item.Id)
                    ?? recetas.FirstOrDefault(r => CoincideNombre(r.NombreItem, producto.Etiqueta));
                var tieneCosto = receta?.Detalles?.Any() == true;
                var costoUnitario = tieneCosto
                    ? receta.Detalles.Sum(d =>
                    {
                        var insumo = d.Insumo != null && insumos.TryGetValue(d.Insumo.Id, out var actual)
                            ? actual
                            : d.Insumo;
                        return (decimal)(insumo?.PrecioUnitario ?? 0) * d.Cantidad;
                    })
                    : 0;
                var costoTotal = costoUnitario * producto.Cantidad;
                var margen = producto.Valor - costoTotal;
                var porcentaje = producto.Valor > 0 ? margen * 100 / producto.Valor : 0;

                return new RentabilidadProductoDTO
                {
                    Producto = producto.Etiqueta,
                    Unidades = producto.Cantidad,
                    Ingresos = producto.Valor,
                    TieneCosto = tieneCosto,
                    CostoUnitario = costoUnitario,
                    CostoTotal = costoTotal,
                    Margen = margen,
                    PorcentajeMargen = porcentaje
                };
            });

            rentabilidades = OrdenarRentabilidad(rentabilidades, filtro.Orden);
            if (filtro.Limite != int.MaxValue)
                rentabilidades = rentabilidades.Take(filtro.Limite);

            return rentabilidades.Select(r => new ReporteFilaDTO
            {
                Columna1 = r.Producto,
                Columna2 = r.Unidades.ToString(),
                Columna3 = r.Ingresos.ToString("N2"),
                Columna4 = r.TieneCosto ? r.CostoUnitario.ToString("N2") : "N/D",
                Columna5 = r.TieneCosto ? r.CostoTotal.ToString("N2") : "N/D",
                Columna6 = r.TieneCosto ? r.Margen.ToString("N2") : "N/D",
                Columna7 = r.TieneCosto ? r.PorcentajeMargen.ToString("N2") + "%" : "N/D",
                Columna8 = ObtenerEstadoMargen(r)
            }).ToList();
        }

        public List<ReporteFilaDTO> ObtenerClientesDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var clientes = ObtenerFacturasFiltradas(filtro)
                .GroupBy(f => f.Cliente?.Nombre ?? "Consumidor final")
                .Select(g => new
                {
                    Nombre = g.Key,
                    Facturas = g.Count(),
                    Total = g.Sum(f => f.Total),
                    Cobrado = g.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                    Pendiente = g.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                    UltimaCompra = g.Max(f => f.Fecha),
                    Contacto = g.Select(f => f.Cliente?.Email).FirstOrDefault(e => !string.IsNullOrWhiteSpace(e)) ?? "N/A"
                });

            switch (filtro.Orden)
            {
                case ReporteOrden.MenorAMayor:
                    clientes = clientes.OrderBy(c => c.Total);
                    break;
                case ReporteOrden.AlfabeticoAZ:
                    clientes = clientes.OrderBy(c => c.Nombre);
                    break;
                case ReporteOrden.AlfabeticoZA:
                    clientes = clientes.OrderByDescending(c => c.Nombre);
                    break;
                default:
                    clientes = clientes.OrderByDescending(c => c.Total);
                    break;
            }

            return clientes
                .Take(filtro.Limite)
                .Select(c => new ReporteFilaDTO
                {
                    Columna1 = c.Nombre,
                    Columna2 = c.Facturas.ToString(),
                    Columna3 = c.Total.ToString("N2"),
                    Columna4 = c.Cobrado.ToString("N2"),
                    Columna5 = c.Pendiente.ToString("N2"),
                    Columna6 = (c.Facturas > 0 ? c.Total / c.Facturas : 0).ToString("N2"),
                    Columna7 = c.UltimaCompra.ToString("dd/MM/yyyy HH:mm"),
                    Columna8 = c.Contacto
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerPagosPorMetodo(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var pagos = ObtenerFacturasActivasBase()
                .Where(f => CoincideCliente(f, filtro.ClienteId))
                .Where(f => CoincideEstado(f, filtro.EstadoFactura))
                .SelectMany(f => f.Pagos ?? new List<PagoBE>())
                .Where(p => EstaEnRango(p.Fecha, filtro.Desde, filtro.Hasta))
                .Where(p => CoincideMetodo(p, filtro.MetodoPago))
                .ToList();
            var total = pagos.Sum(p => p.Monto);
            var filas = pagos
                .GroupBy(p => p.MetodoPago?.Nombre ?? "Sin especificar")
                .Select(g => new ReporteFilaDTO
                {
                    Columna1 = g.Key,
                    Columna2 = g.Count().ToString(),
                    Columna3 = g.Sum(p => p.Monto).ToString("N2"),
                    Columna4 = g.Average(p => p.Monto).ToString("N2"),
                    Columna5 = (total > 0 ? g.Sum(p => p.Monto) * 100 / total : 0).ToString("N2") + "%",
                    Columna6 = g.Max(p => p.Fecha).ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Columna3));
        }

        public List<ReporteFilaDTO> ObtenerActividadHoraria(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerPedidosEnRango(filtro)
                .Where(p => p.Estado != PedidoBE.EstadoCancelado)
                .GroupBy(p => p.FechaHora.Hour)
                .Select(g =>
                {
                    var clientes = g.Select(ObtenerClaveCliente)
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .Distinct()
                        .Count();
                    var total = g.Sum(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0);

                    return new ReporteFilaDTO
                    {
                        Columna1 = $"{g.Key:00}:00 - {g.Key:00}:59",
                        Columna2 = clientes.ToString(),
                        Columna3 = g.Count().ToString(),
                        Columna4 = g.Sum(p => p.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                        Columna5 = total.ToString("N2"),
                        Columna6 = (g.Any() ? total / g.Count() : 0).ToString("N2")
                    };
                })
                .ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Columna5));
        }

        public List<ReporteFilaDTO> ObtenerReservasPorPeriodo(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var reservas = ObtenerReservasEnRango(filtro);

            var filas = reservas
                .GroupBy(r => new { r.FechaHora.Year, r.FechaHora.Month })
                .Select(g => new ReporteFilaDTO
                {
                    Columna1 = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MM/yyyy"),
                    Columna2 = g.Count().ToString(),
                    Columna3 = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoConfirmada, StringComparison.OrdinalIgnoreCase)).ToString(),
                    Columna4 = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoPendiente, StringComparison.OrdinalIgnoreCase)).ToString(),
                    Columna5 = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase)).ToString(),
                    Columna6 = g.Select(r => r.Cliente?.Id ?? 0).Where(id => id > 0).Distinct().Count().ToString(),
                    Columna7 = (g.Any() ? g.Average(r => r.CantidadPersonas) : 0).ToString("N2")
                })
                .ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Columna2));
        }

        public void ExportarCsv(string ruta, ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var resumen = ObtenerResumen(filtro);
            var filas = new List<string[]>
            {
                new[] { "Resumen" },
                new[] { "Desde", filtro.Desde.ToString("dd/MM/yyyy"), "Hasta", filtro.Hasta.ToString("dd/MM/yyyy") },
                new[] { "Estado", filtro.EstadoFactura, "Medio de pago", filtro.MetodoPago, "Cliente", ObtenerDescripcionCliente(filtro.ClienteId) },
                new[] { "Indicador", "Valor" },
                new[] { "Total facturado", resumen.TotalFacturado.ToString("N2") },
                new[] { "Total cobrado", resumen.TotalCobrado.ToString("N2") },
                new[] { "Total pendiente", resumen.TotalPendiente.ToString("N2") },
                new[] { "Facturas", resumen.CantidadFacturas.ToString() },
                new[] { "Facturas pagadas", resumen.FacturasPagadas.ToString() },
                new[] { "Facturas pendientes", resumen.FacturasPendientes.ToString() },
                new[] { "Pedidos activos", resumen.PedidosActivos.ToString() },
                new[] { "Pedidos completados", resumen.PedidosCompletados.ToString() },
                new[] { "Stock bajo", resumen.StockBajo.ToString() },
                new[] { "Ordenes pendientes", resumen.OrdenesPendientes.ToString() },
                new[] { "Ordenes recibidas", resumen.OrdenesRecibidas.ToString() },
                new string[0],
                new[] { "Facturacion" },
                new[] { "Factura", "Cliente", "Pedido", "Subtotal", "Descuento", "Total", "Cobrado", "Pendiente", "Estado", "Fecha" }
            };

            filas.AddRange(ObtenerFacturacion(filtro).Select(r => new[]
            {
                r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5, r.Columna6, r.Columna7, r.Columna8, r.Columna9, r.Columna10
            }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Pedidos por estado" });
            filas.Add(new[] { "Estado", "Pedidos", "Items", "Total", "Ticket promedio", "Ultimo" });
            filas.AddRange(ObtenerPedidosPorEstado(filtro).Select(r => new[] { r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5, r.Columna6 }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Estado del stock" });
            filas.Add(new[] { "Insumo", "Actual", "Minimo", "Diferencia", "Unidad", "Costo unitario", "Valorizado", "Estado" });
            filas.AddRange(ObtenerStockDetalle(filtro).Select(r => new[] { r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5, r.Columna6, r.Columna7, r.Columna8 }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Reposición" });
            filas.Add(new[] { "Orden", "Proveedor", "Estado", "Total", "Unidades", "Insumos", "Fecha" });
            filas.AddRange(ObtenerCompras(filtro).Select(r => new[] { r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5, r.Columna6, r.Columna7 }));

            AgregarSeccion(filas, "Platos mas consumidos", new[] { "Plato", "Unidades", "Ingresos", "Precio promedio", "% ventas" }, ObtenerProductosVendidosDetalle(filtro));
            AgregarSeccion(filas, "Rentabilidad estimada", new[] { "Producto", "Unidades", "Ingresos", "Costo unitario", "Costo total", "Margen", "% margen", "Estado" }, ObtenerRentabilidadProductos(filtro));
            AgregarSeccion(filas, "Clientes", new[] { "Cliente", "Facturas", "Comprado", "Cobrado", "Pendiente", "Ticket promedio", "Ultima compra", "Contacto" }, ObtenerClientesDetalle(filtro));
            AgregarSeccion(filas, "Cobros por medio", new[] { "Medio", "Operaciones", "Cobrado", "Promedio", "% cobros", "Ultimo pago" }, ObtenerPagosPorMetodo(filtro));
            AgregarSeccion(filas, "Actividad horaria", new[] { "Horario", "Clientes", "Pedidos", "Items", "Ventas", "Ticket promedio" }, ObtenerActividadHoraria(filtro));
            AgregarSeccion(filas, "Reservas por mes", new[] { "Periodo", "Reservas", "Confirmadas", "Pendientes", "Canceladas", "Clientes", "Promedio personas" }, ObtenerReservasPorPeriodo(filtro));

            _csvExportadorService.Guardar(ruta, filas);
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorFecha(DateTime desde, DateTime hasta)
        {
            return ObtenerVentasPorFecha(CrearFiltro(desde, hasta));
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorFecha(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var puntos = ObtenerFacturasFiltradas(filtro)
                .GroupBy(f => f.Fecha.Date)
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key.ToString("dd/MM"),
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count(),
                    Fecha = g.Key
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesTop(DateTime desde, DateTime hasta, int limite = 10)
        {
            var filtro = CrearFiltro(desde, hasta);
            filtro.Limite = limite;
            return ObtenerClientesTop(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerClientesTop(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var puntos = ObtenerFacturasFiltradas(filtro)
                .GroupBy(f => f.Cliente?.Nombre ?? "Consumidor final")
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count()
                });

            return AplicarLimite(OrdenarPuntos(puntos, filtro.Orden), filtro.Limite).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProductosMasVendidos(DateTime desde, DateTime hasta, int limite = 10)
        {
            var filtro = CrearFiltro(desde, hasta);
            filtro.Limite = limite;
            return ObtenerProductosMasVendidos(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerProductosMasVendidos(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            return AplicarLimite(
                    OrdenarPuntos(ObtenerProductosVendidos(filtro), filtro.Orden, true),
                    filtro.Limite)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProveedoresTop(DateTime desde, DateTime hasta, int limite = 10)
        {
            var filtro = CrearFiltro(desde, hasta);
            filtro.Limite = limite;
            return ObtenerProveedoresTop(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerProveedoresTop(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var puntos = ObtenerOrdenesEnRango(filtro)
                .GroupBy(o => o.Proveedor?.Nombre ?? "Sin proveedor")
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(o => (decimal)(o.Detalles?.Sum(d => d.PrecioTotal) ?? 0)),
                    Cantidad = g.Count()
                });

            return AplicarLimite(OrdenarPuntos(puntos, filtro.Orden), filtro.Limite).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorCategoria(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var items = ObtenerItemsBase();
            var puntos = ObtenerProductosVendidos(filtro)
                .GroupBy(producto =>
                {
                    var item = items.FirstOrDefault(i => CoincideNombre(i.Nombre, producto.Etiqueta));
                    return string.IsNullOrWhiteSpace(item?.Tipo) ? "Sin categoría" : item.Tipo;
                })
                .Select(grupo => new DashboardPuntoDTO
                {
                    Etiqueta = grupo.Key,
                    Valor = grupo.Sum(p => p.Valor),
                    Cantidad = grupo.Sum(p => p.Cantidad)
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesPorHorario(DateTime desde, DateTime hasta)
        {
            return ObtenerClientesPorHorario(CrearFiltro(desde, hasta));
        }

        public List<DashboardPuntoDTO> ObtenerClientesPorHorario(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var puntos = ObtenerPedidosEnRango(filtro)
                .Where(p => p.Estado != PedidoBE.EstadoCancelado)
                .GroupBy(p => p.FechaHora.Hour)
                .Select(g =>
                {
                    var cantidadClientes = g
                        .Select(ObtenerClaveCliente)
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .Distinct()
                        .Count();

                    if (cantidadClientes == 0)
                        cantidadClientes = g.Count();

                    return new DashboardPuntoDTO
                    {
                        Etiqueta = $"{g.Key:00}:00",
                        Cantidad = cantidadClientes,
                        Valor = cantidadClientes,
                        Orden = g.Key
                    };
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        private List<DashboardPuntoDTO> ObtenerProductosVendidos(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);

            if (_productosVendidosCache != null)
                return _productosVendidosCache;

            _productosVendidosCache = _facturasFiltradasCache
                .SelectMany(ObtenerDetallesVendidos)
                .Where(d => !string.IsNullOrWhiteSpace(d.Etiqueta))
                .GroupBy(d => d.Etiqueta)
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(d => d.Valor),
                    Cantidad = g.Sum(d => d.Cantidad)
                })
                .ToList();

            return _productosVendidosCache;
        }

        private static IEnumerable<DashboardPuntoDTO> ObtenerDetallesVendidos(FacturaBE factura)
        {
            if (factura.Detalles?.Any() == true)
            {
                return factura.Detalles.Select(d => new DashboardPuntoDTO
                {
                    Etiqueta = d.Descripcion,
                    Valor = d.Subtotal,
                    Cantidad = d.Cantidad
                });
            }

            if (factura.Pedido?.Detalles?.Any() == true)
            {
                return factura.Pedido.Detalles
                    .Where(d => d.Item != null)
                    .Select(d => new DashboardPuntoDTO
                    {
                        Etiqueta = d.Item.Nombre,
                        Valor = (decimal)d.PrecioTotal,
                        Cantidad = d.Cantidad
                    });
            }

            return Enumerable.Empty<DashboardPuntoDTO>();
        }

        private static string ObtenerClaveCliente(PedidoBE pedido)
        {
            if (pedido?.Cliente == null)
                return string.Empty;

            return pedido.Cliente.Id > 0
                ? pedido.Cliente.Id.ToString()
                : pedido.Cliente.Nombre;
        }

        private static bool CoincideNombre(string primero, string segundo)
        {
            if (string.IsNullOrWhiteSpace(primero) || string.IsNullOrWhiteSpace(segundo))
                return false;

            return string.Equals(primero, segundo, StringComparison.OrdinalIgnoreCase)
                || primero.IndexOf(segundo, StringComparison.OrdinalIgnoreCase) >= 0
                || segundo.IndexOf(primero, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static IEnumerable<RentabilidadProductoDTO> OrdenarRentabilidad(
            IEnumerable<RentabilidadProductoDTO> rentabilidades,
            ReporteOrden orden)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return rentabilidades.OrderByDescending(r => r.TieneCosto).ThenBy(r => r.Margen);
                case ReporteOrden.AlfabeticoAZ:
                    return rentabilidades.OrderBy(r => r.Producto);
                case ReporteOrden.AlfabeticoZA:
                    return rentabilidades.OrderByDescending(r => r.Producto);
                default:
                    return rentabilidades.OrderByDescending(r => r.TieneCosto).ThenByDescending(r => r.Margen);
            }
        }

        private static string ObtenerEstadoMargen(RentabilidadProductoDTO rentabilidad)
        {
            if (!rentabilidad.TieneCosto)
                return "Sin receta/costo";
            if (rentabilidad.PorcentajeMargen < 0)
                return "Margen negativo";
            if (rentabilidad.PorcentajeMargen < 25)
                return "Margen bajo";
            return "Saludable";
        }

        private List<FacturaBE> ObtenerFacturasFiltradas(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _facturasFiltradasCache;
        }

        private static bool CoincideCliente(FacturaBE factura, int clienteId)
        {
            return clienteId <= 0 || factura?.Cliente?.Id == clienteId;
        }

        private bool CoincideEstado(FacturaBE factura, string estado)
        {
            return string.IsNullOrWhiteSpace(estado)
                || string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase)
                || string.Equals(_facturaBLL.ObtenerEstadoPago(factura), estado, StringComparison.OrdinalIgnoreCase);
        }

        private static bool CoincideMetodo(PagoBE pago, string metodo)
        {
            return string.IsNullOrWhiteSpace(metodo)
                || string.Equals(metodo, "Todos", StringComparison.OrdinalIgnoreCase)
                || string.Equals(pago?.MetodoPago?.Nombre, metodo, StringComparison.OrdinalIgnoreCase);
        }

        private static List<FacturaBE> OrdenarFacturas(IEnumerable<FacturaBE> facturas, ReporteOrden orden)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return facturas.OrderBy(f => f.Total).ToList();
                case ReporteOrden.AlfabeticoAZ:
                    return facturas.OrderBy(f => f.Cliente?.Nombre ?? string.Empty).ToList();
                case ReporteOrden.AlfabeticoZA:
                    return facturas.OrderByDescending(f => f.Cliente?.Nombre ?? string.Empty).ToList();
                default:
                    return facturas.OrderByDescending(f => f.Total).ToList();
            }
        }

        private static List<OrdenCompraBE> OrdenarOrdenes(IEnumerable<OrdenCompraBE> ordenes, ReporteOrden orden)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return ordenes.OrderBy(o => o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToList();
                case ReporteOrden.AlfabeticoAZ:
                    return ordenes.OrderBy(o => o.Proveedor?.Nombre ?? string.Empty).ToList();
                case ReporteOrden.AlfabeticoZA:
                    return ordenes.OrderByDescending(o => o.Proveedor?.Nombre ?? string.Empty).ToList();
                default:
                    return ordenes.OrderByDescending(o => o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToList();
            }
        }

        private static IEnumerable<DashboardPuntoDTO> OrdenarPuntos(
            IEnumerable<DashboardPuntoDTO> puntos,
            ReporteOrden orden,
            bool porCantidad = false)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return porCantidad
                        ? puntos.OrderBy(p => p.Cantidad).ThenBy(p => p.Valor)
                        : puntos.OrderBy(p => p.Valor).ThenBy(p => p.Cantidad);
                case ReporteOrden.AlfabeticoAZ:
                    return puntos.OrderBy(p => p.Etiqueta);
                case ReporteOrden.AlfabeticoZA:
                    return puntos.OrderByDescending(p => p.Etiqueta);
                default:
                    return porCantidad
                        ? puntos.OrderByDescending(p => p.Cantidad).ThenByDescending(p => p.Valor)
                        : puntos.OrderByDescending(p => p.Valor).ThenByDescending(p => p.Cantidad);
            }
        }

        private static List<ReporteFilaDTO> OrdenarFilas(
            IEnumerable<ReporteFilaDTO> filas,
            ReporteOrden orden,
            Func<ReporteFilaDTO, decimal> valor)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return filas.OrderBy(valor).ToList();
                case ReporteOrden.AlfabeticoAZ:
                    return filas.OrderBy(f => f.Columna1).ToList();
                case ReporteOrden.AlfabeticoZA:
                    return filas.OrderByDescending(f => f.Columna1).ToList();
                default:
                    return filas.OrderByDescending(valor).ToList();
            }
        }

        private static IEnumerable<DashboardPuntoDTO> AplicarLimite(IEnumerable<DashboardPuntoDTO> puntos, int limite)
        {
            return limite == int.MaxValue ? puntos : puntos.Take(limite);
        }

        private static void AgregarSeccion(
            ICollection<string[]> destino,
            string titulo,
            string[] encabezados,
            IEnumerable<ReporteFilaDTO> filas)
        {
            destino.Add(new string[0]);
            destino.Add(new[] { titulo });
            destino.Add(encabezados);

            foreach (var fila in filas)
            {
                destino.Add(new[]
                {
                    fila.Columna1, fila.Columna2, fila.Columna3, fila.Columna4, fila.Columna5,
                    fila.Columna6, fila.Columna7, fila.Columna8, fila.Columna9, fila.Columna10
                }.Take(encabezados.Length).ToArray());
            }
        }

        private static decimal ParseDecimal(string valor)
        {
            if (decimal.TryParse(valor, NumberStyles.Number, CultureInfo.CurrentCulture, out var numero))
                return numero;

            return decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out numero)
                ? numero
                : 0;
        }

        private static ReporteFiltroDTO CrearFiltro(DateTime desde, DateTime hasta)
        {
            return new ReporteFiltroDTO
            {
                Desde = desde,
                Hasta = hasta,
                ClienteId = 0,
                EstadoFactura = "Todos",
                MetodoPago = "Todos",
                Orden = ReporteOrden.MayorAMenor,
                Limite = int.MaxValue
            };
        }

        private static ReporteFiltroDTO NormalizarFiltro(ReporteFiltroDTO filtro)
        {
            filtro = filtro ?? CrearFiltro(DateTime.MinValue, DateTime.MaxValue);

            if (filtro.Desde > filtro.Hasta)
            {
                var auxiliar = filtro.Desde;
                filtro.Desde = filtro.Hasta;
                filtro.Hasta = auxiliar;
            }

            filtro.EstadoFactura = string.IsNullOrWhiteSpace(filtro.EstadoFactura) ? "Todos" : filtro.EstadoFactura;
            filtro.MetodoPago = string.IsNullOrWhiteSpace(filtro.MetodoPago) ? "Todos" : filtro.MetodoPago;
            filtro.Limite = filtro.Limite <= 0 ? int.MaxValue : filtro.Limite;
            return filtro;
        }

        private List<PedidoBE> ObtenerPedidosEnRango(DateTime desde, DateTime hasta)
        {
            return ObtenerPedidosBase()
                .Where(p => EstaEnRango(p.FechaHora, desde, hasta))
                .ToList();
        }

        private List<PedidoBE> ObtenerPedidosEnRango(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _pedidosFiltradosCache;
        }

        private List<OrdenCompraBE> ObtenerOrdenesEnRango(DateTime desde, DateTime hasta)
        {
            return ObtenerOrdenesBase()
                .Where(o => EstaEnRango(o.Fecha, desde, hasta))
                .ToList();
        }

        private List<OrdenCompraBE> ObtenerOrdenesEnRango(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _ordenesFiltradasCache;
        }

        private List<ReservaBE> ObtenerReservasEnRango(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _reservasFiltradasCache;
        }

        private string ObtenerDescripcionCliente(int clienteId)
        {
            if (clienteId <= 0)
                return "Todos";

            return ObtenerClientesBase()
                .FirstOrDefault(c => c.Id == clienteId)?.Nombre ?? "N/D";
        }

        private List<FacturaBE> ObtenerFacturasActivasBase()
        {
            if (_facturasActivasCache == null)
                _facturasActivasCache = _facturaBLL.ObtenerActivas();

            return _facturasActivasCache;
        }

        private List<PedidoBE> ObtenerPedidosBase()
        {
            if (_pedidosCache == null)
                _pedidosCache = _pedidoBLL.ObtenerTodos();

            return _pedidosCache;
        }

        private List<ClienteBE> ObtenerClientesBase()
        {
            if (_clientesCache == null)
                _clientesCache = _clienteBLL.ObtenerTodos();

            return _clientesCache;
        }

        private List<InsumoBE> ObtenerInsumosBase()
        {
            if (_insumosCache == null)
                _insumosCache = _insumoBLL.ObtenerTodos();

            return _insumosCache;
        }

        private List<OrdenCompraBE> ObtenerOrdenesBase()
        {
            if (_ordenesCache == null)
                _ordenesCache = _ordenCompraBLL.ObtenerTodos();

            return _ordenesCache;
        }

        private List<ReservaBE> ObtenerReservasBase()
        {
            if (_reservasCache == null)
                _reservasCache = _reservaBLL.ObtenerTodas();

            return _reservasCache;
        }

        private List<RecetaBE> ObtenerRecetasBase()
        {
            if (_recetasCache == null)
                _recetasCache = _recetaBLL.ObtenerTodas();

            return _recetasCache;
        }

        private List<ItemMenuBE> ObtenerItemsBase()
        {
            if (_itemsCache == null)
                _itemsCache = _itemMenuBLL.ObtenerTodos();

            return _itemsCache;
        }

        private void AsegurarDatosFiltrados(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var claveFiltro = CrearClaveFiltro(filtro);

            if (string.Equals(_ultimaClaveFiltro, claveFiltro, StringComparison.Ordinal))
                return;

            _ultimaClaveFiltro = claveFiltro;
            _productosVendidosCache = null;

            _facturasFiltradasCache = ObtenerFacturasActivasBase()
                .Where(f => EstaEnRango(f.Fecha, filtro.Desde, filtro.Hasta))
                .Where(f => CoincideCliente(f, filtro.ClienteId))
                .Where(f => CoincideEstado(f, filtro.EstadoFactura))
                .Where(f => string.Equals(filtro.MetodoPago, "Todos", StringComparison.OrdinalIgnoreCase)
                    || (f.Pagos?.Any(p => CoincideMetodo(p, filtro.MetodoPago)) ?? false))
                .ToList();

            _pedidosFiltradosCache = ObtenerPedidosBase()
                .Where(p => EstaEnRango(p.FechaHora, filtro.Desde, filtro.Hasta))
                .Where(p => filtro.ClienteId <= 0 || p.Cliente?.Id == filtro.ClienteId)
                .ToList();

            _ordenesFiltradasCache = ObtenerOrdenesBase()
                .Where(o => EstaEnRango(o.Fecha, filtro.Desde, filtro.Hasta))
                .ToList();

            _reservasFiltradasCache = ObtenerReservasBase()
                .Where(r => EstaEnRango(r.FechaHora, filtro.Desde, filtro.Hasta))
                .Where(r => filtro.ClienteId <= 0 || r.Cliente?.Id == filtro.ClienteId)
                .ToList();
        }

        private static string CrearClaveFiltro(ReporteFiltroDTO filtro)
        {
            return string.Join("|",
                filtro.Desde.Date.Ticks,
                filtro.Hasta.Date.Ticks,
                filtro.ClienteId,
                (filtro.EstadoFactura ?? "Todos").Trim().ToUpperInvariant(),
                (filtro.MetodoPago ?? "Todos").Trim().ToUpperInvariant());
        }

        private static bool EstaEnRango(DateTime fecha, DateTime desde, DateTime hasta)
        {
            var desdeNormalizado = desde == DateTime.MinValue ? DateTime.MinValue : desde.Date;
            var hastaNormalizado = hasta == DateTime.MaxValue ? DateTime.MaxValue : hasta.Date.AddDays(1).AddTicks(-1);

            return fecha >= desdeNormalizado && fecha <= hastaNormalizado;
        }

        private class RentabilidadProductoDTO
        {
            public string Producto { get; set; }
            public int Unidades { get; set; }
            public decimal Ingresos { get; set; }
            public bool TieneCosto { get; set; }
            public decimal CostoUnitario { get; set; }
            public decimal CostoTotal { get; set; }
            public decimal Margen { get; set; }
            public decimal PorcentajeMargen { get; set; }
        }
    }

    public class ReporteResumenDTO
    {
        public decimal TotalFacturado { get; set; }
        public decimal TotalCobrado { get; set; }
        public decimal TotalPendiente { get; set; }
        public int CantidadFacturas { get; set; }
        public int FacturasPagadas { get; set; }
        public int FacturasPendientes { get; set; }
        public int PedidosActivos { get; set; }
        public int PedidosCompletados { get; set; }
        public int StockBajo { get; set; }
        public int OrdenesPendientes { get; set; }
        public int OrdenesRecibidas { get; set; }
    }

    public class ReporteFilaDTO
    {
        public string Columna1 { get; set; }
        public string Columna2 { get; set; }
        public string Columna3 { get; set; }
        public string Columna4 { get; set; }
        public string Columna5 { get; set; }
        public string Columna6 { get; set; }
        public string Columna7 { get; set; }
        public string Columna8 { get; set; }
        public string Columna9 { get; set; }
        public string Columna10 { get; set; }
    }

    public class DashboardPuntoDTO
    {
        public string Etiqueta { get; set; }
        public decimal Valor { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public int Orden { get; set; }
    }

    public class ReporteFiltroDTO
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public int ClienteId { get; set; }
        public string EstadoFactura { get; set; }
        public string MetodoPago { get; set; }
        public ReporteOrden Orden { get; set; }
        public int Limite { get; set; } = 10;
    }

    public enum ReporteOrden
    {
        MayorAMenor,
        MenorAMayor,
        AlfabeticoAZ,
        AlfabeticoZA
    }
}
