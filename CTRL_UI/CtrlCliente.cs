using BE;
using BLL;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    /// <summary>
    /// Controlador para gestionar backups desde la UI
    /// </summary>
    public class CtrlCliente
    {
        private readonly ClienteBLL _clienteBLL;
        public CtrlCliente()
        {
            _clienteBLL = new ClienteBLL();
        }

        private IEnumerable<ClienteBE> OrdenarCliente(List<ClienteBE> clientes, string orden)
        {
            IEnumerable<ClienteBE> clientesOrdenados;

            switch (orden)
            {
                case "Nombre A-Z":
                    clientesOrdenados = clientes.OrderBy(c => c.Nombre);
                    break;
                case "Nombre Z-A":
                    clientesOrdenados = clientes.OrderByDescending(c => c.Nombre);
                    break;
                case "Id menor a mayor":
                    clientesOrdenados = clientes.OrderBy(c => c.Id);
                    break;
                case "Id mayor a menor":
                    clientesOrdenados = clientes.OrderByDescending(c => c.Id);
                    break;
                default:
                    clientesOrdenados = clientes.OrderBy(c => c.Nombre);
                    break;
            }

            return clientesOrdenados;
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public object ObtenerClientesOrdenados(List<ClienteBE> clientes, string orden)
        {
            IEnumerable<ClienteBE> clientesOrdenados = OrdenarCliente(clientes, orden);

            var listaOrdenada = clientesOrdenados.Select(c => new
            {
                c.Id,
                c.Nombre,
                c.Telefono,
                c.Email,
                FechaNacimiento = c.FechaNacimiento.ToString("dd/MM/yyyy")
            }).ToList();

            return listaOrdenada;
        }

        public void RegistrarCliente(ClienteBE cliente, UsuarioBE usuario)
        {
            _clienteBLL.Crear(cliente, usuario.Id);
        }

        public void ModificarCliente(ClienteBE cliente, UsuarioBE usuario)
        {
            _clienteBLL.Actualizar(cliente, usuario.Id);
        }

        public void EliminarCliente(int clienteId, UsuarioBE usuario)
        {
            _clienteBLL.Eliminar(clienteId, usuario.Id);
        }
    }
}
