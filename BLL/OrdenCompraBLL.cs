using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class OrdenCompraBLL
    {
        private readonly OrdenCompraMPP _ordenCompraMPP;
        private readonly InsumoBLL _insumoBLL;
        private readonly BitacoraBLL _bitacoraBLL;

        public OrdenCompraBLL()
        {
            _ordenCompraMPP = new OrdenCompraMPP();
            _insumoBLL = new InsumoBLL();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<OrdenCompraBE> ObtenerTodos()
        {
            return _ordenCompraMPP.ObtenerTodos();
        }

        public List<OrdenCompraBE> ObtenerPendientes()
        {
            return ObtenerTodos()
                .Where(o => o.Estado == OrdenCompraBE.EstadoPendiente)
                .ToList();
        }

        public void Crear(OrdenCompraBE orden, int usuarioId)
        {
            Validar(orden);
            orden.Fecha = orden.Fecha == default ? DateTime.Now : orden.Fecha;
            orden.Estado = OrdenCompraBE.EstadoPendiente;
            _ordenCompraMPP.Crear(orden);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Orden de compra", $"Orden {orden.Id} - {orden.Proveedor?.Nombre}");
        }

        public void Recibir(int ordenId, int usuarioId)
        {
            var orden = _ordenCompraMPP.ObtenerPorId(ordenId);
            if (orden == null)
                throw new InvalidOperationException("Orden de compra no encontrada.");

            if (orden.Estado != OrdenCompraBE.EstadoPendiente)
                throw new InvalidOperationException("Solo se pueden recibir órdenes pendientes.");

            foreach (var detalle in orden.Detalles ?? new List<BEDetalleOrdenCompra>())
            {
                if (detalle.Insumo == null)
                    continue;

                _insumoBLL.AgregarStock(detalle.Insumo.Id, detalle.Cantidad, usuarioId);
            }

            orden.Estado = OrdenCompraBE.EstadoRecibida;
            _ordenCompraMPP.Actualizar(orden);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Orden de compra", $"Orden {orden.Id} recibida");
        }

        public void Cancelar(int ordenId, int usuarioId)
        {
            var orden = _ordenCompraMPP.ObtenerPorId(ordenId);
            if (orden == null)
                throw new InvalidOperationException("Orden de compra no encontrada.");

            if (orden.Estado == OrdenCompraBE.EstadoRecibida)
                throw new InvalidOperationException("No se puede cancelar una orden recibida.");

            orden.Estado = OrdenCompraBE.EstadoCancelada;
            _ordenCompraMPP.Actualizar(orden);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Orden de compra", $"Orden {orden.Id} cancelada");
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

                if (detalle.Cantidad <= 0)
                    throw new InvalidOperationException("La cantidad debe ser positiva.");

                if (detalle.PrecioTotal <= 0)
                    throw new InvalidOperationException("El precio total debe ser mayor a 0.");
            }
        }
    }
}
