using System;
using System.Collections.Generic;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    public class CtrlReservas
    {
        private readonly ReservaBLL _reservaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuario;

        public CtrlReservas()
            : this(SesionUsuario.UsuarioActual)
        {
        }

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
            ValidarPermiso(PermisosSistema.RegistrarReserva, PermisosSistema.ReservarMesa, "No tienes permiso para registrar reservas.");
            _reservaBLL.RegistrarReserva(reserva, _usuario.Id);
        }

        public void ModificarReserva(ReservaBE reserva)
        {
            ValidarPermiso(PermisosSistema.ModificarReserva, PermisosSistema.ReservarMesa, "No tienes permiso para modificar reservas.");
            _reservaBLL.ModificarReserva(reserva, _usuario.Id);
        }

        public ResultadoNotificacionDTO ConfirmarReserva(int reservaId)
        {
            ValidarPermiso(PermisosSistema.ConfirmarReserva, PermisosSistema.ReservarMesa, "No tienes permiso para confirmar reservas.");
            var resultado = _reservaBLL.ConfirmarReserva(reservaId, _usuario.Id);
            return new ResultadoNotificacionDTO
            {
                Enviada = resultado.Enviado,
                Mensaje = resultado.Mensaje
            };
        }

        public void CancelarReserva(int reservaId)
        {
            ValidarPermiso(PermisosSistema.CancelarReserva, PermisosSistema.ReservarMesa, "No tienes permiso para cancelar reservas.");
            _reservaBLL.CancelarReserva(reservaId, _usuario.Id);
        }

        public bool TieneAlguno(params string[] permisos)
        {
            foreach (var permiso in permisos)
            {
                if (UsuarioBLL.TienePermiso(_usuario, permiso))
                    return true;
            }

            return false;
        }

        private void ValidarPermiso(string permisoSimple, string permisoCompatibilidad, string mensajeError)
        {
            if (!TieneAlguno(permisoCompatibilidad, permisoSimple))
                throw new InvalidOperationException(mensajeError);
        }
    }
}
