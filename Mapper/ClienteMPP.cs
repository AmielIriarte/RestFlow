using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ClienteMPP
    {
        private readonly IXmlRepoService<ClienteBE> _repo;

        public ClienteMPP()
        {
            _repo = new XmlRepoService<ClienteBE>();
        }

        public void Crear(ClienteBE cliente)
        {
            _repo.Alta(cliente);
        }
        public void Actualizar(ClienteBE cliente)
        {
            _repo.Modificacion(cliente);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }

        public ClienteBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<ClienteBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }
    }
}
