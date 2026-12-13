using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlUsuarios
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly UsuarioBE _usuarioLogueado;

        public CtrlUsuarios()
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            return _usuarioBLL.ObtenerTodos();
        }

        private void ValidarCampos(string txtNombre, string txtClave, bool requiereClave)
        {
            if (string.IsNullOrWhiteSpace(txtNombre))
            {
                throw new Exception("Ingresa el nombre del usuario.");
            }

            if (requiereClave && string.IsNullOrWhiteSpace(txtClave))
            {
                throw new Exception("Ingresa una contraseña.");
            }
        }

        public void CrearUsuario(string nombre, string telefono, string clave, bool activo)
        {
            ValidarCampos(nombre, clave, true);

            _usuarioBLL.CrearUsuario(new UsuarioBE
            {
                Nombre = nombre,
                Telefono = telefono,
                Clave = clave,
                ClaveEncriptada = false,
                Activo = activo
            });
        }

        public void ActualizarUsuario(int usuarioId, string nombre, string telefono, string nuevaClave, bool activo)
        {
            ValidarCampos(nombre, nuevaClave, false);

            UsuarioBE usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
            {
                throw new InvalidOperationException("Usuario no encontrado.");
            }

            usuario.Nombre = nombre;
            usuario.Telefono = telefono;
            usuario.Activo = activo;

            if (!string.IsNullOrWhiteSpace(nuevaClave))
            {
                usuario.Clave = nuevaClave;
                usuario.ClaveEncriptada = false;
            }

            _usuarioBLL.ActualizarUsuario(usuario, _usuarioLogueado.Id);
        }

        public void DesactivarUsuario(int usuarioId)
        {
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioLogueado.Id);
        }

        public string ObtenerClaveDesencriptada(UsuarioBE usuario)
        {
            return _usuarioBLL.ObtenerClaveDesencriptada(usuario);
        }
    }
}
