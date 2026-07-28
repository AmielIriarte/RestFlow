using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class OrdenCompraMPP
    {
        private readonly IXmlRepoService<OrdenCompraBE> _repo;

        public void Crear(OrdenCompraBE orden) => _repo.Alta(orden);
        public void Actualizar(OrdenCompraBE orden) => _repo.Modificacion(orden);
        //public void Eliminar(int id) => _repo.Baja(id);
        public OrdenCompraBE ObtenerPorId(int id) => _repo.ObtenerPorId(id);
        public List<OrdenCompraBE> ObtenerTodos() => _repo.ObtenerTodos();
        public OrdenCompraMPP()
        {
            _repo = new XmlRepoService<OrdenCompraBE>();
        }
    }
}
