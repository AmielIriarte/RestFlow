using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ClienteMPP
    {
        private readonly XmlManager<ClienteBE> _repository;

        public ClienteMPP()
        {
            _repository = new XmlManager<ClienteBE>();
        }

        public void Crear(ClienteBE cliente) => _repository.Alta(cliente);
        public void Actualizar(ClienteBE cliente) => _repository.Modificacion(cliente);
        public void Eliminar(int id) => _repository.Baja(id);
        public ClienteBE ObtenerPorId(int id) => _repository.ObtenerPorId(id);
        public List<ClienteBE> ObtenerTodos() => _repository.ObtenerTodos();
    }
}
