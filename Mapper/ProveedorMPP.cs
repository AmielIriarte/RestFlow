using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ProveedorMPP
    {
        private readonly XmlRepository<ProveedorBE> _repository;

        public ProveedorMPP()
        {
            _repository = new XmlRepository<ProveedorBE>();
        }

        public void Crear(ProveedorBE proveedor) => _repository.Add(proveedor);
        public void Actualizar(ProveedorBE proveedor) => _repository.Update(proveedor);
        public void Eliminar(int id) => _repository.Delete(id);
        public ProveedorBE ObtenerPorId(int id) => _repository.GetById(id);
        public List<ProveedorBE> ObtenerTodos() => _repository.GetAll();
    }
}
