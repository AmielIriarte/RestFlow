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
                new BEPagoEfectivo(1, "Efectivo", "Pago en efectivo"),
                new BEPagoTarjeta(2, "Tarjeta", "Pago con tarjeta"),
                new BEPagoTransferencia(3, "Transferencia", "Pago por transferencia")
            };
        }

        private static MetodoPagoBE Clonar(MetodoPagoBE metodo)
        {
            if (metodo is BEPagoEfectivo)
                return new BEPagoEfectivo(metodo.Id, metodo.Nombre, metodo.Descripcion);

            if (metodo is BEPagoTarjeta)
                return new BEPagoTarjeta(metodo.Id, metodo.Nombre, metodo.Descripcion);

            if (metodo is BEPagoTransferencia)
                return new BEPagoTransferencia(metodo.Id, metodo.Nombre, metodo.Descripcion);

            return null;
        }
    }
}
