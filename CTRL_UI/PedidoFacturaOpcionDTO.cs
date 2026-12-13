using BE;
using System.Linq;

namespace CTRL_UI
{
    public class PedidoFacturaOpcionDTO
    {
        public PedidoFacturaOpcionDTO(PedidoBE pedido)
        {
            Pedido = pedido;
        }

        public PedidoBE Pedido { get; }

        public string Descripcion
        {
            get
            {
                if (Pedido == null || Pedido.Id == 0)
                {
                    return "Manual / sin pedido";
                }

                string cliente = Pedido.Cliente?.Nombre ?? "N/A";
                float total = Pedido.Detalles?.Sum(d => d.PrecioTotal) ?? 0;
                return $"Pedido {Pedido.Id} - {cliente} - ${total:N2} - {Pedido.Estado}";
            }
        }
    }
}
