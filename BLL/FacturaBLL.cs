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
            if (factura.MontoFinal <= 0)
                throw new InvalidOperationException("El monto debe ser mayor a 0.");

            factura.FechaEmision = DateTime.Now;
            _facturaMPP.Crear(factura);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Factura", $"Factura #{factura.Id} generada - Monto: ${factura.MontoFinal}");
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

        public void MarcarPagada(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura #{facturaId} pagada");
        }

        public void CancelarFactura(int facturaId, int usuarioId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            if (factura == null)
                throw new InvalidOperationException("Factura no encontrada.");

            _facturaMPP.Actualizar(factura);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Factura", $"Factura #{facturaId} cancelada");
        }

        public decimal CalcularTotalPendiente()
        {
            return (decimal)_facturaMPP.ObtenerTodos()
                .Sum(f => f.MontoFinal);
        }
    }
}
