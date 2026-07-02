using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlMesas
    {
        private readonly MesaBLL _mesaBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlMesas(UsuarioBE usuarioAdmin)
        {
            _mesaBLL = new MesaBLL();
            _reservaBLL = new ReservaBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public List<MesaBE> ObtenerTodas()
        {
            _reservaBLL.SincronizarEstadosActualesMesas();
            return _mesaBLL.ObtenerTodas();
        }

        public List<MesaBE> ObtenerDisponibles(int capacidadMinima)
        {
            _reservaBLL.SincronizarEstadosActualesMesas();
            return _mesaBLL.ObtenerDisponibles(capacidadMinima);
        }

        public MesaBE ObtenerPorId(int mesaId)
        {
            return _mesaBLL.ObtenerPorId(mesaId);
        }

        public void CrearMesa(MesaBE mesa)
        {
            _mesaBLL.CrearMesa(mesa, _usuarioAdmin.Id);
        }

        public void ActualizarMesa(MesaBE mesa)
        {
            _mesaBLL.ActualizarMesa(mesa, _usuarioAdmin.Id);
        }

    }
}
