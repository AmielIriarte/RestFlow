using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class OrdenCompraMPP
    {
        private readonly XmlManager<OrdenCompraBE> _repository;

        public void Crear(OrdenCompraBE orden) => _repository.Alta(orden);
        public void Actualizar(OrdenCompraBE orden) => _repository.Modificacion(orden);
        //public void Eliminar(int id) => _repository.Baja(id);
        public OrdenCompraBE ObtenerPorId(int id) => _repository.ObtenerPorId(id);
        public List<OrdenCompraBE> ObtenerTodos() => _repository.ObtenerTodos();
        public OrdenCompraMPP()
        {
            _repository = new XmlManager<OrdenCompraBE>();
        }
    }
}
