using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    public class OrdenCompraBLL
    {
        private const int CantidadMaximaPorDetalle = 100;

        private readonly OrdenCompraMPP _ordenCompraMPP;
        private readonly UsuarioMPP _usuarioMPP;
        private readonly InsumoBLL _insumoBLL;
        private readonly IEmailService _emailService;
        private readonly IPdfDocumentService _pdfDocument;

        public OrdenCompraBLL()
        {
            _ordenCompraMPP = new OrdenCompraMPP();
            _usuarioMPP = new UsuarioMPP();
            _insumoBLL = new InsumoBLL();
            _emailService = new EmailService();
            _pdfDocument = new PdfDocumentService();
        }

        public static string ObtenerDescripcionEstado(OrdenCompraBE orden)
        {
            return ObtenerDescripcionEstado(orden?.Estado ?? OrdenCompraBE.EstadoPendiente);
        }

        public static string ObtenerDescripcionEstado(int estado)
        {
            if (estado == OrdenCompraBE.EstadoRecibida)
                return "Recibida";
            if (estado == OrdenCompraBE.EstadoCancelada)
                return "Cancelada";
            if (estado == OrdenCompraBE.EstadoEnviada)
                return "Enviada";

            return "Pendiente";
        }

        public List<OrdenCompraBE> ObtenerTodos()
        {
            var ordenes = _ordenCompraMPP.ObtenerTodos();
            ordenes.ForEach(NormalizarCompatibilidad);
            return ordenes;
        }

        public void AgregarDetalle(List<DetalleOrdenCompraBE> detalles, InsumoBE insumo, int cantidad, decimal precioUnitario)
        {
            if (detalles == null)
            {
                throw new InvalidOperationException("La orden no tiene una lista de detalles válida.");
            }
            if (insumo == null || insumo.Id <= 0)
            {
                throw new InvalidOperationException("Seleccione un insumo válido.");
            }
            if (cantidad <= 0 || cantidad > CantidadMaximaPorDetalle)
            {
                throw new InvalidOperationException($"La cantidad de cada insumo debe estar entre 1 y {CantidadMaximaPorDetalle}.");
            }
            if (precioUnitario <= 0)
            {
                throw new InvalidOperationException("El precio unitario debe ser mayor a 0.");
            }

            var existente = detalles.FirstOrDefault(d => d.Insumo?.Id == insumo.Id);
            if (existente != null && existente.Cantidad + cantidad > CantidadMaximaPorDetalle)
            {
                throw new InvalidOperationException($"La cantidad de cada insumo no puede superar {CantidadMaximaPorDetalle}.");
            }

            var subtotalAgregado = (float)(precioUnitario * cantidad);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                existente.PrecioTotal += subtotalAgregado;
                return;
            }

            detalles.Add(new DetalleOrdenCompraBE
            {
                Id = detalles.Count + 1,
                Insumo = insumo,
                Cantidad = cantidad,
                PrecioTotal = subtotalAgregado
            });
        }

        public decimal CalcularTotal(IEnumerable<DetalleOrdenCompraBE> detalles)
        {
            return detalles?.Sum(d => (decimal)d.PrecioTotal) ?? 0m;
        }

        public decimal CalcularPrecioUnitario(DetalleOrdenCompraBE detalle)
        {
            return detalle == null || detalle.Cantidad <= 0
                ? 0m
                : (decimal)detalle.PrecioTotal / detalle.Cantidad;
        }

        public void Crear(OrdenCompraBE orden, int usuarioId)
        {
            Validar(orden);
            orden.Administrador = UsuarioBLL.CrearReferencia(orden.Administrador) ?? CrearReferenciaUsuario(usuarioId);
            orden.Fecha = orden.Fecha == default ? DateTime.Now : orden.Fecha;
            orden.Estado = OrdenCompraBE.EstadoPendiente;
            foreach (var detalle in orden.Detalles)
            {
                detalle.CantidadRecibida = 0;
            }

            _ordenCompraMPP.Crear(orden);
        }

        public ResultadoEmailBE Enviar(int ordenId, int usuarioId)
        {
            var orden = ObtenerOrden(ordenId);
            if (orden.Estado != OrdenCompraBE.EstadoPendiente)
            {
                throw new InvalidOperationException("Solo se pueden enviar órdenes pendientes.");
            }

            orden.Estado = OrdenCompraBE.EstadoEnviada;
            orden.FechaEnvio = DateTime.Now;
            var resultado = _emailService.Enviar(
                orden.Proveedor?.Email,
                $"Orden de compra Nro {orden.Id}",
                ConstruirCuerpoCorreo(orden));

            _ordenCompraMPP.Actualizar(orden);
            return resultado;
        }

        public void Recibir(int ordenId, IDictionary<int, int> cantidadesRecibidas, int usuarioId)
        {
            var orden = ObtenerOrden(ordenId);
            if (orden.Estado != OrdenCompraBE.EstadoEnviada)
            {
                throw new InvalidOperationException("Solo se pueden recibir órdenes enviadas.");
            }
            if (cantidadesRecibidas == null)
            {
                throw new InvalidOperationException("Informe las cantidades recibidas.");
            }

            var recepciones = new List<Tuple<DetalleOrdenCompraBE, int>>();
            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                if (!cantidadesRecibidas.TryGetValue(detalle.Id, out var cantidadTotalRecibida))
                {
                    cantidadTotalRecibida = detalle.CantidadRecibida;
                }

                if (cantidadTotalRecibida < detalle.CantidadRecibida)
                {
                    throw new InvalidOperationException($"La cantidad recibida de {detalle.Insumo?.Nombre} no puede disminuir.");
                }
                if (cantidadTotalRecibida > detalle.Cantidad)
                {
                    throw new InvalidOperationException($"La cantidad recibida de {detalle.Insumo?.Nombre} supera la solicitada.");
                }

                var diferencia = cantidadTotalRecibida - detalle.CantidadRecibida;
                if (diferencia > 0)
                {
                    recepciones.Add(Tuple.Create(detalle, diferencia));
                }
            }

            if (!recepciones.Any())
            {
                throw new InvalidOperationException("Ingrese al menos una cantidad nueva recibida.");
            }

            foreach (var recepcion in recepciones)
            {
                var detalle = recepcion.Item1;
                if (detalle.Insumo == null)
                {
                    throw new InvalidOperationException("La orden contiene un insumo inválido.");
                }

                _insumoBLL.AgregarStock(detalle.Insumo.Id, recepcion.Item2);
                detalle.CantidadRecibida += recepcion.Item2;
            }

            var completa = orden.Detalles.All(d => d.CantidadRecibida == d.Cantidad);
            if (completa)
            {
                orden.Estado = OrdenCompraBE.EstadoRecibida;
                orden.FechaRecepcion = DateTime.Now;
            }

            _ordenCompraMPP.Actualizar(orden);
        }

        public void Cancelar(int ordenId, int usuarioId)
        {
            var orden = ObtenerOrden(ordenId);
            if (orden.Estado == OrdenCompraBE.EstadoRecibida)
            {
                throw new InvalidOperationException("No se puede cancelar una orden recibida.");
            }
            if ((orden.Detalles ?? new List<DetalleOrdenCompraBE>()).Any(d => d.CantidadRecibida > 0))
            {
                throw new InvalidOperationException("No se puede cancelar una orden con mercadería recibida.");
            }

            orden.Estado = OrdenCompraBE.EstadoCancelada;
            _ordenCompraMPP.Actualizar(orden);
        }

        public void GenerarPdf(int ordenId, string ruta)
        {
            var orden = ObtenerOrden(ordenId);
            _pdfDocument.ExportarPdf(ruta, $"Reposicion {orden.Id}", ConstruirLineasPdf(orden), "Courier");
        }

        private OrdenCompraBE ObtenerOrden(int ordenId)
        {
            var orden = _ordenCompraMPP.ObtenerPorId(ordenId)
                ?? throw new InvalidOperationException("Orden de compra no encontrada.");
            NormalizarCompatibilidad(orden);
            return orden;
        }

        private static void NormalizarCompatibilidad(OrdenCompraBE orden)
        {
            if (orden?.Estado != OrdenCompraBE.EstadoRecibida)
            {
                return;
            }

            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                if (detalle.CantidadRecibida == 0)
                {
                    detalle.CantidadRecibida = detalle.Cantidad;
                }
            }
        }

        private static void Validar(OrdenCompraBE orden)
        {
            if (orden == null)
            {
                throw new InvalidOperationException("Orden inválida.");
            }
            if (orden.Proveedor == null || orden.Proveedor.Id <= 0)
            {
                throw new InvalidOperationException("Seleccione un proveedor.");
            }
            if (orden.Detalles == null || !orden.Detalles.Any())
            {
                throw new InvalidOperationException("Agregue al menos un insumo.");
            }

            foreach (var detalle in orden.Detalles)
            {
                if (detalle.Insumo == null || detalle.Insumo.Id <= 0)
                {
                    throw new InvalidOperationException("Detalle con insumo inválido.");
                }
                if (detalle.Cantidad <= 0 || detalle.Cantidad > CantidadMaximaPorDetalle)
                {
                    throw new InvalidOperationException($"La cantidad de cada insumo debe estar entre 1 y {CantidadMaximaPorDetalle}.");
                }
                if (detalle.PrecioTotal <= 0)
                {
                    throw new InvalidOperationException("El precio total debe ser mayor a 0.");
                }
            }
        }

        private static string ConstruirCuerpoCorreo(OrdenCompraBE orden)
        {
            var lineas = new List<string>
            {
                $"Proveedor: {orden.Proveedor?.Nombre}",
                $"Orden de compra: {orden.Id}",
                $"Fecha: {orden.Fecha:dd/MM/yyyy HH:mm}",
                string.Empty,
                "Detalle:"
            };
            lineas.AddRange((orden.Detalles ?? new List<DetalleOrdenCompraBE>())
                .Select(d => $"- {d.Insumo?.Nombre}: {d.Cantidad} {d.Insumo?.UnidadMedida}"));
            lineas.Add(string.Empty);
            lineas.Add("Por favor, confirme disponibilidad y fecha estimada de entrega.");
            return string.Join(Environment.NewLine, lineas);
        }

        /// <summary>
        /// Armo las lineas para el contenido del PDF de la orden de compra.
        /// </summary>
        /// <param name="orden"></param>
        /// <returns></returns>
        private List<string> ConstruirLineasPdf(OrdenCompraBE orden)
        {
            var total = CalcularTotal(orden.Detalles);
            var lineas = new List<string>
            {
                string.Empty,
                "Razon Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                _pdfDocument.SeparadorLineasPdf(),
                $"Reposicion: {orden.Id}     Fecha: {orden.Fecha:dd/MM/yyyy HH:mm}     Estado: {ObtenerDescripcionEstado(orden)}",
                $"Generada por: {orden.Administrador?.Nombre ?? "-"}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DATOS DEL PROVEEDOR",
                _pdfDocument.SeparadorLineasPdf(),
                $"Nombre: {orden.Proveedor?.Nombre ?? "N/A"}",
                $"Email: {orden.Proveedor?.Email ?? "N/A"}",
                $"Telefono: {orden.Proveedor?.Telefono ?? "-"}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DETALLE DE LA REPOSICION",
                _pdfDocument.SeparadorLineasPdf(),
                $"{ "Insumo",-26} {"Solicitado",10} {"Recibido",10} {"Subtotal",12}",
                _pdfDocument.SeparadorLineasPdf()
            };

            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                lineas.Add(
                    $"{_pdfDocument.AcortarLineaPdf(detalle.Insumo?.Nombre ?? "N/A", 26),-26} {detalle.Cantidad,10} {detalle.CantidadRecibida,10} {_pdfDocument.FormatearValor((decimal)detalle.PrecioTotal)}");
            }

            lineas.Add(_pdfDocument.SeparadorLineasPdf());
            lineas.Add($"{ "Importe Total:",40}    {_pdfDocument.FormatearValor(total)}");
            lineas.Add(string.Empty);
            lineas.Add("Documento generado por RestFlow.");
            return lineas;
        }

        private UsuarioBE CrearReferenciaUsuario(int usuarioId)
        {
            return UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
        }
    }
}
