using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlReservas
    {
        private readonly ReservaBLL _reservaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuario;
        private List<ReservaBE> _reservasTemp;
        private List<ClienteBE> _clientesTemp;
        // Atributos temporales para no consultar la disponibilidad siempre en el repositorio
        private List<DisponibilidadMesaBE> _disponibilidadTemp;
        private DateTime _fechaHoraDisponibilidadTemp;
        private int _cantidadDisponibilidadTemp;
        private int _reservaExcluidaIdDisponibilidadTemp;
        private bool _disponibilidadCargada;

        public CtrlReservas()
        {
            _reservaBLL = new ReservaBLL();
            _clienteBLL = new ClienteBLL();
            _usuario = CtrlSesionUsuario.UsuarioActual;
            _reservasTemp = null;
            _clientesTemp = null;
            _disponibilidadTemp = null;
            _disponibilidadCargada = false;
            // Sincronizo los estados actuales de las mesas al iniciar el controlador
            _reservaBLL.SincronizarEstadosActualesMesas();
        }

        public List<ReservaBE> ObtenerReservas()
        {
            if (_reservasTemp == null)
                _reservasTemp = _reservaBLL.ObtenerTodas();

            return _reservasTemp;
        }

        public List<DisponibilidadMesaBE> ObtenerDisponibilidad(
            DateTime fechaHora, int cantidad, int reservaExcluidaId = 0)
        {   // Evalúo si ya se cargó la disponibilidad con los mismos parámetros para no volver a consultar al repositorio
            if (!_disponibilidadCargada
                || _fechaHoraDisponibilidadTemp != fechaHora
                || _cantidadDisponibilidadTemp != cantidad
                || _reservaExcluidaIdDisponibilidadTemp != reservaExcluidaId)
            {
                _disponibilidadTemp = _reservaBLL.ConsultarDisponibilidad(fechaHora, cantidad, reservaExcluidaId);
                _fechaHoraDisponibilidadTemp = fechaHora;
                _cantidadDisponibilidadTemp = cantidad;
                _reservaExcluidaIdDisponibilidadTemp = reservaExcluidaId;
                _disponibilidadCargada = true;
            }

            return _disponibilidadTemp;
        }

        public List<ClienteBE> ObtenerClientes()
        {
            if (_clientesTemp == null)
            {
                _clientesTemp = _clienteBLL.ObtenerTodos();
                if (_clientesTemp.Count == 0)
                {
                    _clientesTemp.Add(new ClienteBE() { Nombre = "Sin Clientes disponibles" });
                }
            }

            return _clientesTemp;
        }

        public string ConstruirLabelDisponibilidad(List<DisponibilidadMesaBE> disponibilidad)
        {
            int disponibles = disponibilidad.Count(d => d.Disponible);
            int reservadas = disponibilidad.Count(d => d.Estado == "Reservada");
            int ocupadas = disponibilidad.Count(d => d.Estado == "Ocupada");
            int sinCapacidad = disponibilidad.Count(d => d.Estado == "Sin capacidad");
            int deshabilitadas = disponibilidad.Count(d => d.Estado == "Deshabilitada");
            return $"Disponibles: {disponibles} | Reservadas: {reservadas} | Ocupadas: {ocupadas} | " +
                   $"Sin capacidad: {sinCapacidad} | Deshabilitadas: {deshabilitadas}";
        }

        public void RegistrarReserva(ReservaBE reserva)
        {
            _reservaBLL.RegistrarReserva(reserva, _usuario.Id);
            _reservasTemp = null;
            LimpiarDisponibilidadTemp();
        }

        public void ModificarReserva(ReservaBE reserva)
        {
            _reservaBLL.ModificarReserva(reserva, _usuario.Id);
            _reservasTemp = null;
            LimpiarDisponibilidadTemp();
        }

        public ResultadoNotificacionDTO ConfirmarReserva(int reservaId)
        {
            ResultadoEmailBE resultado = _reservaBLL.ConfirmarReserva(reservaId);
            _reservasTemp = null;
            LimpiarDisponibilidadTemp();

            return new ResultadoNotificacionDTO
            {
                Enviada = resultado.Enviado,
                Mensaje = resultado.Mensaje
            };
        }

        public void CancelarReserva(int reservaId)
        {
            _reservaBLL.CancelarReserva(reservaId);
            _reservasTemp = null;
            LimpiarDisponibilidadTemp();
        }

        private void LimpiarDisponibilidadTemp()
        {
            _disponibilidadTemp = null;
            _fechaHoraDisponibilidadTemp = default;
            _cantidadDisponibilidadTemp = 0;
            _reservaExcluidaIdDisponibilidadTemp = 0;
            _disponibilidadCargada = false;
        }
    }
}