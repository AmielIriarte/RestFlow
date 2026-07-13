using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ReservaMPP
    {
        private readonly XmlManager<ReservaBE> _repository;

        public ReservaMPP()
        {
            _repository = new XmlManager<ReservaBE>();
        }

        public void Crear(ReservaBE reserva)
        {
            _repository.Alta(reserva);
        }
        public void Actualizar(ReservaBE reserva)
        {
            _repository.Modificacion(reserva);
        }
        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
        public ReservaBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }
        public List<ReservaBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }
    }
}
