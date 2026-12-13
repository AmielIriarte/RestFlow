using System;
using System.Collections.Generic;

namespace BE
{
    public class FacturaBE
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoParcial = "Parcial";
        public const string EstadoPagada = "Pagada";
        public const string EstadoCancelada = "Cancelada";

        public FacturaBE() { }

        public int Id { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public ClienteBE Cliente { get; set; }
        public PedidoBE Pedido { get; set; }
        public UsuarioBE UsuarioFacturador { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DescuentoAplicado { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = EstadoPendiente;
        public List<DetalleFacturaBE> Detalles { get; set; } = new List<DetalleFacturaBE>();
        public List<PagoBE> Pagos { get; set; } = new List<PagoBE>();

    }

    public class DetalleFacturaBE
    {
        public DetalleFacturaBE() { }

        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
