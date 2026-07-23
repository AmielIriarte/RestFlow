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
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlOrdenesCompra(UsuarioBE usuarioLogueado)
        {
            _ordenCompraBLL = new OrdenCompraBLL();
            _proveedorBLL = new ProveedorBLL();
            _insumoBLL = new InsumoBLL();
            _usuarioLogueado = usuarioLogueado ?? throw new ArgumentNullException(nameof(usuarioLogueado));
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
            return _insumoBLL.ObtenerTodos()
                .OrderBy(i => i.StockActual > i.StockMinimo)
                .ThenBy(i => i.StockActual)
                .ThenBy(i => i.Nombre)
                .ToList();
        }

        public List<InsumoBE> ObtenerInsumosBajoStock()
        {
            return _insumoBLL.ObtenerTodos()
                .Where(i => i.StockActual <= i.StockMinimo)
                .OrderBy(i => i.StockActual)
                .ToList();
        }

        public void Crear(OrdenCompraBE orden)
        {
            orden.Administrador = new AdministradorBE(_usuarioLogueado.Id, _usuarioLogueado.Nombre, _usuarioLogueado.Telefono, _usuarioLogueado.Clave);
            _ordenCompraBLL.Crear(orden, _usuarioLogueado.Id);
        }

        public ResultadoNotificacionDTO Enviar(int ordenId)
        {
            var resultado = _ordenCompraBLL.Enviar(ordenId, _usuarioLogueado.Id);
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
            _ordenCompraBLL.GenerarPdf(ordenId, ruta, _usuarioLogueado.Id);
        }
    }
}
