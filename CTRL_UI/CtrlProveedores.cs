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

        public CtrlProveedores()
            : this(SesionUsuario.UsuarioActual)
        {
        }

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
            ValidarPermiso(PermisosSistemaBE.AbmProveedores, "No tienes permiso para registrar proveedores.");
            _proveedorBLL.Crear(proveedor, _usuarioLogueado.Id);
        }

        public void Actualizar(ProveedorBE proveedor)
        {
            ValidarPermiso(PermisosSistemaBE.AbmProveedores, "No tienes permiso para modificar proveedores.");
            _proveedorBLL.Actualizar(proveedor, _usuarioLogueado.Id);
        }

        public void Eliminar(int proveedorId)
        {
            ValidarPermiso(PermisosSistemaBE.AbmProveedores, "No tienes permiso para eliminar proveedores.");
            _proveedorBLL.Eliminar(proveedorId, _usuarioLogueado.Id);
        }

        public bool TieneAlguno(params string[] permisos)
        {
            foreach (var permiso in permisos)
            {
                if (UsuarioBLL.TienePermiso(_usuarioLogueado, permiso))
                    return true;
            }

            return false;
        }

        private void ValidarPermiso(string permiso, string mensajeError)
        {
            if (!TieneAlguno(permiso))
                throw new InvalidOperationException(mensajeError);
        }
    }
}
