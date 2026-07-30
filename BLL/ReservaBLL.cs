using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    public class ReservaBLL
    {
        private const int DuracionReservaMinutos = 120;

        private readonly ReservaMPP _reservaMPP;
        private readonly UsuarioMPP _usuarioMPP;
        private readonly MesaBLL _mesaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly IEmailService _emailService;

        public ReservaBLL()
        {
            _reservaMPP = new ReservaMPP();
            _usuarioMPP = new UsuarioMPP();
            _mesaBLL = new MesaBLL();
            _clienteBLL = new ClienteBLL();
            _emailService = new EmailService();
        }

        public List<ReservaBE> ObtenerTodas()
        {
            var reservas = _reservaMPP.ObtenerTodos();
            foreach (var reserva in reservas.Where(r => r.DuracionMinutos <= 0))
                reserva.DuracionMinutos = DuracionReservaMinutos;

            return reservas;
        }

        public List<DisponibilidadMesaBE> ConsultarDisponibilidad(DateTime fechaHora, int cantidadPersonas, int reservaExcluidaId = 0)
        {
            SincronizarEstadosActualesMesas();

            var finSolicitado = fechaHora.AddMinutes(DuracionReservaMinutos);
            var ahora = DateTime.Now;
            var reservas = ObtenerTodas()
                .Where(r => r.Id != reservaExcluidaId)
                .Where(r => !string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return _mesaBLL.ObtenerTodas()
                .OrderBy(m => m.NroMesa)
                .Select(mesa =>
                {
                    if (!mesa.Habilitada)
                        return CrearDisponibilidad(mesa, false, "Deshabilitada", "Mesa fuera de servicio");

                    if (mesa.Capacidad < cantidadPersonas)
                    {
                        return CrearDisponibilidad(mesa, false, "Sin capacidad", $"Capacidad: {mesa.Capacidad}");
                    }

                    var reservaSuperpuesta = reservas.FirstOrDefault(r => r.Mesa?.Id == mesa.Id
                        && SeSuperpone(fechaHora, finSolicitado, r.FechaHora, ObtenerFin(r)));
                    if (reservaSuperpuesta != null)
                    {
                        return CrearDisponibilidad(
                            mesa,
                            false,
                            "Reservada",
                            $"Reserva {reservaSuperpuesta.Id}: {reservaSuperpuesta.FechaHora:dd/MM HH:mm}");
                    }

                    var turnoInmediato = fechaHora <= ahora.AddMinutes(DuracionReservaMinutos)
                        && finSolicitado > ahora;
                    if (turnoInmediato && string.Equals(mesa.Estado, MesaBE.EstadoOcupada, StringComparison.OrdinalIgnoreCase))
                        return CrearDisponibilidad(mesa, false, "Ocupada", "Mesa ocupada actualmente");

                    return CrearDisponibilidad(mesa, true, "Disponible", "Sin conflictos");
                })
                .ToList();
        }

        public void RegistrarReserva(ReservaBE reserva, int usuarioId)
        {
            reserva.Recepcionista = UsuarioBLL.CrearReferencia(reserva.Recepcionista) ?? CrearReferenciaUsuario(usuarioId);
            ValidarReserva(reserva);
            reserva.DuracionMinutos = DuracionReservaMinutos;
            reserva.Estado = ReservaBE.EstadoPendiente;
            _reservaMPP.Crear(reserva);
            _clienteBLL.SincronizarHistorial(reserva.Cliente.Id);
            RecalcularEstadoActualMesa(reserva.Mesa.Id);
        }

        public void ModificarReserva(ReservaBE reserva, int usuarioId)
        {
            var anterior = _reservaMPP.ObtenerPorId(reserva?.Id ?? 0);
            if (anterior == null)
            {
                throw new InvalidOperationException("Reserva no encontrada.");
            }
            if (string.Equals(anterior.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("No se puede modificar una reserva cancelada.");
            }

            ValidarReserva(reserva);
            reserva.DuracionMinutos = DuracionReservaMinutos;
            reserva.Recepcionista = UsuarioBLL.CrearReferencia(reserva.Recepcionista)
                ?? UsuarioBLL.CrearReferencia(anterior.Recepcionista)
                ?? CrearReferenciaUsuario(usuarioId);
            _reservaMPP.Actualizar(reserva);

            _clienteBLL.SincronizarHistorial(reserva.Cliente.Id);
            if (anterior.Cliente?.Id > 0 && anterior.Cliente.Id != reserva.Cliente.Id)
            {
                _clienteBLL.SincronizarHistorial(anterior.Cliente.Id);
            }

            if (anterior.Mesa?.Id > 0)
            {
                RecalcularEstadoActualMesa(anterior.Mesa.Id);
            }
            RecalcularEstadoActualMesa(reserva.Mesa.Id);
        }

        public ResultadoEmailBE ConfirmarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null)
                throw new InvalidOperationException("Reserva no encontrada.");
            if (string.Equals(reserva.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("No se puede confirmar una reserva cancelada.");

            reserva.Estado = ReservaBE.EstadoConfirmada;
            reserva.FechaConfirmacion = DateTime.Now;
            var resultado = _emailService.Enviar(
                reserva.Cliente?.Email,
                $"Confirmación de reserva #{reserva.Id}",
                ConstruirConfirmacion(reserva));
            reserva.CorreoConfirmacionEnviado = resultado.Enviado;

            _reservaMPP.Actualizar(reserva);
            RecalcularEstadoActualMesa(reserva.Mesa?.Id ?? 0);
            return resultado;
        }

        public void CancelarReserva(int reservaId, int usuarioId)
        {
            var reserva = _reservaMPP.ObtenerPorId(reservaId);
            if (reserva == null)
                throw new InvalidOperationException("Reserva no encontrada.");
            if (string.Equals(reserva.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La reserva ya está cancelada.");

            reserva.Estado = ReservaBE.EstadoCancelada;
            _reservaMPP.Actualizar(reserva);
            _clienteBLL.SincronizarHistorial(reserva.Cliente?.Id ?? 0);
            RecalcularEstadoActualMesa(reserva.Mesa?.Id ?? 0);
        }

        private void ValidarReserva(ReservaBE reserva)
        {
            if (reserva == null) throw new InvalidOperationException("Reserva inválida.");
            if (reserva.Cliente == null || reserva.Cliente.Id <= 0) throw new InvalidOperationException("Cliente requerido.");
            if (reserva.Mesa == null || reserva.Mesa.Id <= 0) throw new InvalidOperationException("Mesa requerida.");
            if (reserva.CantidadPersonas <= 0) throw new InvalidOperationException("Cantidad de personas inválida.");
            if (reserva.FechaHora <= DateTime.Now) throw new InvalidOperationException("La fecha de la reserva debe ser futura.");

            var disponibilidad = ConsultarDisponibilidad(reserva.FechaHora, reserva.CantidadPersonas, reserva.Id)
                .FirstOrDefault(d => d.Mesa?.Id == reserva.Mesa.Id);
            if (disponibilidad == null || !disponibilidad.Disponible)
                throw new InvalidOperationException(disponibilidad?.Motivo ?? "La mesa no está disponible para ese horario.");
        }

        private void RecalcularEstadoActualMesa(int mesaId)
        {
            if (mesaId <= 0)
                return;

            var mesa = _mesaBLL.ObtenerPorId(mesaId);
            if (mesa == null)
                return;

            SincronizarEstadoActualMesa(mesa, ObtenerTodas());
        }

        public void SincronizarEstadosActualesMesas()
        {
            var reservas = ObtenerTodas();
            foreach (var mesa in _mesaBLL.ObtenerTodas())
                SincronizarEstadoActualMesa(mesa, reservas);
        }

        private void SincronizarEstadoActualMesa(MesaBE mesa, IReadOnlyCollection<ReservaBE> reservas)
        {
            var ahora = DateTime.Now;
            var tieneReservaActual = mesa.Habilitada && reservas.Any(r => r.Mesa?.Id == mesa.Id
                && !string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase)
                && r.FechaHora <= ahora
                && ObtenerFin(r) > ahora);

            var ocupadaPorPedido = mesa.Mozo?.Id > 0;
            var nuevoEstado = ocupadaPorPedido || tieneReservaActual
                ? MesaBE.EstadoOcupada
                : MesaBE.EstadoLibre;
            if (!string.Equals(mesa.Estado, nuevoEstado, StringComparison.OrdinalIgnoreCase))
                _mesaBLL.ActualizarEstado(mesa, nuevoEstado);
        }

        private static DisponibilidadMesaBE CrearDisponibilidad(MesaBE mesa, bool disponible, string estado, string motivo)
        {
            return new DisponibilidadMesaBE
            {
                Mesa = mesa,
                Disponible = disponible,
                Estado = estado,
                Motivo = motivo
            };
        }

        private static DateTime ObtenerFin(ReservaBE reserva)
        {
            var duracion = reserva.DuracionMinutos > 0 ? reserva.DuracionMinutos : DuracionReservaMinutos;
            return reserva.FechaHora.AddMinutes(duracion);
        }

        private static bool SeSuperpone(DateTime inicio1, DateTime fin1, DateTime inicio2, DateTime fin2)
        {
            return inicio1 < fin2 && inicio2 < fin1;
        }

        private static string ConstruirConfirmacion(ReservaBE reserva)
        {
            return $"Hola {reserva.Cliente?.Nombre},\n\n"
                + "Tu reserva fue confirmada.\n"
                + $"Reserva: {reserva.Id}\n"
                + $"Fecha y hora: {reserva.FechaHora:dd/MM/yyyy HH:mm}\n"
                + $"Mesa: {reserva.Mesa?.NroMesa}\n"
                + $"Personas: {reserva.CantidadPersonas}\n"
                + "Duración estimada: 2 horas.\n\n"
                + "Gracias por elegirnos.";
        }
        private UsuarioBE CrearReferenciaUsuario(int usuarioId)
        {
            return UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
        }
    }
}
