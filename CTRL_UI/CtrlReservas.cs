using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlReservas
    {
        private readonly ReservaBLL _reservaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuario;

        public CtrlReservas(UsuarioBE usuario)
        {
            _reservaBLL = new ReservaBLL();
            _clienteBLL = new ClienteBLL();
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }

        public List<ReservaBE> ObtenerReservas()
        {
            return _reservaBLL.ObtenerTodas();
        }

        public List<DisponibilidadMesaBE> ObtenerDisponibilidad(DateTime fechaHora, int cantidad, int reservaExcluidaId = 0)
        {
            return _reservaBLL.ConsultarDisponibilidad(fechaHora, cantidad, reservaExcluidaId);
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public void RegistrarReserva(ReservaBE reserva)
        {
            _reservaBLL.RegistrarReserva(reserva, _usuario.Id);
        }

        public void ModificarReserva(ReservaBE reserva)
        {
            _reservaBLL.ModificarReserva(reserva, _usuario.Id);
        }

        public ResultadoNotificacionDTO ConfirmarReserva(int reservaId)
        {
            var resultado = _reservaBLL.ConfirmarReserva(reservaId, _usuario.Id);
            return new ResultadoNotificacionDTO
            {
                Enviada = resultado.Enviado,
                Mensaje = resultado.Mensaje
            };
        }

        public void CancelarReserva(int reservaId)
        {
            _reservaBLL.CancelarReserva(reservaId, _usuario.Id);
        }
    }
}
