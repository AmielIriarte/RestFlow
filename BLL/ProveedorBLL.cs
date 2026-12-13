using System;
using System.Collections.Generic;
using BE;
using Mapper;

namespace BLL
{
    public class ProveedorBLL
    {
        private readonly ProveedorMPP _proveedorMPP;

        public ProveedorBLL()
        {
            _proveedorMPP = new ProveedorMPP();
        }

        public List<ProveedorBE> ObtenerTodos()
        {
            return _proveedorMPP.ObtenerActivos();
        }

        public void Crear(ProveedorBE proveedor)
        {
            Validar(proveedor);
            proveedor.Activo = true;
            _proveedorMPP.Crear(proveedor);
        }

        public void Actualizar(ProveedorBE proveedor)
        {
            Validar(proveedor);
            _proveedorMPP.Actualizar(proveedor);
        }

        public void Eliminar(int proveedorId)
        {
            _proveedorMPP.Eliminar(proveedorId);
        }

        private void Validar(ProveedorBE proveedor)
        {
            if (proveedor == null)
            {
                throw new InvalidOperationException("Proveedor inválido.");
            }

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            {
                throw new InvalidOperationException("Nombre requerido.");
            }

            if (string.IsNullOrWhiteSpace(proveedor.Telefono))
            {
                throw new InvalidOperationException("Teléfono requerido.");
            }

            if (string.IsNullOrWhiteSpace(proveedor.Email))
            {
                throw new InvalidOperationException("Email requerido.");
            }

            var email = proveedor.Email.Trim();
            bool duplicado = _proveedorMPP.ObtenerActivos().Exists(
                p => p.Id != proveedor.Id &&
                string.Equals(p.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase));

            if (duplicado)
            {
                throw new InvalidOperationException("Proveedor con ese email ya existe.");
            }
        }
    }
}
