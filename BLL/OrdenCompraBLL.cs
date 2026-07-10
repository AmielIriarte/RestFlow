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
        private readonly InsumoBLL _insumoBLL;
        private readonly EmailService _emailService;

        public OrdenCompraBLL()
        {
            _ordenCompraMPP = new OrdenCompraMPP();
            _insumoBLL = new InsumoBLL();
            _emailService = new EmailService();
        }

        public List<OrdenCompraBE> ObtenerTodos()
        {
            var ordenes = _ordenCompraMPP.ObtenerTodos();
            ordenes.ForEach(NormalizarCompatibilidad);
            return ordenes;
        }

        public List<OrdenCompraBE> ObtenerPendientes()
        {
            return _ordenCompraMPP.ObtenerTodos()
                .Where(o => o.Estado == OrdenCompraBE.EstadoPendiente
                    || o.Estado == OrdenCompraBE.EstadoEnviada)
                .ToList();
        }

        public void Crear(OrdenCompraBE orden, int usuarioId)
        {
            Validar(orden);
            orden.Fecha = orden.Fecha == default ? DateTime.Now : orden.Fecha;
            orden.Estado = OrdenCompraBE.EstadoPendiente;
            foreach (var detalle in orden.Detalles)
                detalle.CantidadRecibida = 0;

            _ordenCompraMPP.Crear(orden);
        }

        public ResultadoEmail Enviar(int ordenId, int usuarioId)
        {
            var orden = ObtenerOrden(ordenId);
            if (orden.Estado != OrdenCompraBE.EstadoPendiente)
                throw new InvalidOperationException("Solo se pueden enviar órdenes pendientes.");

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
                throw new InvalidOperationException("Solo se pueden recibir órdenes enviadas.");
            if (cantidadesRecibidas == null)
                throw new InvalidOperationException("Informe las cantidades recibidas.");

            var recepciones = new List<Tuple<DetalleOrdenCompraBE, int>>();
            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                if (!cantidadesRecibidas.TryGetValue(detalle.Id, out var cantidadTotalRecibida))
                    cantidadTotalRecibida = detalle.CantidadRecibida;

                if (cantidadTotalRecibida < detalle.CantidadRecibida)
                    throw new InvalidOperationException($"La cantidad recibida de {detalle.Insumo?.Nombre} no puede disminuir.");
                if (cantidadTotalRecibida > detalle.Cantidad)
                    throw new InvalidOperationException($"La cantidad recibida de {detalle.Insumo?.Nombre} supera la solicitada.");

                var diferencia = cantidadTotalRecibida - detalle.CantidadRecibida;
                if (diferencia > 0)
                    recepciones.Add(Tuple.Create(detalle, diferencia));
            }

            if (!recepciones.Any())
                throw new InvalidOperationException("Ingrese al menos una cantidad nueva recibida.");

            foreach (var recepcion in recepciones)
            {
                var detalle = recepcion.Item1;
                if (detalle.Insumo == null)
                    throw new InvalidOperationException("La orden contiene un insumo inválido.");

                _insumoBLL.AgregarStock(detalle.Insumo.Id, recepcion.Item2, usuarioId);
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
                throw new InvalidOperationException("No se puede cancelar una orden recibida.");
            if ((orden.Detalles ?? new List<DetalleOrdenCompraBE>()).Any(d => d.CantidadRecibida > 0))
                throw new InvalidOperationException("No se puede cancelar una orden con mercadería recibida.");

            orden.Estado = OrdenCompraBE.EstadoCancelada;
            _ordenCompraMPP.Actualizar(orden);
        }

        public void GenerarPdf(int ordenId, string ruta, int usuarioId)
        {
            var orden = ObtenerOrden(ordenId);
            SimplePdfDocument.Save(ruta, $"Reposicion {orden.Id}", ConstruirLineasPdfUniforme(orden), "Courier");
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
                return;

            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                if (detalle.CantidadRecibida == 0)
                    detalle.CantidadRecibida = detalle.Cantidad;
            }
        }

        private static void Validar(OrdenCompraBE orden)
        {
            if (orden == null)
                throw new InvalidOperationException("Orden inválida.");
            if (orden.Proveedor == null || orden.Proveedor.Id <= 0)
                throw new InvalidOperationException("Seleccione un proveedor.");
            if (orden.Detalles == null || !orden.Detalles.Any())
                throw new InvalidOperationException("Agregue al menos un insumo.");

            foreach (var detalle in orden.Detalles)
            {
                if (detalle.Insumo == null || detalle.Insumo.Id <= 0)
                    throw new InvalidOperationException("Detalle con insumo inválido.");
                if (detalle.Cantidad <= 0 || detalle.Cantidad > CantidadMaximaPorDetalle)
                    throw new InvalidOperationException($"La cantidad de cada insumo debe estar entre 1 y {CantidadMaximaPorDetalle}.");
                if (detalle.PrecioTotal <= 0)
                    throw new InvalidOperationException("El precio total debe ser mayor a 0.");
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

        private static List<string> ConstruirLineasPdf(OrdenCompraBE orden)
        {
            var lineas = new List<string>
            {
                "RESTFLOW",
                "ORDEN DE COMPRA",
                new string('-', 90),
                $"Orden: {orden.Id}    Estado: {orden.EstadoDescripcion}",
                $"Fecha: {orden.Fecha:dd/MM/yyyy HH:mm}",
                $"Proveedor: {orden.Proveedor?.Nombre ?? "N/A"}",
                $"Email: {orden.Proveedor?.Email ?? "N/A"}",
                new string('-', 90),
                $"{"Insumo",-35} {"Solicitado",12} {"Recibido",12} {"Subtotal",15}"
            };

            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                var nombre = detalle.Insumo?.Nombre ?? "N/A";
                if (nombre.Length > 35)
                    nombre = nombre.Substring(0, 32) + "...";
                lineas.Add($"{nombre,-35} {detalle.Cantidad,12} {detalle.CantidadRecibida,12} {detalle.PrecioTotal,15:N2}");
            }

            lineas.Add(new string('-', 90));
            lineas.Add($"TOTAL: {(orden.Detalles?.Sum(d => d.PrecioTotal) ?? 0):N2}");
            return lineas;
        }

        private static List<string> ConstruirLineasPdfUniforme(OrdenCompraBE orden)
        {
            var total = (decimal)(orden.Detalles?.Sum(d => d.PrecioTotal) ?? 0);
            var lineas = new List<string>
            {
                string.Empty,
                "Razon Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                SeparadorLineasPdf(),
                $"Reposicion: {orden.Id}     Fecha: {orden.Fecha:dd/MM/yyyy HH:mm}     Estado: {orden.EstadoDescripcion}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL PROVEEDOR",
                SeparadorLineasPdf(),
                $"Nombre: {orden.Proveedor?.Nombre ?? "N/A"}",
                $"Email: {orden.Proveedor?.Email ?? "N/A"}",
                $"Telefono: {orden.Proveedor?.Telefono ?? "-"}",
                string.Empty,
                SeparadorLineasPdf(),
                "DETALLE DE LA REPOSICION",
                SeparadorLineasPdf(),
                $"{ "Insumo",-26} {"Solicitado",10} {"Recibido",10} {"Subtotal",12}",
                SeparadorLineasPdf()
            };

            foreach (var detalle in orden.Detalles ?? new List<DetalleOrdenCompraBE>())
            {
                lineas.Add(
                    $"{AcortarLineaPdf(detalle.Insumo?.Nombre ?? "N/A", 26),-26} {detalle.Cantidad,10} {detalle.CantidadRecibida,10} {FormatearImporte(total: (decimal)detalle.PrecioTotal)}");
            }

            lineas.Add(SeparadorLineasPdf());
            lineas.Add($"{ "Importe Total:",40}    {FormatearImporte(total)}");
            lineas.Add(string.Empty);
            lineas.Add("Documento generado por RestFlow.");
            return lineas;
        }

        private static string SeparadorLineasPdf()
        {
            return new string('-', 74);
        }

        private static string FormatearImporte(decimal total, int ancho = 12)
        {
            return ("$" + total.ToString("N2")).PadLeft(ancho);
        }

        private static string AcortarLineaPdf(string valor, int largoMaximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "-";

            valor = valor.Trim();
            return valor.Length <= largoMaximo
                ? valor
                : valor.Substring(0, largoMaximo - 3) + "...";
        }
    }
}
