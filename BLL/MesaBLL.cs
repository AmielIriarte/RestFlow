using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class MesaBLL
    {
        private readonly MesaMPP _mesaMPP;

        public MesaBLL()
        {
            _mesaMPP = new MesaMPP();
        }

        public List<MesaBE> ObtenerTodas()
        {
            return _mesaMPP.ObtenerTodos();
        }

        public List<MesaBE> ObtenerDisponibles(int capacidadMinima)
        {
            return _mesaMPP.ObtenerTodos()
                .Where(m => m.Estado != "Ocupada" && m.Estado != "Reservada" && m.Capacidad >= capacidadMinima)
                .ToList();
        }

        public MesaBE ObtenerPorId(int mesaId)
        {
            return _mesaMPP.ObtenerPorId(mesaId);
        }

        public void ActualizarEstado(int mesaId, string estado)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId);
            if (mesa == null) return;
            mesa.Estado = estado;
            _mesaMPP.Actualizar(mesa);
        }
    }
}
