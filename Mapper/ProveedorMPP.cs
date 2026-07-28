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

        public void Crear(ProveedorBE proveedor) => _repo.Alta(proveedor);
        public void Actualizar(ProveedorBE proveedor) => _repo.Modificacion(proveedor);
        public void Eliminar(int id) => _repo.Baja(id);
        public ProveedorBE ObtenerPorId(int id) => _repo.ObtenerPorId(id);
        public List<ProveedorBE> ObtenerTodos() => _repo.ObtenerTodos();
    }
}
