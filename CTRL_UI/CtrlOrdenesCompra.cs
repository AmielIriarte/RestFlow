using System;
using System.Collections.Generic;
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

        public List<BEProveedor> ObtenerProveedores()
        {
            return _proveedorBLL.ObtenerTodos();
        }

        public List<InsumoBE> ObtenerInsumos()
        {
            return _insumoBLL.ObtenerTodos();
        }

        public void Crear(OrdenCompraBE orden)
        {
            orden.Administrador = new BEAdministrador(_usuarioLogueado.Id, _usuarioLogueado.Nombre, _usuarioLogueado.Telefono, _usuarioLogueado.Clave);
            _ordenCompraBLL.Crear(orden, _usuarioLogueado.Id);
        }

        public void Recibir(int ordenId)
        {
            _ordenCompraBLL.Recibir(ordenId, _usuarioLogueado.Id);
        }

        public void Cancelar(int ordenId)
        {
            _ordenCompraBLL.Cancelar(ordenId, _usuarioLogueado.Id);
        }
    }
}
