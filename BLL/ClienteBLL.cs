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
        private readonly BitacoraBLL _bitacoraBLL;

        public ClienteBLL()
        {
            _clienteMPP = new ClienteMPP();
            _reservaMPP = new ReservaMPP();
            _pedidoMPP = new PedidoMPP();
            _facturaMPP = new FacturaMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<ClienteBE> ObtenerTodos()
        {
            var clientes = _clienteMPP.ObtenerTodos();
            clientes.ForEach(AsegurarHistorial);
            return clientes;
        }

        public ClienteBE ObtenerPorId(int clienteId)
        {
            var cliente = _clienteMPP.ObtenerPorId(clienteId);
            AsegurarHistorial(cliente);
            return cliente;
        }

        public ClienteBE BuscarCoincidencia(string nombre, string telefono, string email)
        {
            return _clienteMPP.ObtenerTodos().FirstOrDefault(c =>
                CoincideEmail(c, email)
                || (CoincideTexto(c.Telefono, telefono) && CoincideTexto(c.Nombre, nombre)));
        }

        public void Crear(ClienteBE cliente, int usuarioId)
        {
            Validar(cliente);
            ValidarDuplicado(cliente);
            AsegurarHistorial(cliente);
            _clienteMPP.Crear(cliente);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Cliente", cliente.Nombre);
        }

        public void Actualizar(ClienteBE cliente, int usuarioId)
        {
            Validar(cliente);
            ValidarDuplicado(cliente);

            var existente = _clienteMPP.ObtenerPorId(cliente.Id);
            if (cliente.Historial == null)
                cliente.Historial = existente?.Historial ?? new ClienteBE.HistorialClienteBE();

            _clienteMPP.Actualizar(cliente);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Cliente", cliente.Nombre);
        }

        public void Eliminar(int clienteId, int usuarioId)
        {
            if (TieneMovimientos(clienteId))
                throw new InvalidOperationException("No se puede eliminar un cliente con reservas, pedidos o facturas. Puede modificar sus datos para conservar el historial.");

            _clienteMPP.Eliminar(clienteId);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Cliente", $"Id {clienteId}");
        }

        public void SincronizarHistorial(int clienteId)
        {
            if (clienteId <= 0)
                return;

            var cliente = _clienteMPP.ObtenerPorId(clienteId);
            if (cliente == null)
                return;

            AsegurarHistorial(cliente);
            var reservas = _reservaMPP.ObtenerTodos()
                .Where(r => r.Cliente?.Id == clienteId)
                .ToList();
            var pedidos = _pedidoMPP.ObtenerTodos()
                .Where(p => p.Cliente?.Id == clienteId)
                .ToList();
            var facturas = _facturaMPP.ObtenerTodos()
                .Where(f => f.Cliente?.Id == clienteId && f.Estado != FacturaBE.EstadoCancelada)
                .ToList();

            cliente.Historial.ReservasRegistradas = reservas.Count;
            cliente.Historial.ReservasCanceladas = reservas.Count(r =>
                string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase));
            cliente.Historial.PedidosRealizados = pedidos.Count(p =>
                !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
            cliente.Historial.FacturasEmitidas = facturas.Count;

            var visitas = pedidos
                .Where(p => PedidoBE.EsEntregado(p.Estado))
                .OrderByDescending(p => p.FechaEntrega ?? p.FechaHora)
                .ToList();
            cliente.Historial.FrecuenciaVisitas = visitas.Count;
            cliente.Historial.UltimaVisita = visitas.Any()
                ? visitas.Max(p => p.FechaEntrega ?? p.FechaHora)
                : (DateTime?)null;

            cliente.Historial.MesaFavorita = reservas
                .Where(r => r.Mesa != null && !string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase))
                .GroupBy(r => r.Mesa.NroMesa)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Select(g => $"Mesa {g.Key}")
                .FirstOrDefault();

            cliente.Historial.PlatoMasConsumido = pedidos
                .Where(p => !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase))
                .SelectMany(p => p.Detalles ?? new List<DetallePedidoBE>())
                .Where(d => !string.IsNullOrWhiteSpace(d.Item?.Nombre))
                .GroupBy(d => d.Item.Nombre, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Sum(d => d.Cantidad))
                .ThenBy(g => g.Key)
                .Select(g => g.Key)
                .FirstOrDefault();

            _clienteMPP.Actualizar(cliente);
        }

        private static void Validar(ClienteBE cliente)
        {
            if (cliente == null) throw new InvalidOperationException("Cliente inválido.");
            if (string.IsNullOrWhiteSpace(cliente.Nombre)) throw new InvalidOperationException("Nombre requerido.");
            if (string.IsNullOrWhiteSpace(cliente.Telefono)) throw new InvalidOperationException("Teléfono requerido.");
        }

        private void ValidarDuplicado(ClienteBE cliente)
        {
            var duplicado = _clienteMPP.ObtenerTodos().FirstOrDefault(c => c.Id != cliente.Id
                && (CoincideEmail(c, cliente.Email)
                    || (CoincideTexto(c.Telefono, cliente.Telefono) && CoincideTexto(c.Nombre, cliente.Nombre))));

            if (duplicado != null)
                throw new InvalidOperationException($"El cliente ya está registrado como '{duplicado.Nombre}'.");
        }

        private bool TieneMovimientos(int clienteId)
        {
            return _reservaMPP.ObtenerTodos().Any(r => r.Cliente?.Id == clienteId)
                || _pedidoMPP.ObtenerTodos().Any(p => p.Cliente?.Id == clienteId)
                || _facturaMPP.ObtenerTodos().Any(f => f.Cliente?.Id == clienteId);
        }

        private static void AsegurarHistorial(ClienteBE cliente)
        {
            if (cliente != null && cliente.Historial == null)
                cliente.Historial = new ClienteBE.HistorialClienteBE();
        }

        private static bool CoincideEmail(ClienteBE cliente, string email)
        {
            return !string.IsNullOrWhiteSpace(email)
                && CoincideTexto(cliente?.Email, email);
        }

        private static bool CoincideTexto(string valor1, string valor2)
        {
            return !string.IsNullOrWhiteSpace(valor1)
                && !string.IsNullOrWhiteSpace(valor2)
                && string.Equals(valor1.Trim(), valor2.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
