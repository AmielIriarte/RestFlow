using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CTRL_UI
{
    /// <summary>
    /// Clase DTO que representa un resumen de datos para un reporte, incluyendo totales y cantidades de facturas, pedidos y stock
    /// </summary>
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

    /// <summary>
    /// Clase DTO que representa una fila de un reporte, con 10 columnas de datos como máximo
    /// </summary>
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
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public int ClienteId { get; set; }
        public string EstadoFactura { get; set; }
        public string MetodoPago { get; set; }
        public ReporteOrden Orden { get; set; }
        public int Limite { get; set; } = 10;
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
