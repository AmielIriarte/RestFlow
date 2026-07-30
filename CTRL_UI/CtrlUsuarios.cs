using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlUsuarios
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlUsuarios()
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioAdmin = CtrlSesionUsuario.UsuarioActual;
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            return _usuarioBLL.ObtenerTodos();
        }

        public void CrearUsuario(string nombre, string telefono, string clave, bool activo)
        {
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
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        public bool EsUsuarioAdministradorBase(UsuarioBE usuario)
        {
            return _usuarioBLL.EsUsuarioAdministradorBase(usuario);
        }
    }
}
