using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlReservas
    {
        private readonly ReservaBLL _reservaBLL;
        private readonly MesaBLL _mesaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuario;

        public CtrlReservas(UsuarioBE usuario)
        {
            _reservaBLL = new ReservaBLL();
            _mesaBLL = new MesaBLL();
            _clienteBLL = new ClienteBLL();
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
            
        }

        public List<ReservaBE> ObtenerReservas()
        {
            return _reservaBLL.ObtenerTodas();
        }
        public List<MesaBE> ObtenerMesasDisponibles(int cantidad)
        {
            //return _reservaBLL.ConsultarDisponibilidad(cantidad);
            return _mesaBLL.ObtenerTodas();
        }
        public List<ClienteBE> ObtenerClientes() => _clienteBLL.ObtenerTodos();

        public void RegistrarReserva(ReservaBE reserva)
        {
            _reservaBLL.RegistrarReserva(reserva, _usuario.Id);
        }
        public void ModificarReserva(ReservaBE reserva)
        {
            _reservaBLL.ModificarReserva(reserva, _usuario.Id);
        }
        public void ConfirmarReserva(int reservaId)
        {
            _reservaBLL.ConfirmarReserva(reservaId, _usuario.Id);
        }
        public void CancelarReserva(int reservaId)
        {
            _reservaBLL.CancelarReserva(reservaId, _usuario.Id);
        }
    }
}
