using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class MesaMPP
    {
        private readonly XmlRepository<MesaBE> _repository;

        public MesaMPP()
        {
            _repository = new XmlRepository<MesaBE>();
        }

        public void Crear(MesaBE mesa)
        {
            _repository.Add(mesa);
        }
        public void Actualizar(MesaBE mesa)
        {
            _repository.Update(mesa);
        }
        public void Eliminar(int id) // TODO : Ver si se usa
        {
            _repository.Delete(id);
        }
        public MesaBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }
        public List<MesaBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }
    }
}
