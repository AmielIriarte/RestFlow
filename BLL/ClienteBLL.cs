using System;
using System.Collections.Generic;
using BE;
using Mapper;

namespace BLL
{
    public class ClienteBLL
    {
        private readonly ClienteMPP _clienteMPP;
        private readonly BitacoraBLL _bitacoraBLL;

        public ClienteBLL()
        {
            _clienteMPP = new ClienteMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<ClienteBE> ObtenerTodos()
        {
            return _clienteMPP.ObtenerTodos();
        }

        public void Crear(ClienteBE cliente, int usuarioId)
        {
            Validar(cliente);
            _clienteMPP.Crear(cliente);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Cliente", cliente.Nombre);
        }

        public void Actualizar(ClienteBE cliente, int usuarioId)
        {
            Validar(cliente);
            _clienteMPP.Actualizar(cliente);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Cliente", cliente.Nombre);
        }

        public void Eliminar(int clienteId, int usuarioId)
        {
            _clienteMPP.Eliminar(clienteId);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Cliente", $"Id {clienteId}");
        }

        private static void Validar(ClienteBE cliente)
        {
            if (cliente == null) throw new InvalidOperationException("Cliente inválido.");
            if (string.IsNullOrWhiteSpace(cliente.Nombre)) throw new InvalidOperationException("Nombre requerido.");
            if (string.IsNullOrWhiteSpace(cliente.Telefono)) throw new InvalidOperationException("Teléfono requerido.");
        }
    }
}
