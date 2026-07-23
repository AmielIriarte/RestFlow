using System;
using System.Collections.Generic;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    public class CtrlUsuarios
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlUsuarios()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlUsuarios(UsuarioBE usuarioAdmin)
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            ValidarAcceso();
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerTodos();
        }

        public void CrearUsuario(string nombre, string telefono, string clave, bool activo)
        {
            ValidarAcceso();
            _usuarioBLL.CrearUsuario(new UsuarioBE
            {
                Nombre = nombre,
                Telefono = telefono,
                Clave = clave,
                ClaveEncriptada = false,
                Activo = activo
            }, _usuarioAdmin.Id);
        }

        public void ActualizarUsuario(int usuarioId, string nombre, string telefono, string nuevaClave, bool activo)
        {
            ValidarAcceso();
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.Nombre = nombre;
            usuario.Telefono = telefono;
            usuario.Activo = activo;

            if (!string.IsNullOrWhiteSpace(nuevaClave))
            {
                usuario.Clave = nuevaClave;
                usuario.ClaveEncriptada = false;
            }

            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        public void DesactivarUsuario(int usuarioId)
        {
            ValidarAcceso();
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        public bool EsUsuarioAdministradorBase(UsuarioBE usuario)
        {
            ValidarAcceso();
            return _usuarioBLL.EsUsuarioAdministradorBase(usuario);
        }

        public static bool PuedeGestionarUsuarios(UsuarioBE usuario)
        {
            return usuario != null
                && UsuarioBLL.TienePermiso(usuario, PermisosSistema.AbmUsuarios);
        }

        private void ValidarAcceso()
        {
            if (!PuedeGestionarUsuarios(_usuarioAdmin))
                throw new InvalidOperationException("El usuario no tiene permiso para gestionar usuarios.");
        }
    }
}
