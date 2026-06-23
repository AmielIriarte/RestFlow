using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ProveedorMPP
    {
        private readonly XmlRepository<BEProveedor> _repository;

        public ProveedorMPP()
        {
            _repository = new XmlRepository<BEProveedor>();
        }

        public void Crear(BEProveedor proveedor) => _repository.Add(proveedor);
        public void Actualizar(BEProveedor proveedor) => _repository.Update(proveedor);
        public void Eliminar(int id) => _repository.Delete(id);
        public BEProveedor ObtenerPorId(int id) => _repository.GetById(id);
        public List<BEProveedor> ObtenerTodos() => _repository.GetAll();
    }
}
