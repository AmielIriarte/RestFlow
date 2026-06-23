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
            var facturas = _facturaBLL.ObtenerActivas();
            var pedidos = _pedidoBLL.ObtenerTodos();
            var insumos = _insumoBLL.ObtenerTodos();
            var ordenes = _ordenCompraBLL.ObtenerTodos();

            return new ReporteResumenDTO
            {
                TotalFacturado = facturas.Sum(f => f.Total),
                TotalCobrado = facturas.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                TotalPendiente = facturas.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                CantidadFacturas = facturas.Count,
                FacturasPagadas = facturas.Count(f => _facturaBLL.ObtenerEstadoPago(f) == FacturaBE.EstadoPagada),
                FacturasPendientes = facturas.Count(f => _facturaBLL.CalcularSaldoPendiente(f) > 0),
                PedidosActivos = pedidos.Count(p => p.Estado != "Completado" && p.Estado != "Cancelado"),
                PedidosCompletados = pedidos.Count(p => p.Estado == "Completado"),
                StockBajo = insumos.Count(i => i.StockActual <= i.StockMinimo),
                OrdenesPendientes = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoPendiente),
                OrdenesRecibidas = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoRecibida)
            };
        }

        public List<ReporteFilaDTO> ObtenerFacturacion()
        {
            return _facturaBLL.ObtenerActivas()
                .OrderByDescending(f => f.Fecha)
                .Select(f => new ReporteFilaDTO
                {
                    Columna1 = f.Numero,
                    Columna2 = f.Cliente?.Nombre ?? "N/A",
                    Columna3 = f.Total.ToString("N2"),
                    Columna4 = _facturaBLL.CalcularTotalPagado(f).ToString("N2"),
                    Columna5 = _facturaBLL.CalcularSaldoPendiente(f).ToString("N2"),
                    Columna6 = _facturaBLL.ObtenerEstadoPago(f),
                    Columna7 = f.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();
        }

        public List<ReporteFilaDTO> ObtenerPedidosPorEstado()
        {
            return _pedidoBLL.ObtenerTodos()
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
            return _ordenCompraBLL.ObtenerTodos()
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
    }
}
