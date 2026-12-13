using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlOrdenesCompra
    {
        private readonly OrdenCompraBLL _ordenCompraBLL;
        private readonly ProveedorBLL _proveedorBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly UsuarioBE _usuarioLogueado;

        public CtrlOrdenesCompra()
        {
            _ordenCompraBLL = new OrdenCompraBLL();
            _proveedorBLL = new ProveedorBLL();
            _insumoBLL = new InsumoBLL();
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
        }

        public List<OrdenCompraBE> ObtenerTodos()
        {
            return _ordenCompraBLL.ObtenerTodos();
        }

        public string ObtenerDescripcionEstado(OrdenCompraBE orden)
        {
            return OrdenCompraBLL.ObtenerDescripcionEstado(orden);
        }

        public List<ProveedorBE> ObtenerProveedores()
        {
            return _proveedorBLL.ObtenerTodos();
        }

        public List<InsumoBE> ObtenerInsumos()
        {
            return _insumoBLL.ObtenerTodos().OrderBy(
                i => i.StockActual > i.StockMinimo).ThenBy(
                i => i.StockActual).ThenBy(i => i.Nombre).ToList();
        }

        public List<InsumoBE> ObtenerInsumosBajoStock()
        {
            return _insumoBLL.ObtenerTodos().Where(
                i => i.StockActual <= i.StockMinimo).OrderBy(
                i => i.StockActual).ToList();
        }

        /// <summary>
        /// Calcula la cantidad de insumo a solicitar en la orden de compra, basada en el stock mínimo y actual del insumo
        /// </summary>
        /// <param name="insumo"></param>
        /// <returns></returns>
        public int CalcularCantidadInsumo(InsumoBE insumo)
        {   // Calcula el doble del stock mínimo menos el stock actual, limitado entre 1 y 100
            return Math.Min(100, Math.Max(1, insumo.StockMinimo * 2 - insumo.StockActual));
        }

        public void AgregarDetalle(List<DetalleOrdenCompraBE> detalles, InsumoBE insumo, int cantidad, decimal precioUnitario)
        {
            _ordenCompraBLL.AgregarDetalle(detalles, insumo, cantidad, precioUnitario);
        }

        public decimal CalcularTotal(IEnumerable<DetalleOrdenCompraBE> detalles)
        {
            return _ordenCompraBLL.CalcularTotal(detalles);
        }

        public decimal CalcularPrecioUnitario(DetalleOrdenCompraBE detalle)
        {
            return _ordenCompraBLL.CalcularPrecioUnitario(detalle);
        }

        public void Crear(OrdenCompraBE orden)
        {
            _ordenCompraBLL.Crear(orden, _usuarioLogueado.Id);
        }

        public ResultadoNotificacionDTO Enviar(int ordenId)
        {
            ResultadoEmailBE resultado = _ordenCompraBLL.Enviar(ordenId, _usuarioLogueado.Id);
            return new ResultadoNotificacionDTO { Enviada = resultado.Enviado, Mensaje = resultado.Mensaje };
        }

        public void Recibir(int ordenId, IDictionary<int, int> cantidadesRecibidas)
        {
            _ordenCompraBLL.Recibir(ordenId, cantidadesRecibidas, _usuarioLogueado.Id);
        }

        public void Cancelar(int ordenId)
        {
            _ordenCompraBLL.Cancelar(ordenId, _usuarioLogueado.Id);
        }

        public void GenerarPdf(int ordenId, string ruta)
        {
            _ordenCompraBLL.GenerarPdf(ordenId, ruta);
        }
    }
}
