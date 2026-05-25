using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ClienteMPP
    {
        private readonly XmlRepository<ClienteBE> _repository;

        public ClienteMPP()
        {
            _repository = new XmlRepository<ClienteBE>();
        }

        public void Crear(ClienteBE cliente) => _repository.Add(cliente);
        public void Actualizar(ClienteBE cliente) => _repository.Update(cliente);
        public void Eliminar(int id) => _repository.Delete(id);
        public ClienteBE ObtenerPorId(int id) => _repository.GetById(id);
        public List<ClienteBE> ObtenerTodos() => _repository.GetAll();
    }
}
