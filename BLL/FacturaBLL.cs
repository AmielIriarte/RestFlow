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

        public FacturaBLL()
        {
            _facturaMPP = new FacturaMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public void GenerarFactura(FacturaBE factura, int usuarioId)
        {
            if (factura.Total <= 0)
                throw new InvalidOperationException("El monto debe ser mayor a 0.");

            factura.Fecha = DateTime.Now;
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

        public List<FacturaBE> ObtenerActivas()
        {
            return _facturaMPP.ObtenerTodos().ToList();
        }

        public List<FacturaBE> ObtenerPendientesDePago()
        {
            return _facturaMPP.ObtenerTodos()
                .Where(f => CalcularSaldoPendiente(f) > 0)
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

            if (metodoPago == null)
                throw new InvalidOperationException("Seleccione un metodo de pago.");

            var saldoPendiente = CalcularSaldoPendiente(factura);
            if (saldoPendiente <= 0)
                throw new InvalidOperationException("La factura ya se encuentra pagada.");

            if (montoRecibido < saldoPendiente)
                throw new InvalidOperationException($"El monto recibido debe ser al menos ${saldoPendiente:N2}.");

            if (factura.Pagos == null)
                factura.Pagos = new List<PagoBE>();

            var fechaPago = DateTime.Now;
            var pagoId = factura.Pagos.Any() ? factura.Pagos.Max(p => p.Id) + 1 : 1;
            var pago = new PagoBE
            {
                Id = pagoId,
                Monto = saldoPendiente,
                Fecha = fechaPago,
                MetodoPago = metodoPago,
                Comprobante = new PagoBE.BEComprobantePago
                {
                    Id = pagoId,
                    FechaEmision = fechaPago,
                    Monto = saldoPendiente,
                    Detalle = $"Pago de factura {factura.Numero}"
                }
            };

            factura.Pagos.Add(pago);
            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Pago registrado para factura {factura.Numero} - Monto: ${pago.Monto:N2}");

            return pago;
        }

        public void MarcarPagada(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura {factura.Numero} pagada");
        }

        public void CancelarFactura(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura {factura.Numero} cancelada");
        }

        public decimal CalcularTotalPendiente()
        {
            return _facturaMPP.ObtenerTodos()
                .Sum(f => CalcularSaldoPendiente(f));
        }
    }
}
