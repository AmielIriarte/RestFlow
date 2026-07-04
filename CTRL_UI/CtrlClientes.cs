using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlClientes
    {
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuarioLogueado;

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
            _clienteBLL.Crear(cliente, _usuarioLogueado.Id);
        }

        public void Actualizar(ClienteBE cliente)
        {
            _clienteBLL.Actualizar(cliente, _usuarioLogueado.Id);
        }

        public void Eliminar(int clienteId)
        {
            _clienteBLL.Eliminar(clienteId, _usuarioLogueado.Id);
        }
    }
}
