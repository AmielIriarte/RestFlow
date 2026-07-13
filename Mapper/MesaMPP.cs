using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class MesaMPP
    {
        private readonly XmlManager<MesaBE> _repository;

        public MesaMPP()
        {
            _repository = new XmlManager<MesaBE>();
        }

        public void Crear(MesaBE mesa)
        {
            _repository.Alta(mesa);
        }
        public void Actualizar(MesaBE mesa)
        {
            _repository.Modificacion(mesa);
        }
        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
        public MesaBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }
        public List<MesaBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }
    }
}
