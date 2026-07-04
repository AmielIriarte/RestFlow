using System;
using System.Collections.Generic;
using BE;
using Mapper;

namespace BLL
{
    public class ProveedorBLL
    {
        private readonly ProveedorMPP _proveedorMPP;
        private readonly BitacoraBLL _bitacoraBLL;

        public ProveedorBLL()
        {
            _proveedorMPP = new ProveedorMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<ProveedorBE> ObtenerTodos()
        {
            return _proveedorMPP.ObtenerTodos();
        }

        public ProveedorBE ObtenerPorId(int proveedorId)
        {
            return _proveedorMPP.ObtenerPorId(proveedorId);
        }

        public void Crear(ProveedorBE proveedor, int usuarioId)
        {
            Validar(proveedor);
            _proveedorMPP.Crear(proveedor);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Proveedor", proveedor.Nombre);
        }

        public void Actualizar(ProveedorBE proveedor, int usuarioId)
        {
            Validar(proveedor);
            _proveedorMPP.Actualizar(proveedor);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Proveedor", proveedor.Nombre);
        }

        public void Eliminar(int proveedorId, int usuarioId)
        {
            _proveedorMPP.Eliminar(proveedorId);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Proveedor", $"Id {proveedorId}");
        }

        private static void Validar(ProveedorBE proveedor)
        {
            if (proveedor == null)
                throw new InvalidOperationException("Proveedor inválido.");

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new InvalidOperationException("Nombre requerido.");

            if (string.IsNullOrWhiteSpace(proveedor.Telefono))
                throw new InvalidOperationException("Teléfono requerido.");

            if (string.IsNullOrWhiteSpace(proveedor.Email))
                throw new InvalidOperationException("Email requerido.");
        }
    }
}
