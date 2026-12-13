using System.Collections.Generic;
using System.Linq;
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
            _repo.Modificar(cliente);
        }

        public void Eliminar(int id)
        {
            ClienteBE cliente = _repo.ObtenerPorId(id);
            if (cliente != null && cliente.Activo)
            {
                cliente.Activo = false;
                _repo.Modificar(cliente);
            }
        }

        public ClienteBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<ClienteBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public List<ClienteBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }
    }
}
