using System;
using System.Collections.Generic;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    public class CtrlMesas
    {
        private readonly MesaBLL _mesaBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlMesas()
            : this(SesionUsuario.UsuarioActual)
        {
        }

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
            ValidarPermiso(PermisosSistema.RegistrarMesa, "No tienes permiso para registrar mesas.");
            _mesaBLL.CrearMesa(mesa, _usuarioAdmin.Id);
        }

        public void ActualizarMesa(MesaBE mesa)
        {
            ValidarPermiso(PermisosSistema.ModificarMesa, "No tienes permiso para modificar mesas.");
            _mesaBLL.ActualizarMesa(mesa, _usuarioAdmin.Id);
        }

        public bool TienePermiso(string permiso)
        {
            return UsuarioBLL.TienePermiso(_usuarioAdmin, permiso);
        }

        private void ValidarPermiso(string permiso, string mensajeError)
        {
            if (!TienePermiso(permiso))
                throw new InvalidOperationException(mensajeError);
        }
    }
}
