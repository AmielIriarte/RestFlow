using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class ReservaBLL
    {
        private readonly ReservaMPP _reservaMPP;
        private readonly MesaBLL _mesaBLL;
        private readonly BitacoraBLL _bitacoraBLL;

        public ReservaBLL()
        {
            _reservaMPP = new ReservaMPP();
            _mesaBLL = new MesaBLL();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<ReservaBE> ObtenerTodas()
        {
            return _reservaMPP.ObtenerTodos();
        }

        public List<ReservaBE> ObtenerActivas()
        {
            return _reservaMPP.ObtenerTodos()
                .Where(r => r.Estado != "Cancelada")
                .ToList();
        }

        public void RegistrarReserva(ReservaBE reserva, int usuarioId)
        {
            if (reserva == null) throw new InvalidOperationException("Reserva inválida.");
            if (reserva.Cliente == null) throw new InvalidOperationException("Cliente requerido.");
            if (reserva.Mesa == null) throw new InvalidOperationException("Mesa requerida.");
            if (reserva.CantidadPersonas <= 0) throw new InvalidOperationException("Cantidad inválida.");

            reserva.Estado = "Pendiente";
            _reservaMPP.Crear(reserva);
            _mesaBLL.ActualizarEstado(reserva.Mesa.Id, "Reservada");
            _bitacoraBLL.RegistrarAlta(usuarioId, "Reserva", $"Reserva #{reserva.Id} creada");
        }

        public void ModificarReserva(ReservaBE reserva, int usuarioId)
        {
            _reservaMPP.Actualizar(reserva);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva #{reserva.Id} modificada");
        }

        public void ConfirmarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null) throw new InvalidOperationException("Reserva no encontrada.");
            reserva.Estado = "Confirmada";
            _reservaMPP.Actualizar(reserva);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva #{reserva.Id} confirmada");
        }

        public void CancelarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null) throw new InvalidOperationException("Reserva no encontrada.");
            reserva.Estado = "Cancelada";
            _reservaMPP.Actualizar(reserva);
            if (reserva.Mesa != null)
            {
                _mesaBLL.ActualizarEstado(reserva.Mesa.Id, "Libre");
            }
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva #{reserva.Id} cancelada");
        }

        public List<MesaBE> ConsultarDisponibilidad(int cantidadPersonas)
        {
            return _mesaBLL.ObtenerDisponibles(cantidadPersonas);
        }
    }
}
