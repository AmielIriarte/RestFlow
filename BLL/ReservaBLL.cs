using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    /// <summary>
    /// La clase ReservaBLL se encarga de gestionar la lógica de negocio relacionada con las reservas en el sistema.
    /// </summary>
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

        private void ValidarFechaReserva(ReservaBE reserva)
        {
            DateTime diaActual = DateTime.Now;
            if (reserva.FechaHora <= diaActual) throw new InvalidOperationException("La fecha de la reserva debe ser futura.");
            var reservasExistentes = _reservaMPP.ObtenerTodos()
                .Where(r => r.Id != reserva.Id)
                .Where(r => !string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
                .Where(r => r.Mesa != null && r.Mesa.Id == reserva.Mesa.Id && r.FechaHora.Date == reserva.FechaHora.Date)
                .ToList();
            foreach (var r in reservasExistentes)
            {
                if (Math.Abs((r.FechaHora - reserva.FechaHora).TotalHours) < 1)
                {
                    throw new InvalidOperationException("La mesa ya está reservada para esa fecha y hora.");
                }
            }
        }

        private void ValidarReserva(ReservaBE reserva)
        {
            if (reserva == null) throw new InvalidOperationException("Reserva inválida.");
            if (reserva.Cliente == null) throw new InvalidOperationException("Cliente requerido.");
            if (reserva.Mesa == null) throw new InvalidOperationException("Mesa requerida.");
            if (reserva.CantidadPersonas <= 0) throw new InvalidOperationException("Cantidad inválida.");
            ValidarFechaReserva(reserva);
        }

        public void RegistrarReserva(ReservaBE reserva, int usuarioId)
        {
            ValidarReserva(reserva);

            reserva.Estado = ReservaBE.EstadoPendiente;
            _reservaMPP.Crear(reserva);
            _mesaBLL.ActualizarEstado(reserva.Mesa.Id, MesaBE.EstadoReservada);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Reserva", $"Reserva Nro {reserva.Id} creada");
        }

        public void ModificarReserva(ReservaBE reserva, int usuarioId)
        {
            ValidarReserva(reserva);

            _reservaMPP.Actualizar(reserva);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva Nro {reserva.Id} modificada");
        }

        public void ConfirmarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null) throw new InvalidOperationException("Reserva no encontrada.");
            reserva.Estado = ReservaBE.EstadoConfirmada;
            _reservaMPP.Actualizar(reserva);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva Nro {reserva.Id} confirmada");
        }

        public void CancelarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null) throw new InvalidOperationException("Reserva no encontrada.");
            reserva.Estado = ReservaBE.EstadoCancelada;
            _reservaMPP.Actualizar(reserva);
            if (reserva.Mesa != null)
            {
                _mesaBLL.ActualizarEstado(reserva.Mesa.Id, MesaBE.EstadoLibre);
            }
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Reserva", $"Reserva Nro {reserva.Id} cancelada");
        }

        public List<MesaBE> ConsultarDisponibilidad(int cantidadPersonas)
        {
            return _mesaBLL.ObtenerDisponibles(cantidadPersonas);
        }
    }
}
