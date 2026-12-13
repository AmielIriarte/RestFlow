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
        private readonly UsuarioMPP _usuarioMPP;
        private readonly PedidoBLL _pedidoBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly MesaBLL _mesaBLL;
        private readonly IPdfDocumentService _pdfDocument;

        public FacturaBLL()
        {
            _facturaMPP = new FacturaMPP();
            _usuarioMPP = new UsuarioMPP();
            _pedidoBLL = new PedidoBLL();
            _clienteBLL = new ClienteBLL();
            _mesaBLL = new MesaBLL();
            _pdfDocument = new PdfDocumentService();
        }

        /// <summary>
        /// Genero la factura a partir de un pedido (o creado manualmente)
        /// </summary>
        /// <param name="factura"></param>
        /// <param name="usuario"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void GenerarFactura(FacturaBE factura, UsuarioBE usuario)
        {
            if (factura == null)
            {
                throw new InvalidOperationException("Factura inválida.");
            }

            // Obtengo todas las facturas existentes
            List<FacturaBE> facturasExistentes = _facturaMPP.ObtenerTodos();

            // Si la factura tiene un pedido asociado y no tiene cliente, asigno el cliente del pedido
            if (factura.Pedido?.Cliente != null && factura.Cliente == null)
            {
                factura.Cliente = factura.Pedido.Cliente;
            }

            // Valido que la factura tenga un cliente válido
            if (factura.Cliente == null || factura.Cliente.Id <= 0)
            {
                throw new InvalidOperationException("Seleccione un cliente.");
            }

            // Valido que la factura tenga un pedido válido (si tiene uno relacionado)
            if (factura.Pedido?.Id > 0 && ExisteFacturaParaPedido(factura.Pedido.Id, facturasExistentes))
            {
                throw new InvalidOperationException("El pedido seleccionado ya fue facturado.");
            }

            // Valido que el pedido haya sido entregado antes
            if (factura.Pedido?.Id > 0 && !PedidoBLL.EsEntregado(factura.Pedido.Estado))
            {
                throw new InvalidOperationException("Solo se pueden facturar pedidos entregados.");
            }

            // Normalizo los detalles de la factura y calculo los totales/subtotales/descuentos
            NormalizarDetallesFactura(factura);
            if (factura.Pedido?.Id > 0)
            {
                factura.Subtotal = (decimal)factura.Pedido.Detalles.Sum(d => d.PrecioTotal);
            } else
            {
                factura.Subtotal = factura.Detalles.Sum(d => d.Subtotal);
            }
            decimal descuentoAutomatico = CalcularDescuentoAutomatico(factura, facturasExistentes);
            factura.DescuentoAplicado = Math.Max(factura.DescuentoAplicado, descuentoAutomatico);

            // Valido que el descuento aplicado no supere el subtotal
            if (factura.DescuentoAplicado < 0 || factura.DescuentoAplicado > factura.Subtotal)
                throw new InvalidOperationException("El descuento no puede superar el subtotal.");

            // Calculo el total de la factura y valido que sea mayor a 0
            factura.Total = factura.Subtotal - factura.DescuentoAplicado;
            if (factura.Total <= 0)
            {
                throw new InvalidOperationException("El monto debe ser mayor a 0.");
            }

            // Genero un número de factura único
            factura.Numero = GenerarNumeroFactura(facturasExistentes);
            // Fecha de emisión
            factura.Fecha = factura.Fecha == default ? DateTime.Now : factura.Fecha;
            // Hago referencia al usuario que genera la factura
            factura.UsuarioFacturador = CrearReferenciaUsuario(usuario.Id);
            // Inicializo la lista de pagos
            factura.Pagos = new List<PagoBE>();
            ActualizarEstadoPago(factura);

            _facturaMPP.Crear(factura);
            facturasExistentes.Add(factura);
            // Libero la mesa relacionada a la factura (si ya no hay pedidos pendientes)
            LiberarMesaFacturada(factura, facturasExistentes);
            _clienteBLL.SincronizarHistorial(factura.Cliente.Id);
        }

        public FacturaBE ObtenerPorId(int facturaId)
        {   // Obtengo una lista de facturas por Id
            return _facturaMPP.ObtenerPorId(facturaId);
        }

        public List<FacturaBE> ObtenerTodas()
        {   // Obtengo la lista completa de facturas
            return _facturaMPP.ObtenerTodos();
        }

        private bool ExisteFacturaParaPedido(int pedidoId, IEnumerable<FacturaBE> facturas)
        {
            return facturas.Any(f => !EsCancelada(f) && f.Pedido?.Id == pedidoId);
        }

        /// <summary>
        /// Libera la mesa relacionada a la factura si ya no hay pedidos pendientes a facturar en dicha mesa.
        /// </summary>
        /// <param name="factura"></param>
        /// <param name="facturas"></param>
        private void LiberarMesaFacturada(FacturaBE factura, IEnumerable<FacturaBE> facturas)
        {   // Obtengo la mesa asociada a la factura
            MesaBE mesa = factura.Pedido?.Mesa ?? null;
            if (mesa != null)
            {
                HashSet<int> pedidosFacturados = new HashSet<int>(facturas.Where(
                    f => !EsCancelada(f) && f.Pedido?.Id > 0).Select(f => f.Pedido.Id));

                bool existePedidoSinFacturar = _pedidoBLL.ObtenerTodos().Any(p => p.Mesa?.Id == mesa.Id
                    && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase)
                    && !pedidosFacturados.Contains(p.Id));

                if (!existePedidoSinFacturar)
                {
                    _mesaBLL.ActualizarEstado(mesa, MesaBE.EstadoLibre);
                }
            }
        }

        /// <summary>
        /// Genera un archivo PDF de la factura y lo guarda en la ruta especificada.
        /// </summary>
        /// <param name="facturaId"></param>
        /// <param name="ruta"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void GenerarPdfFactura(int facturaId, string ruta)
        {
            FacturaBE factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
            {
                throw new InvalidOperationException("Factura no encontrada.");
            }

            // Usa el servicio de PdfDocumentService
            _pdfDocument.ExportarPdf(ruta, $"Factura {factura.Numero}", ConstruirLineasFactura(factura), "Courier");
        }

        public List<PedidoBE> ObtenerPedidosFacturables()
        {
            HashSet<int> pedidosFacturados = new HashSet<int>(_facturaMPP.ObtenerTodos().Where(
                f => !EsCancelada(f) && f.Pedido?.Id > 0).Select(f => f.Pedido.Id));

            return _pedidoBLL.ObtenerTodos().Where(
                p => PedidoBLL.EsEntregado(p.Estado) && p.Detalles?.Any() == true && !pedidosFacturados.Contains(p.Id))
                .OrderByDescending(p => p.FechaHora).ToList();
        }

        public List<FacturaBE> ObtenerActivas()
        {
            return _facturaMPP.ObtenerTodos().Where(f => !EsCancelada(f)).ToList();
        }

        /// <summary>
        /// Calcula el total pagado de una factura (suma los montos del pago)
        /// </summary>
        /// <param name="factura"></param>
        /// <returns></returns>
        public decimal CalcularTotalPagado(FacturaBE factura)
        {
            if (factura?.Pagos == null)
            {
                return 0;
            }

            return factura.Pagos.Sum(p => p.Monto);
        }

        public decimal CalcularSaldoPendiente(FacturaBE factura)
        {
            if (factura == null)
            {
                return 0;
            }

            decimal saldo = factura.Total - CalcularTotalPagado(factura);
            return saldo < 0 ? 0 : saldo;
        }

        /// <summary>
        /// Registra un pago para una factura existente
        /// </summary>
        /// <param name="facturaId"></param>
        /// <param name="metodoPago"></param>
        /// <param name="montoRecibido"></param>
        /// <param name="usuarioId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public PagoBE RegistrarPago(int facturaId, MetodoPagoBE metodoPago, decimal montoRecibido, int usuarioId)
        {
            FacturaBE factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
            {
                throw new InvalidOperationException("Factura no encontrada.");
            }

            if (EsCancelada(factura))
            {
                throw new InvalidOperationException("La factura esta cancelada.");
            }

            decimal saldoPendiente = CalcularSaldoPendiente(factura);
            if (saldoPendiente <= 0)
            {
                throw new InvalidOperationException("La factura ya se encuentra pagada.");
            }

            if (metodoPago == null)
            {
                throw new InvalidOperationException("Seleccione un metodo de pago.");
            }

            if (montoRecibido <= 0)
            {
                throw new InvalidOperationException("El monto recibido debe ser mayor a 0.");
            }

            if (!(metodoPago is PagoEfectivoBE) && montoRecibido > saldoPendiente)
            {
                throw new InvalidOperationException("Tarjeta y transferencia no admiten un monto mayor al saldo pendiente.");
            }

            if (factura.Pagos == null)
            {
                factura.Pagos = new List<PagoBE>();
            }

            DateTime fechaPago = DateTime.Now;
            int pagoId = factura.Pagos.Any() ? factura.Pagos.Max(p => p.Id) + 1 : 1;
            decimal montoAplicado = montoRecibido > saldoPendiente ? saldoPendiente : montoRecibido;
            PagoBE pago = new PagoBE
            {
                Id = pagoId,
                Monto = montoAplicado,
                MontoRecibido = montoRecibido,
                Cambio = metodoPago is PagoEfectivoBE ? montoRecibido - montoAplicado : 0,
                Fecha = fechaPago,
                UsuarioCobrador = CrearReferenciaUsuario(usuarioId),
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

        /// <summary>
        /// Retorna el estado de la factura según los pagos realizados y su total
        /// </summary>
        /// <param name="factura"></param>
        /// <returns></returns>
        public string ObtenerEstadoPago(FacturaBE factura)
        {
            if (factura == null)
            {
                return FacturaBE.EstadoPendiente;
            }

            if (EsCancelada(factura))
            {
                return FacturaBE.EstadoCancelada;
            }

            decimal pagado = CalcularTotalPagado(factura);
            if (pagado <= 0)
            {
                return FacturaBE.EstadoPendiente;
            }

            return CalcularSaldoPendiente(factura) <= 0 ? FacturaBE.EstadoPagada : FacturaBE.EstadoParcial;
        }

        private void ActualizarEstadoPago(FacturaBE factura)
        {
            factura.Estado = ObtenerEstadoPago(factura);
        }

        private string GenerarNumeroFactura(IEnumerable<FacturaBE> facturas)
        {
            decimal ultimoNumero = facturas.Select(f => ExtraerNumeroSecuencial(f.Numero)).DefaultIfEmpty(0).Max();

            return $"F-{ultimoNumero + 1:000000}";
        }

        private int ExtraerNumeroSecuencial(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
            {
                return 0;
            }

            string digitosFinales = new string(numero.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());

            return int.TryParse(digitosFinales, out int valor) ? valor : 0;
        }

        /// <summary>
        /// Normaliza los detalles de la factura; se asegura que tenga valores consistentes y válidos.
        /// </summary>
        /// <param name="factura"></param>
        private void NormalizarDetallesFactura(FacturaBE factura)
        {
            factura.Detalles ??= new List<DetalleFacturaBE>();

            if (!factura.Detalles.Any() && factura.Pedido?.Detalles?.Any() == true)
            {
                factura.Detalles = MapearDetallesPedido(factura.Pedido.Detalles);
            }

            for (int i = 0; i < factura.Detalles.Count; i++)
            {
                DetalleFacturaBE detalle = factura.Detalles[i];
                detalle.Id = detalle.Id <= 0 ? i + 1 : detalle.Id;
                detalle.Descripcion = string.IsNullOrWhiteSpace(detalle.Descripcion) ? "Item" : detalle.Descripcion.Trim();
                detalle.Cantidad = detalle.Cantidad <= 0 ? 1 : detalle.Cantidad;

                if (detalle.Subtotal <= 0 && detalle.PrecioUnitario > 0)
                {
                    detalle.Subtotal = detalle.PrecioUnitario * detalle.Cantidad;
                }

                if (detalle.PrecioUnitario <= 0 && detalle.Subtotal > 0)
                {
                    detalle.PrecioUnitario = detalle.Subtotal / detalle.Cantidad;
                }
            }
        }

        public decimal CalcularDescuentoClienteFrecuente(
            ClienteBE cliente,
            decimal montoBase,
            IEnumerable<FacturaBE> facturas)
        {
            // Si no es cliente frecuente o el monto es menor/igual a 0, no aplico el descuento
            if (!EsClienteFrecuente(cliente, facturas) || montoBase <= 0)
            {
                return 0;
            }

            return decimal.Round(montoBase * 0.05m, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Determina si un cliente es frecuente o no (según la cantidad de facturas no canceladas que tenga)
        /// </summary>
        /// <param name="cliente"></param>
        /// <param name="facturas"></param>
        /// <returns></returns>
        private bool EsClienteFrecuente(ClienteBE cliente, IEnumerable<FacturaBE> facturas)
        {
            if (cliente == null || cliente.Id <= 0)
            {
                return false;
            }

            // Cuento la cantidad de facturas no canceladas del cliente y verifico que sea mayor a 7
            return facturas.Count(f => !EsCancelada(f) && f.Cliente?.Id == cliente.Id) > 7;
        }

        private decimal CalcularDescuentoAutomatico(FacturaBE factura, IEnumerable<FacturaBE> facturas)
        {
            decimal descuentoPromociones = CalcularDescuentoPromociones(factura?.Pedido);
            decimal montoBaseFrecuente = Math.Max(0, (factura?.Subtotal ?? 0) - descuentoPromociones);
            decimal descuentoFrecuente = CalcularDescuentoClienteFrecuente(factura?.Cliente, montoBaseFrecuente, facturas);
            return descuentoPromociones + descuentoFrecuente;
        }

        private static decimal CalcularDescuentoPromociones(PedidoBE pedido)
        {
            if (pedido?.Detalles == null)
            {
                return 0;
            }

            return pedido.Detalles.Sum(detalle =>
            {
                DescuentoBE descuento = detalle.Item?.Descuento;
                if (!ItemMenuBLL.EsDescuentoVigente(descuento, DateTime.Now))
                {
                    return 0;
                }

                return (decimal)detalle.PrecioTotal * (decimal)descuento.Valor / 100m;
            });
        }

        private static List<DetalleFacturaBE> MapearDetallesPedido(IEnumerable<DetallePedidoBE> detalles)
        {
            return detalles.Where(d => d != null).Select((detalle, index) => 
            {
                decimal subtotal = (decimal)detalle.PrecioTotal;
                int cantidad = detalle.Cantidad <= 0 ? 1 : detalle.Cantidad;

                return new DetalleFacturaBE
                {
                    Id = index + 1,
                    Descripcion = detalle.Item?.Nombre ?? "Item",
                    Cantidad = cantidad,
                    PrecioUnitario = subtotal / cantidad,
                    Subtotal = subtotal
                };
            }).ToList();
        }

        private static List<DetalleFacturaBE> ObtenerDetallesFactura(FacturaBE factura)
        {
            if (factura.Detalles?.Any() == true)
            {
                return factura.Detalles;
            }

            if (factura.Pedido?.Detalles?.Any() == true)
            {
                return MapearDetallesPedido(factura.Pedido.Detalles);
            }

            return new List<DetalleFacturaBE>();
        }

        /// <summary>
        /// Arma las líneas de texto del contenido del PDF de la factura.
        /// </summary>
        /// <param name="factura"></param>
        /// <returns></returns>
        private List<string> ConstruirLineasFactura(FacturaBE factura)
        {
            List<DetalleFacturaBE> detalles = ObtenerDetallesFactura(factura);
            List<string> lineas = new List<string>
            {
                string.Empty,
                "Razón Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                _pdfDocument.SeparadorLineasPdf(),
                $"Nro Comp.: {factura.Numero}     Fecha: {factura.Fecha:dd/MM/yyyy HH:mm}     Estado: {ObtenerEstadoPago(factura)}",
                $"Pedido: {(factura.Pedido?.Id > 0 ? factura.Pedido.Id.ToString() : "Manual")}",
                $"Facturada por: {factura.UsuarioFacturador?.Nombre ?? "-"}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DATOS DEL CLIENTE",
                _pdfDocument.SeparadorLineasPdf(),
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DETALLE DEL CONSUMO",
                _pdfDocument.SeparadorLineasPdf(),
                $"{ "Descripcion",-38}  {"Cant.",6} {"P. Unit.",12} {"Subtotal",12}",
                _pdfDocument.SeparadorLineasPdf()
            };

            if (detalles.Count == 0)
            {
                lineas.Add("Sin detalle cargado.");
            }
            else
            {
                foreach (DetalleFacturaBE detalle in detalles)
                {
                    lineas.Add(
                        $"{_pdfDocument.AcortarLineaPdf(detalle.Descripcion, 38),-38}  {detalle.Cantidad,6} {_pdfDocument.FormatearValor(detalle.PrecioUnitario)} {_pdfDocument.FormatearValor(detalle.Subtotal)}"
                        );
                }
            }

            lineas.AddRange(new[]
            {
                _pdfDocument.SeparadorLineasPdf(),
                $"{"Subtotal:",58}  {_pdfDocument.FormatearValor(factura.Subtotal), 12}",
                $"{"Descuento:",58}  {_pdfDocument.FormatearValor(factura.DescuentoAplicado), 12}",
                $"{"Importe Total:",58}  {_pdfDocument.FormatearValor(factura.Total), 12}",
                $"{"Pagado:",58}  {_pdfDocument.FormatearValor(CalcularTotalPagado(factura)), 12}",
                $"{"Pendiente:",58}  {_pdfDocument.FormatearValor(CalcularSaldoPendiente(factura)), 12}",
                string.Empty,
                "Comprobante generado por RestFlow."
            });

            return lineas;
        }

        private static bool EsCancelada(FacturaBE factura)
        {
            return factura?.Estado == FacturaBE.EstadoCancelada;
        }

        private UsuarioBE CrearReferenciaUsuario(int usuarioId)
        {
            return UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
        }
    }
}
