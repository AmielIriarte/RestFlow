using System.Collections.Generic;
using System.Linq;
using BE;

namespace BLL
{
    public class MetodoPagoBLL
    {
        public List<MetodoPagoBE> ObtenerTodos()
        {
            return CrearMetodosBase()
                .Select(Clonar)
                .ToList();
        }

        public MetodoPagoBE ObtenerPorId(int id)
        {
            var metodo = CrearMetodosBase().FirstOrDefault(m => m.Id == id);
            return metodo == null ? null : Clonar(metodo);
        }

        private static List<MetodoPagoBE> CrearMetodosBase()
        {
            return new List<MetodoPagoBE>
            {
                new PagoEfectivoBE(1, "Efectivo", "Pago en efectivo"),
                new PagoTarjetaBE(2, "Tarjeta", "Pago con tarjeta"),
                new PagoTransferenciaBE(3, "Transferencia", "Pago por transferencia")
            };
        }

        private static MetodoPagoBE Clonar(MetodoPagoBE metodo)
        {
            return metodo == null ? null : (MetodoPagoBE)metodo.Clone();
        }
    }
}
