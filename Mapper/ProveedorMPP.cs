using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ProveedorMPP
    {
        private readonly XmlManager<ProveedorBE> _repository;

        public ProveedorMPP()
        {
            _repository = new XmlManager<ProveedorBE>();
        }

        public void Crear(ProveedorBE proveedor) => _repository.Alta(proveedor);
        public void Actualizar(ProveedorBE proveedor) => _repository.Modificacion(proveedor);
        public void Eliminar(int id) => _repository.Baja(id);
        public ProveedorBE ObtenerPorId(int id) => _repository.ObtenerPorId(id);
        public List<ProveedorBE> ObtenerTodos() => _repository.ObtenerTodos();
    }
}
