using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ProveedorMPP
    {
        private readonly IXmlRepoService<ProveedorBE> _repo;

        public ProveedorMPP()
        {
            _repo = new XmlRepoService<ProveedorBE>();
        }

        public void Crear(ProveedorBE proveedor)
        {
            _repo.Alta(proveedor);
        }
        public void Actualizar(ProveedorBE proveedor)
        {
            _repo.Modificar(proveedor);
        }
        public void Eliminar(int id)
        {
            ProveedorBE proveedor = _repo.ObtenerPorId(id);
            if (proveedor != null && proveedor.Activo)
            {
                proveedor.Activo = false;
                _repo.Modificar(proveedor);
            }
        }
        public ProveedorBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<ProveedorBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }
    }
}
