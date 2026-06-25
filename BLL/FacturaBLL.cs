using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class FacturaBLL
    {
        private readonly FacturaMPP _facturaMPP;
        private readonly BitacoraBLL _bitacoraBLL;
        private readonly PedidoBLL _pedidoBLL;

        public FacturaBLL()
        {
            _facturaMPP = new FacturaMPP();
            _bitacoraBLL = new BitacoraBLL();
            _pedidoBLL = new PedidoBLL();
        }

        public void GenerarFactura(FacturaBE factura, int usuarioId)
        {
            if (factura == null)
                throw new InvalidOperationException("Factura invalida.");

            if (factura.Pedido?.Cliente != null && factura.Cliente == null)
                factura.Cliente = factura.Pedido.Cliente;

            if (factura.Cliente == null || factura.Cliente.Id <= 0)
                throw new InvalidOperationException("Seleccione un cliente.");

            if (factura.Pedido?.Id > 0 && YaExisteFacturaParaPedido(factura.Pedido.Id))
                throw new InvalidOperationException("El pedido seleccionado ya fue facturado.");

            if (factura.Total <= 0)
                throw new InvalidOperationException("El monto debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(factura.Numero))
                factura.Numero = $"F-{DateTime.Now:yyyyMMddHHmmss}";

            factura.Fecha = factura.Fecha == default ? DateTime.Now : factura.Fecha;
            factura.Pagos ??= new List<PagoBE>();
            ActualizarEstadoPago(factura);

            _facturaMPP.Crear(factura);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Factura", $"Factura {factura.Numero} generada - Monto: ${factura.Total}");
        }

        public FacturaBE ObtenerPorId(int facturaId)
        {
            return _facturaMPP.ObtenerPorId(facturaId);
        }

        public List<FacturaBE> ObtenerTodas()
        {
            return _facturaMPP.ObtenerTodos();
        }

        public List<PedidoBE> ObtenerPedidosFacturables()
        {
            var pedidosFacturados = new HashSet<int>(_facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f) && f.Pedido?.Id > 0)
                .Select(f => f.Pedido.Id));

            return _pedidoBLL.ObtenerTodos()
                .Where(p => p.Estado != PedidoBE.EstadoCancelado
                    && p.Detalles?.Any() == true
                    && !pedidosFacturados.Contains(p.Id))
                .OrderByDescending(p => p.FechaHora)
                .ToList();
        }

        public List<FacturaBE> ObtenerActivas()
        {
            return _facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f))
                .ToList();
        }

        public List<FacturaBE> ObtenerPendientesDePago()
        {
            return _facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f) && CalcularSaldoPendiente(f) > 0)
                .ToList();
        }

        public decimal CalcularTotalPagado(FacturaBE factura)
        {
            if (factura?.Pagos == null)
                return 0;

            return factura.Pagos.Sum(p => p.Monto);
        }

        public decimal CalcularSaldoPendiente(FacturaBE factura)
        {
            if (factura == null)
                return 0;

            var saldo = factura.Total - CalcularTotalPagado(factura);
            return saldo < 0 ? 0 : saldo;
        }

        public PagoBE RegistrarPago(int facturaId, MetodoPagoBE metodoPago, decimal montoRecibido, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            if (EsCancelada(factura))
                throw new InvalidOperationException("La factura esta cancelada.");

            var saldoPendiente = CalcularSaldoPendiente(factura);
            if (saldoPendiente <= 0)
                throw new InvalidOperationException("La factura ya se encuentra pagada.");

            if (metodoPago == null)
                throw new InvalidOperationException("Seleccione un metodo de pago.");

            if (montoRecibido <= 0)
                throw new InvalidOperationException("El monto recibido debe ser mayor a 0.");

            if (factura.Pagos == null)
                factura.Pagos = new List<PagoBE>();

            var fechaPago = DateTime.Now;
            var pagoId = factura.Pagos.Any() ? factura.Pagos.Max(p => p.Id) + 1 : 1;
            var montoAplicado = montoRecibido > saldoPendiente ? saldoPendiente : montoRecibido;
            var pago = new PagoBE
            {
                Id = pagoId,
                Monto = montoAplicado,
                Fecha = fechaPago,
                MetodoPago = metodoPago,
                Comprobante = new PagoBE.BEComprobantePago
                {
                    Id = pagoId,
                    FechaEmision = fechaPago,
                    Monto = montoAplicado,
                    Detalle = $"Pago de factura {factura.Numero}"
                }
            };

            factura.Pagos.Add(pago);
            ActualizarEstadoPago(factura);
            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Pago registrado para factura {factura.Numero} - Monto: ${pago.Monto:N2}");

            return pago;
        }

        public void MarcarPagada(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            if (CalcularSaldoPendiente(factura) > 0)
                throw new InvalidOperationException("La factura todavia tiene saldo pendiente.");

            factura.Estado = FacturaBE.EstadoPagada;
            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura {factura.Numero} pagada");
        }

        public void CancelarFactura(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            factura.Estado = FacturaBE.EstadoCancelada;
            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura {factura.Numero} cancelada");
        }

        public decimal CalcularTotalPendiente()
        {
            return _facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f))
                .Sum(f => CalcularSaldoPendiente(f));
        }

        public string ObtenerEstadoPago(FacturaBE factura)
        {
            if (factura == null)
                return FacturaBE.EstadoPendiente;

            if (EsCancelada(factura))
                return FacturaBE.EstadoCancelada;

            var pagado = CalcularTotalPagado(factura);
            if (pagado <= 0)
                return FacturaBE.EstadoPendiente;

            return CalcularSaldoPendiente(factura) <= 0
                ? FacturaBE.EstadoPagada
                : FacturaBE.EstadoParcial;
        }

        private void ActualizarEstadoPago(FacturaBE factura)
        {
            factura.Estado = ObtenerEstadoPago(factura);
        }

        private bool YaExisteFacturaParaPedido(int pedidoId)
        {
            return _facturaMPP.ObtenerTodos()
                .Any(f => !EsCancelada(f) && f.Pedido?.Id == pedidoId);
        }

        private static bool EsCancelada(FacturaBE factura)
        {
            return factura?.Estado == FacturaBE.EstadoCancelada;
        }
    }
}
