using BE;
using BLL;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlReportes
    {
        private readonly ReportesBLL _reportesBLL;
        private readonly ClienteBLL _clienteBLL;
        private List<ClienteBE> _clientesTemp = null;

        public CtrlReportes()
        {
            _reportesBLL = new ReportesBLL();
            _clienteBLL = new ClienteBLL();
        }

        public List<ClienteBE> ObtenerClientesDisponibles()
        {
            return ObtenerClientesBase().OrderBy(c => c.Nombre).Select(
                c => new ClienteBE() { Id = c.Id, Nombre = c.Nombre, Email = c.Email }).ToList();
        }

        public DashboardResumenDTO ObtenerResumenKPIs(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerResumenKPIs(filtro);
        }

        public object ObtenerFacturacion(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerFacturacion(filtro);
        }

        public object ObtenerPedidosPorEstado(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerPedidosPorEstado(filtro);
        }

        public object ObtenerStockDetalle(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerStockDetalle(filtro);
        }

        public object ObtenerCompras(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerCompras(filtro);
        }

        public object ObtenerProductosVendidosDetalle(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerProductosVendidosDetalle(filtro);
        }

        public object ObtenerRentabilidadProductos(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerRentabilidadProductos(filtro);
        }

        public object ObtenerClientesDetalle(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerClientesDetalle(filtro);
        }

        public object ObtenerPagosPorMetodo(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerPagosPorMetodo(filtro);
        }

        public object ObtenerActividadHoraria(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerActividadHoraria(filtro);
        }

        public object ObtenerReservasPorPeriodo(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerReservasPorPeriodo(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorFecha(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerVentasPorFecha(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerClientesTop(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerClientesTop(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerProductosMasVendidos(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerProductosMasVendidos(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerResumenRentabilidad(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerResumenRentabilidad(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorCategoria(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerVentasPorCategoria(filtro);
        }

        public List<DashboardPuntoDTO> ObtenerClientesPorHorario(ReporteFiltroDTO filtro)
        {
            return _reportesBLL.ObtenerClientesPorHorario(filtro);
        }

        private List<ClienteBE> ObtenerClientesBase()
        {
            if (_clientesTemp == null)
            {
                _clientesTemp = _clienteBLL.ObtenerTodos();
            }

            return _clientesTemp;
        }
    }
}
