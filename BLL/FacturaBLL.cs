using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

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

            NormalizarDetallesFactura(factura);

            if (string.IsNullOrWhiteSpace(factura.Numero))
                factura.Numero = GenerarNumeroFactura();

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

        public void GenerarPdfFactura(int facturaId, string ruta, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            SimplePdfDocument.Save(ruta, $"Factura {factura.Numero}", ConstruirLineasPdf(factura));
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"PDF generado para factura {factura.Numero}");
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

        private string GenerarNumeroFactura()
        {
            var ultimoNumero = _facturaMPP.ObtenerTodos()
                .Select(f => ExtraerNumeroSecuencial(f.Numero))
                .DefaultIfEmpty(0)
                .Max();

            return $"F-{ultimoNumero + 1:000000}";
        }

        private static int ExtraerNumeroSecuencial(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                return 0;

            var digitosFinales = new string(numero
                .Reverse()
                .TakeWhile(char.IsDigit)
                .Reverse()
                .ToArray());

            return int.TryParse(digitosFinales, out var valor) ? valor : 0;
        }

        private static void NormalizarDetallesFactura(FacturaBE factura)
        {
            factura.Detalles ??= new List<BEDetalleFactura>();

            if (!factura.Detalles.Any() && factura.Pedido?.Detalles?.Any() == true)
                factura.Detalles = MapearDetallesPedido(factura.Pedido.Detalles);

            for (var i = 0; i < factura.Detalles.Count; i++)
            {
                var detalle = factura.Detalles[i];
                detalle.Id = detalle.Id <= 0 ? i + 1 : detalle.Id;
                detalle.Descripcion = string.IsNullOrWhiteSpace(detalle.Descripcion) ? "Item" : detalle.Descripcion.Trim();
                detalle.Cantidad = detalle.Cantidad <= 0 ? 1 : detalle.Cantidad;

                if (detalle.Subtotal <= 0 && detalle.PrecioUnitario > 0)
                    detalle.Subtotal = detalle.PrecioUnitario * detalle.Cantidad;

                if (detalle.PrecioUnitario <= 0 && detalle.Subtotal > 0)
                    detalle.PrecioUnitario = detalle.Subtotal / detalle.Cantidad;
            }
        }

        private static List<BEDetalleFactura> MapearDetallesPedido(IEnumerable<BEDetallePedido> detalles)
        {
            return detalles
                .Where(d => d != null)
                .Select((detalle, index) =>
                {
                    var subtotal = (decimal)detalle.PrecioTotal;
                    var cantidad = detalle.Cantidad <= 0 ? 1 : detalle.Cantidad;

                    return new BEDetalleFactura
                    {
                        Id = index + 1,
                        Descripcion = detalle.Item?.Nombre ?? "Item",
                        Cantidad = cantidad,
                        PrecioUnitario = subtotal / cantidad,
                        Subtotal = subtotal
                    };
                })
                .ToList();
        }

        private static List<BEDetalleFactura> ObtenerDetallesFactura(FacturaBE factura)
        {
            if (factura.Detalles?.Any() == true)
                return factura.Detalles;

            return factura.Pedido?.Detalles?.Any() == true
                ? MapearDetallesPedido(factura.Pedido.Detalles)
                : new List<BEDetalleFactura>();
        }

        private List<string> ConstruirLineasPdf(FacturaBE factura)
        {
            var detalles = ObtenerDetallesFactura(factura);
            var lineas = new List<string>
            {
                "RESTFLOW",
                "Sistema de gestion gastronomica",
                SeparadorPdf(),
                $"FACTURA: {factura.Numero}     FECHA: {factura.Fecha:dd/MM/yyyy HH:mm}     ESTADO: {ObtenerEstadoPago(factura)}",
                $"PEDIDO: {(factura.Pedido?.Id > 0 ? factura.Pedido.Id.ToString() : "Manual")}",
                SeparadorPdf(),
                "DATOS DEL CLIENTE",
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                SeparadorPdf(),
                "DETALLE DE CONSUMO",
                $"{"Descripcion",-30} {"Cant.",5} {"P.Unit.",12} {"Subtotal",12}",
                SeparadorPdf()
            };

            if (detalles.Count == 0)
            {
                lineas.Add("Sin detalle cargado.");
            }
            else
            {
                foreach (var detalle in detalles)
                    lineas.Add($"{AcortarPdf(detalle.Descripcion, 30),-30} {detalle.Cantidad,5} {FormatearImporte(detalle.PrecioUnitario),12} {FormatearImporte(detalle.Subtotal),12}");
            }

            lineas.AddRange(new[]
            {
                SeparadorPdf(),
                $"{"Subtotal:",-50}{FormatearImporte(factura.Subtotal),12}",
                $"{"Descuento:",-50}{FormatearImporte(factura.DescuentoAplicado),12}",
                $"{"TOTAL:",-50}{FormatearImporte(factura.Total),12}",
                $"{"Pagado:",-50}{FormatearImporte(CalcularTotalPagado(factura)),12}",
                $"{"Saldo:",-50}{FormatearImporte(CalcularSaldoPendiente(factura)),12}",
                string.Empty,
                "Comprobante generado por RestFlow."
            });

            if (factura.Pagos?.Any() == true)
            {
                lineas.Add(string.Empty);
                lineas.Add("PAGOS REGISTRADOS");
                lineas.Add($"{"Fecha",-18} {"Metodo",-22} {"Monto",12}");
                lineas.Add(SeparadorPdf());
                foreach (var pago in factura.Pagos)
                    lineas.Add($"{pago.Fecha:dd/MM/yyyy HH:mm} {AcortarPdf(pago.MetodoPago?.Nombre ?? "Metodo", 22),-22} {FormatearImporte(pago.Monto),12}");
            }

            return lineas;
        }

        private static string SeparadorPdf()
        {
            return new string('-', 74);
        }

        private static string FormatearImporte(decimal importe)
        {
            return $"${importe:N2}";
        }

        private static string AcortarPdf(string valor, int largoMaximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "-";

            valor = valor.Trim();
            return valor.Length <= largoMaximo
                ? valor
                : valor.Substring(0, largoMaximo - 3) + "...";
        }

        private static bool EsCancelada(FacturaBE factura)
        {
            return factura?.Estado == FacturaBE.EstadoCancelada;
        }
    }
}
