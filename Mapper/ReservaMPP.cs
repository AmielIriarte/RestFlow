using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ReservaMPP
    {
        private readonly IXmlRepoService<ReservaBE> _repo;

        public ReservaMPP()
        {
            _repo = new XmlRepoService<ReservaBE>();
        }

        public void Crear(ReservaBE reserva)
        {
            _repo.Alta(reserva);
        }
        public void Actualizar(ReservaBE reserva)
        {
            _repo.Modificar(reserva);
        }
        public ReservaBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }
        public List<ReservaBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }
    }
}
