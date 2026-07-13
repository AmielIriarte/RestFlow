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
        private readonly PedidoBLL _pedidoBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly MesaBLL _mesaBLL;

        public FacturaBLL()
        {
            _facturaMPP = new FacturaMPP();
            _pedidoBLL = new PedidoBLL();
            _clienteBLL = new ClienteBLL();
            _mesaBLL = new MesaBLL();
        }

        public void GenerarFactura(FacturaBE factura, int usuarioId)
        {
            if (factura == null)
                throw new InvalidOperationException("Factura inválida.");

            if (factura.Pedido?.Cliente != null && factura.Cliente == null)
                factura.Cliente = factura.Pedido.Cliente;

            if (factura.Cliente == null || factura.Cliente.Id <= 0)
                throw new InvalidOperationException("Seleccione un cliente.");

            if (factura.Pedido?.Id > 0 && YaExisteFacturaParaPedido(factura.Pedido.Id))
                throw new InvalidOperationException("El pedido seleccionado ya fue facturado.");

            if (factura.Pedido?.Id > 0 && !PedidoBE.EsEntregado(factura.Pedido.Estado))
                throw new InvalidOperationException("Solo se pueden facturar pedidos entregados.");

            NormalizarDetallesFactura(factura);
            factura.Subtotal = factura.Detalles.Sum(d => d.Subtotal);
            var descuentoAutomatico = CalcularDescuentoAutomatico(factura);
            factura.DescuentoAplicado = Math.Max(factura.DescuentoAplicado, descuentoAutomatico);

            if (factura.DescuentoAplicado < 0 || factura.DescuentoAplicado > factura.Subtotal)
                throw new InvalidOperationException("El descuento no puede superar el subtotal.");

            factura.Total = factura.Subtotal - factura.DescuentoAplicado;
            if (factura.Total <= 0)
                throw new InvalidOperationException("El monto debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(factura.Numero))
                factura.Numero = GenerarNumeroFactura();

            factura.Fecha = factura.Fecha == default ? DateTime.Now : factura.Fecha;
            factura.Pagos ??= new List<PagoBE>();
            ActualizarEstadoPago(factura);

            _facturaMPP.Crear(factura);
            LiberarMesaFacturada(factura, usuarioId);
            _clienteBLL.SincronizarHistorial(factura.Cliente.Id);
        }

        public FacturaBE ObtenerPorId(int facturaId)
        {
            return _facturaMPP.ObtenerPorId(facturaId);
        }

        public List<FacturaBE> ObtenerTodas()
        {
            return _facturaMPP.ObtenerTodos();
        }

        private void LiberarMesaFacturada(FacturaBE factura, int usuarioId)
        {
            var mesaId = factura.Pedido?.Mesa?.Id ?? 0;
            if (mesaId <= 0)
                return;

            var pedidosFacturados = new HashSet<int>(_facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f) && f.Pedido?.Id > 0)
                .Select(f => f.Pedido.Id));
            var existePedidoSinFacturar = _pedidoBLL.ObtenerTodos().Any(p => p.Mesa?.Id == mesaId
                && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase)
                && !pedidosFacturados.Contains(p.Id));

            if (!existePedidoSinFacturar)
                _mesaBLL.ActualizarEstado(mesaId, MesaBE.EstadoLibre, usuarioId);
        }

        public void GenerarPdfFactura(int facturaId, string ruta, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            SimplePdfDocument.Save(ruta, $"Factura {factura.Numero}", ConstruirLineasFactura(factura), "Courier");
        }

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            var pago = factura?.Pagos?.FirstOrDefault(p => p.Id == pagoId);
            if (factura == null || pago == null)
                throw new InvalidOperationException("Pago o factura no encontrados.");

            SimplePdfDocument.Save(ruta, $"Recibo {factura.Numero}-{pago.Id}", ConstruirLineasReciboUniforme(factura, pago), "Courier");
        }

        public List<PedidoBE> ObtenerPedidosFacturables()
        {
            var pedidosFacturados = new HashSet<int>(_facturaMPP.ObtenerTodos()
                .Where(f => !EsCancelada(f) && f.Pedido?.Id > 0)
                .Select(f => f.Pedido.Id));

            return _pedidoBLL.ObtenerTodos()
                .Where(p => PedidoBE.EsEntregado(p.Estado)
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

        public bool EsClienteFrecuente(ClienteBE cliente)
        {
            if (cliente == null || cliente.Id <= 0)
                return false;

            return _facturaMPP.ObtenerTodos()
                .Count(f => !EsCancelada(f) && f.Cliente?.Id == cliente.Id) > 8;
        }

        public decimal CalcularDescuentoClienteFrecuente(ClienteBE cliente, decimal montoBase)
        {
            if (!EsClienteFrecuente(cliente) || montoBase <= 0)
                return 0;

            return decimal.Round(montoBase * 0.05m, 2, MidpointRounding.AwayFromZero);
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

            if (!(metodoPago is PagoEfectivoBE) && montoRecibido > saldoPendiente)
                throw new InvalidOperationException("Tarjeta y transferencia no admiten un monto mayor al saldo pendiente.");

            if (factura.Pagos == null)
                factura.Pagos = new List<PagoBE>();

            var fechaPago = DateTime.Now;
            var pagoId = factura.Pagos.Any() ? factura.Pagos.Max(p => p.Id) + 1 : 1;
            var montoAplicado = montoRecibido > saldoPendiente ? saldoPendiente : montoRecibido;
            var pago = new PagoBE
            {
                Id = pagoId,
                Monto = montoAplicado,
                MontoRecibido = montoRecibido,
                Cambio = metodoPago is PagoEfectivoBE ? montoRecibido - montoAplicado : 0,
                Fecha = fechaPago,
                MetodoPago = metodoPago,
                Comprobante = new PagoBE.ComprobantePagoBE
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
        }

        public void CancelarFactura(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            factura.Estado = FacturaBE.EstadoCancelada;
            _facturaMPP.Actualizar(factura);
            _clienteBLL.SincronizarHistorial(factura.Cliente?.Id ?? 0);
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
            factura.Detalles ??= new List<DetalleFacturaBE>();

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

        private decimal CalcularDescuentoAutomatico(FacturaBE factura)
        {
            var descuentoPromociones = CalcularDescuentoPromociones(factura?.Pedido);
            var montoBaseFrecuente = Math.Max(0, (factura?.Subtotal ?? 0) - descuentoPromociones);
            var descuentoFrecuente = CalcularDescuentoClienteFrecuente(factura?.Cliente, montoBaseFrecuente);
            return descuentoPromociones + descuentoFrecuente;
        }

        private static decimal CalcularDescuentoPromociones(PedidoBE pedido)
        {
            if (pedido?.Detalles == null)
                return 0;

            return pedido.Detalles.Sum(detalle =>
            {
                var descuento = detalle.Item?.Descuento;
                if (descuento?.EstaVigente(DateTime.Now) != true)
                    return 0;

                return (decimal)detalle.PrecioTotal * (decimal)descuento.Valor / 100m;
            });
        }

        private static List<DetalleFacturaBE> MapearDetallesPedido(IEnumerable<DetallePedidoBE> detalles)
        {
            return detalles
                .Where(d => d != null)
                .Select((detalle, index) =>
                {
                    var subtotal = (decimal)detalle.PrecioTotal;
                    var cantidad = detalle.Cantidad <= 0 ? 1 : detalle.Cantidad;

                    return new DetalleFacturaBE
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

        private static List<DetalleFacturaBE> ObtenerDetallesFactura(FacturaBE factura)
        {
            if (factura.Detalles?.Any() == true)
                return factura.Detalles;

            if (factura.Pedido?.Detalles?.Any() == true)
            {
                return MapearDetallesPedido(factura.Pedido.Detalles);
            }

            return new List<DetalleFacturaBE>();
        }

        private List<string> ConstruirLineasFactura(FacturaBE factura)
        {
            var detalles = ObtenerDetallesFactura(factura);
            var lineas = new List<string>
            {
                string.Empty,
                "Razón Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                SeparadorLineasPdf(),
                $"Nro Comp.: {factura.Numero}     Fecha: {factura.Fecha:dd/MM/yyyy HH:mm}     Estado: {ObtenerEstadoPago(factura)}",
                $"Pedido: {(factura.Pedido?.Id > 0 ? factura.Pedido.Id.ToString() : "Manual")}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL CLIENTE",
                SeparadorLineasPdf(),
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                string.Empty,
                SeparadorLineasPdf(),
                "DETALLE DEL CONSUMO",
                SeparadorLineasPdf(),
                $"{ "Descripcion",-38}  {"Cant.",6} {"P. Unit.",12} {"Subtotal",12}",
                SeparadorLineasPdf()
            };

            if (detalles.Count == 0)
            {
                lineas.Add("Sin detalle cargado.");
            }
            else
            {
                foreach (var detalle in detalles)
                    lineas.Add($"{AcortarLineaPdf(detalle.Descripcion, 38),-38}  {detalle.Cantidad,6} {FormatearImporte(detalle.PrecioUnitario)} {FormatearImporte(detalle.Subtotal)}");
            }

            lineas.AddRange(new[]
            {
                SeparadorLineasPdf(),
                $"{"Subtotal:",40}         {FormatearImporte(factura.Subtotal), 12}",
                $"{"Descuento:",40}        {FormatearImporte(factura.DescuentoAplicado)}",
                $"{"Importe Total:",40}    {FormatearImporte(factura.Total)}",
                $"{"Pagado:",40}           {FormatearImporte(CalcularTotalPagado(factura))}",
                $"{"Saldo:",40}            {FormatearImporte(CalcularSaldoPendiente(factura))}",
                string.Empty,
                "Comprobante generado por RestFlow."
            });

            return lineas;
        }

        private List<string> ConstruirLineasRecibo(FacturaBE factura, PagoBE pago)
        {
            return new List<string>
            {
                "RESTFLOW",
                "RECIBO DE PAGO",
                SeparadorLineasPdf(),
                $"Factura: {factura.Numero}",
                $"Recibo: {factura.Numero}-{pago.Id:000}",
                $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm}",
                $"Cliente: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Método: {pago.MetodoPago?.Nombre ?? "No informado"}",
                SeparadorLineasPdf(),
                $"Monto recibido: {FormatearImporte(pago.MontoRecibido > 0 ? pago.MontoRecibido : pago.Monto)}",
                $"Monto aplicado: {FormatearImporte(pago.Monto)}",
                $"Cambio: {FormatearImporte(pago.Cambio)}",
                $"Saldo pendiente: {FormatearImporte(CalcularSaldoPendiente(factura))}",
                SeparadorLineasPdf(),
                "Pago registrado correctamente."
            };
        }

        private List<string> ConstruirLineasReciboUniforme(FacturaBE factura, PagoBE pago)
        {
            return new List<string>
            {
                string.Empty,
                "Razon Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                SeparadorLineasPdf(),
                $"Recibo: {factura.Numero}-{pago.Id:000}     Factura: {factura.Numero}",
                $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm}     Estado factura: {ObtenerEstadoPago(factura)}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL CLIENTE",
                SeparadorLineasPdf(),
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL PAGO",
                SeparadorLineasPdf(),
                $"Metodo: {pago.MetodoPago?.Nombre ?? "No informado"}",
                $"{"Monto recibido:",40}    {FormatearImporte(pago.MontoRecibido > 0 ? pago.MontoRecibido : pago.Monto)}",
                $"{"Monto aplicado:",40}    {FormatearImporte(pago.Monto)}",
                $"{"Cambio:",40}            {FormatearImporte(pago.Cambio)}",
                $"{"Saldo pendiente:",40}   {FormatearImporte(CalcularSaldoPendiente(factura))}",
                SeparadorLineasPdf(),
                "Pago registrado correctamente."
            };
        }

        private static string SeparadorLineasPdf()
        {
            return new string('-', 74);
        }

        private static string FormatearImporte(decimal importe, int ancho = 12)
        {
            return ("$" + importe.ToString("N2")).PadLeft(ancho);
        }

        private static string AcortarLineaPdf(string valor, int largoMaximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "-";

            valor = valor.Trim();
            if (valor.Length <= largoMaximo)
            {
                return valor;
            }
            else
            {
                return valor.Substring(0, largoMaximo - 3) + "...";
            }
        }

        private static bool EsCancelada(FacturaBE factura)
        {
            return factura?.Estado == FacturaBE.EstadoCancelada;
        }
    }
}
