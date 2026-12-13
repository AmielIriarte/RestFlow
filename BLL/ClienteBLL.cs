using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class ClienteBLL
    {
        private readonly ClienteMPP _clienteMPP;
        private readonly ReservaMPP _reservaMPP;
        private readonly PedidoMPP _pedidoMPP;
        private readonly FacturaMPP _facturaMPP;

        public ClienteBLL()
        {
            _clienteMPP = new ClienteMPP();
            _reservaMPP = new ReservaMPP();
            _pedidoMPP = new PedidoMPP();
            _facturaMPP = new FacturaMPP();
        }

        public List<ClienteBE> ObtenerTodos()
        {
            // Cargo todos los clientes, asegurando que su historial esté inicializado
            List<ClienteBE> clientes = _clienteMPP.ObtenerActivos();
            clientes.ForEach(AsegurarHistorial);
            return clientes.ToList();
        }

        public void Crear(ClienteBE cliente)
        {
            cliente.Activo = true;
            ValidarCampos(cliente);
            ValidarDuplicado(cliente);
            AsegurarHistorial(cliente);
            _clienteMPP.Crear(cliente);
        }

        public void Actualizar(ClienteBE cliente)
        {
            ValidarCampos(cliente);
            ValidarDuplicado(cliente);

            ClienteBE existente = _clienteMPP.ObtenerPorId(cliente.Id);
            if (existente == null || !existente.Activo)
            {
                throw new InvalidOperationException("Cliente no encontrado.");
            }
            if (cliente.Historial == null)
            {
                cliente.Historial = existente?.Historial ?? new ClienteBE.HistorialClienteBE();
            }

            cliente.Activo = true;
            _clienteMPP.Actualizar(cliente);
        }

        public void Eliminar(int clienteId)
        {   // Si el cliente tiene reservas, pedidos o facturas, no se elimina
            if (_reservaMPP.ObtenerTodos().Any(r => r.Cliente?.Id == clienteId)
                || _pedidoMPP.ObtenerTodos().Any(p => p.Cliente?.Id == clienteId)
                || _facturaMPP.ObtenerTodos().Any(f => f.Cliente?.Id == clienteId))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un cliente con reservas, pedidos o facturas. Puede modificar sus datos para conservar el historial."
                );
            }

            _clienteMPP.Eliminar(clienteId);
        }

        public void SincronizarHistorial(int clienteId)
        {
            if (clienteId <= 0)
            {
                return;
            }

            ClienteBE cliente = _clienteMPP.ObtenerPorId(clienteId);
            if (cliente != null && cliente.Activo)
            {
                AsegurarHistorial(cliente);
                List<ReservaBE> reservas = _reservaMPP.ObtenerTodos().Where(
                    r => r.Cliente?.Id == clienteId).ToList();
                List<PedidoBE> pedidos = _pedidoMPP.ObtenerTodos().Where(
                    p => p.Cliente?.Id == clienteId).ToList();
                List<FacturaBE> facturas = _facturaMPP.ObtenerTodos().Where(
                    f => f.Cliente?.Id == clienteId && f.Estado != FacturaBE.EstadoCancelada).ToList();

                cliente.Historial.ReservasRegistradas = reservas.Count;
                cliente.Historial.ReservasCanceladas = reservas.Count(r =>
                    string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase));
                cliente.Historial.PedidosRealizados = pedidos.Count(p =>
                    !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
                cliente.Historial.FacturasEmitidas = facturas.Count;

                List<PedidoBE> visitas = pedidos.Where(
                    p => PedidoBLL.EsEntregado(p.Estado)).OrderByDescending(
                    p => p.FechaEntrega ?? p.FechaHora).ToList();
                cliente.Historial.FrecuenciaVisitas = visitas.Count;
                cliente.Historial.UltimaVisita = visitas.Any()
                    ? visitas.Max(p => p.FechaEntrega ?? p.FechaHora) : null;

                cliente.Historial.MesaFavorita = reservas.Where(
                    r => r.Mesa != null && !string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase)).GroupBy(
                    r => r.Mesa.NroMesa).OrderByDescending(
                    g => g.Count()).ThenBy(
                    g => g.Key).Select(g => $"Mesa {g.Key}").FirstOrDefault();

                cliente.Historial.PlatoMasConsumido = pedidos.Where(
                    p => !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase)).SelectMany(
                    p => p.Detalles ?? new List<DetallePedidoBE>()).Where(
                    d => !string.IsNullOrWhiteSpace(d.Item?.Nombre)).GroupBy(
                    d => d.Item.Nombre, StringComparer.OrdinalIgnoreCase).OrderByDescending(
                    g => g.Sum(d => d.Cantidad)).ThenBy(g => g.Key).Select(g => g.Key).FirstOrDefault();

                _clienteMPP.Actualizar(cliente);
            }
        }

        /// <summary>
        /// Valida que el cliente tenga los campos requeridos
        /// </summary>
        /// <param name="cliente"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void ValidarCampos(ClienteBE cliente)
        {
            if (cliente == null || !cliente.Activo) throw new InvalidOperationException("Cliente inválido.");
            if (string.IsNullOrWhiteSpace(cliente.Nombre)) throw new InvalidOperationException("Nombre requerido.");
            if (string.IsNullOrWhiteSpace(cliente.Telefono)) throw new InvalidOperationException("Teléfono requerido.");
        }

        private void ValidarDuplicado(ClienteBE cliente)
        {
            if (cliente != null && cliente.Activo)
            {
                // Se considera duplicado si hay otro cliente con el mismo nombre y email (distinto Id)
                ClienteBE duplicado = _clienteMPP.ObtenerActivos().FirstOrDefault(c => (c.Id != cliente.Id)
                    && (CoincideCampo(c.Email, cliente.Email)));

                if (duplicado != null)
                {
                    throw new InvalidOperationException($"Ya existe un cliente con el email '{cliente.Email}' llamado '{cliente.Nombre}'");
                }
            }
        }

        /// <summary>
        /// Inicializa el historial del cliente en el caso de que sea nulo para evitar errores
        /// </summary>
        /// <param name="cliente"></param>
        private static void AsegurarHistorial(ClienteBE cliente)
        {
            if (cliente != null && cliente.Historial == null)
            {
                cliente.Historial = new ClienteBE.HistorialClienteBE();
            }
        }
        
        private static bool CoincideCampo(string valor1, string valor2)
        {
            return !string.IsNullOrWhiteSpace(valor1) && 
                !string.IsNullOrWhiteSpace(valor2) && 
                string.Equals(valor1.Trim(), valor2.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
