using BE;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class MetodoPagoBLL
    {
        public MetodoPagoBLL() { }

        public List<MetodoPagoBE> ObtenerTodos()
        {
            return ObtenerMetodosPagoBase.Select(m => m.Clonar()).ToList();
        }

        public MetodoPagoBE ObtenerPorId(int id)
        {
            var metodoPago = ObtenerMetodosPagoBase.FirstOrDefault(m => m.Id == id);
            if (metodoPago == null) return null;
            return metodoPago.Clonar();
        }

        /// Lista de métodos de pago (inmutables)
        private static readonly List<MetodoPagoBE> ObtenerMetodosPagoBase = new List<MetodoPagoBE>
        {
            new PagoEfectivoBE(1, "Efectivo", "Pago en efectivo"),
            new PagoTarjetaBE(2, "Tarjeta", "Pago con tarjeta"),
            new PagoTransferenciaBE(3, "Transferencia", "Pago por transferencia")
        };

    }
}
