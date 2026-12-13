using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class OrdenCompraMPP
    {
        private readonly IXmlRepoService<OrdenCompraBE> _repo;

        public void Crear(OrdenCompraBE orden)
        {
            _repo.Alta(orden);
        }
        public void Actualizar(OrdenCompraBE orden)
        {
            _repo.Modificar(orden);
        }

        public OrdenCompraBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }
        public List<OrdenCompraBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public OrdenCompraMPP()
        {
            _repo = new XmlRepoService<OrdenCompraBE>();
        }
    }
}
