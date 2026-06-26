using System;
using System.Collections.Generic;
using System.Linq;
using BLL;
using BE;

namespace CTRL_UI
{
    public class CtrlReportes
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly PedidoBLL _pedidoBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly OrdenCompraBLL _ordenCompraBLL;

        public CtrlReportes()
        {
            _facturaBLL = new FacturaBLL();
            _pedidoBLL = new PedidoBLL();
            _insumoBLL = new InsumoBLL();
            _ordenCompraBLL = new OrdenCompraBLL();
        }

        public ReporteResumenDTO ObtenerResumen()
        {
            return ObtenerResumen(DateTime.MinValue, DateTime.MaxValue);
        }

        public ReporteResumenDTO ObtenerResumen(DateTime desde, DateTime hasta)
        {
            var facturas = ObtenerFacturasEnRango(desde, hasta);
            var pedidos = ObtenerPedidosEnRango(desde, hasta);
            var insumos = _insumoBLL.ObtenerTodos();
            var ordenes = ObtenerOrdenesEnRango(desde, hasta);

            return new ReporteResumenDTO
            {
                TotalFacturado = facturas.Sum(f => f.Total),
                TotalCobrado = facturas.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                TotalPendiente = facturas.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                CantidadFacturas = facturas.Count,
                FacturasPagadas = facturas.Count(f => _facturaBLL.ObtenerEstadoPago(f) == FacturaBE.EstadoPagada),
                FacturasPendientes = facturas.Count(f => _facturaBLL.CalcularSaldoPendiente(f) > 0),
                PedidosActivos = pedidos.Count(p => p.Estado != PedidoBE.EstadoCompletado && p.Estado != PedidoBE.EstadoCancelado),
                PedidosCompletados = pedidos.Count(p => p.Estado == PedidoBE.EstadoCompletado),
                StockBajo = insumos.Count(i => i.StockActual <= i.StockMinimo),
                OrdenesPendientes = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoPendiente),
                OrdenesRecibidas = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoRecibida)
            };
        }

        public List<ReporteFilaDTO> ObtenerFacturacion()
        {
            return ObtenerFacturacion(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerFacturacion(DateTime desde, DateTime hasta)
        {
            return ObtenerFacturasEnRango(desde, hasta)
                .OrderByDescending(f => f.Fecha)
                .Select(f => new ReporteFilaDTO
                {
                    Columna1 = f.Numero,
                    Columna2 = f.Cliente?.Nombre ?? "N/A",
                    Columna3 = f.Pedido?.Id > 0 ? f.Pedido.Id.ToString() : "Manual",
                    Columna4 = f.Total.ToString("N2"),
                    Columna5 = _facturaBLL.CalcularTotalPagado(f).ToString("N2"),
                    Columna6 = _facturaBLL.CalcularSaldoPendiente(f).ToString("N2"),
                    Columna7 = _facturaBLL.ObtenerEstadoPago(f),
                    Columna8 = f.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado()
        {
            return ObtenerPedidosPorEstado(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado(DateTime desde, DateTime hasta)
        {
            return ObtenerPedidosEnRango(desde, hasta)
                .GroupBy(p => p.Estado ?? "Sin estado")
                .Select(g => new ReporteFilaDTO
                {
                    Columna1 = g.Key,
                    Columna2 = g.Count().ToString(),
                    Columna3 = g.Sum(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2")
                })
                .OrderBy(r => r.Columna1)
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerStockBajo()
        {
            return _insumoBLL.ObtenerTodos()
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

        public List<ReporteFilaDTO> ObtenerCompras()
        {
            return ObtenerCompras(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<ReporteFilaDTO> ObtenerCompras(DateTime desde, DateTime hasta)
        {
            return ObtenerOrdenesEnRango(desde, hasta)
                .OrderByDescending(o => o.Fecha)
                .Select(o => new ReporteFilaDTO
                {
                    Columna1 = o.Id.ToString(),
                    Columna2 = o.Proveedor?.Nombre ?? "N/A",
                    Columna3 = o.EstadoDescripcion,
                    Columna4 = (o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2"),
                    Columna5 = o.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();
        }

        public void ExportarCsv(string ruta)
        {
            ExportarCsv(ruta, DateTime.MinValue, DateTime.MaxValue);
        }

        public void ExportarCsv(string ruta, DateTime desde, DateTime hasta)
        {
            var resumen = ObtenerResumen(desde, hasta);
            var filas = new List<string[]>
            {
                new[] { "Resumen" },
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
                new[] { "Factura", "Cliente", "Pedido", "Total", "Cobrado", "Pendiente", "Estado", "Fecha" }
            };

            filas.AddRange(ObtenerFacturacion(desde, hasta).Select(r => new[]
            {
                r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5, r.Columna6, r.Columna7, r.Columna8
            }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Pedidos por estado" });
            filas.Add(new[] { "Estado", "Cantidad", "Total" });
            filas.AddRange(ObtenerPedidosPorEstado(desde, hasta).Select(r => new[] { r.Columna1, r.Columna2, r.Columna3 }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Stock bajo" });
            filas.Add(new[] { "Insumo", "Actual", "Minimo", "Unidad", "Estado" });
            filas.AddRange(ObtenerStockBajo().Select(r => new[] { r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5 }));

            filas.Add(new string[0]);
            filas.Add(new[] { "Ordenes de compra" });
            filas.Add(new[] { "Orden", "Proveedor", "Estado", "Total", "Fecha" });
            filas.AddRange(ObtenerCompras(desde, hasta).Select(r => new[] { r.Columna1, r.Columna2, r.Columna3, r.Columna4, r.Columna5 }));

            CsvExportador.Guardar(ruta, filas);
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorFecha(DateTime desde, DateTime hasta)
        {
            return ObtenerFacturasEnRango(desde, hasta)
                .GroupBy(f => f.Fecha.Date)
                .OrderBy(g => g.Key)
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key.ToString("dd/MM"),
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count()
                })
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesTop(DateTime desde, DateTime hasta, int limite = 10)
        {
            return ObtenerFacturasEnRango(desde, hasta)
                .GroupBy(f => f.Cliente?.Nombre ?? "Consumidor final")
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count()
                })
                .OrderByDescending(p => p.Valor)
                .Take(limite)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProductosMasVendidos(DateTime desde, DateTime hasta, int limite = 10)
        {
            return ObtenerProductosVendidos(desde, hasta)
                .OrderByDescending(p => p.Cantidad)
                .ThenByDescending(p => p.Valor)
                .Take(limite)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProductosMenosVendidos(DateTime desde, DateTime hasta, int limite = 10)
        {
            return ObtenerProductosVendidos(desde, hasta)
                .OrderBy(p => p.Cantidad)
                .ThenBy(p => p.Valor)
                .Take(limite)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProveedoresTop(DateTime desde, DateTime hasta, int limite = 10)
        {
            return ObtenerOrdenesEnRango(desde, hasta)
                .GroupBy(o => o.Proveedor?.Nombre ?? "Sin proveedor")
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(o => (decimal)(o.Detalles?.Sum(d => d.PrecioTotal) ?? 0)),
                    Cantidad = g.Count()
                })
                .OrderByDescending(p => p.Valor)
                .Take(limite)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerFacturasPorEstado(DateTime desde, DateTime hasta)
        {
            return ObtenerFacturasEnRango(desde, hasta)
                .GroupBy(f => _facturaBLL.ObtenerEstadoPago(f))
                .Select(g => new DashboardPuntoDTO
                {
                    Etiqueta = g.Key,
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count()
                })
                .OrderByDescending(p => p.Cantidad)
                .ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesPorHorario(DateTime desde, DateTime hasta)
        {
            return ObtenerPedidosEnRango(desde, hasta)
                .Where(p => p.Estado != PedidoBE.EstadoCancelado)
                .GroupBy(p => p.FechaHora.Hour)
                .OrderBy(g => g.Key)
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
                        Valor = cantidadClientes
                    };
                })
                .ToList();
        }

        private List<DashboardPuntoDTO> ObtenerProductosVendidos(DateTime desde, DateTime hasta)
        {
            return ObtenerFacturasEnRango(desde, hasta)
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

        private List<FacturaBE> ObtenerFacturasEnRango(DateTime desde, DateTime hasta)
        {
            return _facturaBLL.ObtenerActivas()
                .Where(f => EstaEnRango(f.Fecha, desde, hasta))
                .ToList();
        }

        private List<PedidoBE> ObtenerPedidosEnRango(DateTime desde, DateTime hasta)
        {
            return _pedidoBLL.ObtenerTodos()
                .Where(p => EstaEnRango(p.FechaHora, desde, hasta))
                .ToList();
        }

        private List<OrdenCompraBE> ObtenerOrdenesEnRango(DateTime desde, DateTime hasta)
        {
            return _ordenCompraBLL.ObtenerTodos()
                .Where(o => EstaEnRango(o.Fecha, desde, hasta))
                .ToList();
        }

        private static bool EstaEnRango(DateTime fecha, DateTime desde, DateTime hasta)
        {
            var desdeNormalizado = desde == DateTime.MinValue ? DateTime.MinValue : desde.Date;
            var hastaNormalizado = hasta == DateTime.MaxValue ? DateTime.MaxValue : hasta.Date.AddDays(1).AddTicks(-1);

            return fecha >= desdeNormalizado && fecha <= hastaNormalizado;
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
    }

    public class DashboardPuntoDTO
    {
        public string Etiqueta { get; set; }
        public decimal Valor { get; set; }
        public int Cantidad { get; set; }
    }
}
