using System;

namespace BE
{
    /// <summary>
    /// Clase DTO que representa un resumen de datos para el dashboard, incluyendo totales y cantidades de facturas,
    /// pedidos y stock. Tienen la información para cargar los KPIs del dashboard
    /// </summary>
    public class DashboardResumenDTO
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

    /// <summary>
    /// Clase DTO que representa un punto de datos en un dashboard, con una etiqueta, valor, cantidad, fecha y orden
    /// </summary>
    public class DashboardPuntoDTO
    {
        public string Etiqueta { get; set; }
        public decimal Valor { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public int Orden { get; set; }
    }

    /// <summary>
    /// Clase DTO que representa los filtros para generar un reporte
    /// </summary>
    public class ReporteFiltroDTO
    {
        // Filtros para generar un reporte de facturas, pedidos, órdenes de compra y reservas
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        // Filtros para generar un reporte de facturas, pedidos y reservas
        public int ClienteId { get; set; }
        // Filtro para generar un reporte de facturas
        public string EstadoFactura { get; set; }
        // Filtro para generar un reporte de facturas y pagos
        public string MetodoPago { get; set; }
        // Filtros para mostrar la vista en un orden específico / recortar la cantidad de resultados mostrados
        public ReporteOrden Orden { get; set; }
        public int TopLimite { get; set; } = 10;
    }

    // Mapeo de ordenamiento para reportes
    public enum ReporteOrden
    {
        MayorAMenor,
        MenorAMayor,
        AlfabeticoAZ,
        AlfabeticoZA
    }
}
