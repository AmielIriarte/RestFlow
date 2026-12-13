using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlProveedores
    {
        private readonly ProveedorBLL _proveedorBLL;

        public CtrlProveedores()
        {
            _proveedorBLL = new ProveedorBLL();
        }

        public List<ProveedorBE> ObtenerTodos()
        {
            return _proveedorBLL.ObtenerTodos();
        }

        public void Crear(ProveedorBE proveedor)
        {
            _proveedorBLL.Crear(proveedor);
        }

        public void Actualizar(ProveedorBE proveedor)
        {
            _proveedorBLL.Actualizar(proveedor);
        }

        public void Eliminar(int proveedorId)
        {
            _proveedorBLL.Eliminar(proveedorId);
        }
    }
}
