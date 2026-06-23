using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class OrdenCompraMPP
    {
        private readonly XmlRepository<OrdenCompraBE> _repository;

        public OrdenCompraMPP()
        {
            _repository = new XmlRepository<OrdenCompraBE>();
        }

        public void Crear(OrdenCompraBE orden) => _repository.Add(orden);
        public void Actualizar(OrdenCompraBE orden) => _repository.Update(orden);
        public void Eliminar(int id) => _repository.Delete(id);
        public OrdenCompraBE ObtenerPorId(int id) => _repository.GetById(id);
        public List<OrdenCompraBE> ObtenerTodos() => _repository.GetAll();
    }
}
