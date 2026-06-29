using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlProveedores
    {
        private readonly ProveedorBLL _proveedorBLL;
        private readonly UsuarioBE _usuarioLogueado;

        public CtrlProveedores(UsuarioBE usuarioLogueado)
        {
            _proveedorBLL = new ProveedorBLL();
            _usuarioLogueado = usuarioLogueado ?? throw new ArgumentNullException(nameof(usuarioLogueado));
        }

        public List<ProveedorBE> ObtenerTodos()
        {
            return _proveedorBLL.ObtenerTodos();
        }

        public void Crear(ProveedorBE proveedor)
        {
            _proveedorBLL.Crear(proveedor, _usuarioLogueado.Id);
        }

        public void Actualizar(ProveedorBE proveedor)
        {
            _proveedorBLL.Actualizar(proveedor, _usuarioLogueado.Id);
        }

        public void Eliminar(int proveedorId)
        {
            _proveedorBLL.Eliminar(proveedorId, _usuarioLogueado.Id);
        }
    }
}
