using System;
using System.Collections.Generic;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    public class CtrlClientes
    {
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuarioLogueado;

        public CtrlClientes()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlClientes(UsuarioBE usuarioLogueado)
        {
            _clienteBLL = new ClienteBLL();
            _usuarioLogueado = usuarioLogueado ?? throw new ArgumentNullException(nameof(usuarioLogueado));
        }

        public List<ClienteBE> ObtenerTodos()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public ClienteBE BuscarCoincidencia(string nombre, string telefono, string email)
        {
            return _clienteBLL.BuscarCoincidencia(nombre, telefono, email);
        }

        public void SincronizarHistorial(int clienteId)
        {
            _clienteBLL.SincronizarHistorial(clienteId);
        }

        public void Crear(ClienteBE cliente)
        {
            ValidarPermiso(PermisosSistema.RegistrarCliente, PermisosSistema.GestionarClientes, "No tienes permiso para registrar clientes.");
            _clienteBLL.Crear(cliente, _usuarioLogueado.Id);
        }

        public void Actualizar(ClienteBE cliente)
        {
            ValidarPermiso(PermisosSistema.ModificarCliente, PermisosSistema.GestionarClientes, "No tienes permiso para modificar clientes.");
            _clienteBLL.Actualizar(cliente, _usuarioLogueado.Id);
        }

        public void Eliminar(int clienteId)
        {
            ValidarPermiso(PermisosSistema.EliminarCliente, PermisosSistema.GestionarClientes, "No tienes permiso para eliminar clientes.");
            _clienteBLL.Eliminar(clienteId, _usuarioLogueado.Id);
        }

        public bool TieneAlguno(params string[] permisos)
        {
            foreach (var permiso in permisos)
            {
                if (UsuarioBLL.TienePermiso(_usuarioLogueado, permiso))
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
