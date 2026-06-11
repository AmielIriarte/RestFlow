using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ReservaMPP
    {
        private readonly XmlRepository<ReservaBE> _repository;

        public ReservaMPP()
        {
            _repository = new XmlRepository<ReservaBE>();
        }

        public void Crear(ReservaBE reserva)
        {
            _repository.Add(reserva);
        }
        public void Actualizar(ReservaBE reserva)
        {
            _repository.Update(reserva);
        }
        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
        public ReservaBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }
        public List<ReservaBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }
    }
}
