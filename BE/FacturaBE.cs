using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Services;

namespace BE
{
    public class FacturaBE : IIdentificable
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoParcial = "Parcial";
        public const string EstadoPagada = "Pagada";
        public const string EstadoCancelada = "Cancelada";

        public FacturaBE() { }

        public FacturaBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Numero = pO[1].ToString();
            Fecha = DateTime.Parse(pO[2].ToString());
            Subtotal = decimal.Parse(pO[3].ToString());
            DescuentoAplicado = decimal.Parse(pO[4].ToString());
            Total = decimal.Parse(pO[5].ToString());
        }

        public FacturaBE(int id, string numero, DateTime fecha, decimal subtotal, decimal descuento, decimal total)
        {
            Id = id;
            Numero = numero;
            Fecha = fecha;
            Subtotal = subtotal;
            DescuentoAplicado = descuento;
            Total = total;
        }

        public int Id { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public ClienteBE Cliente { get; set; }
        public PedidoBE Pedido { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DescuentoAplicado { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = EstadoPendiente;
        public List<DetalleFacturaBE> Detalles { get; set; } = [];
        public List<PagoBE> Pagos { get; set; } = [];

        [XmlIgnore]
        public decimal TotalPagado => Pagos?.Sum(p => p.Monto) ?? 0;

        [XmlIgnore]
        public decimal SaldoPendiente
        {
            get
            {
                var saldo = Total - TotalPagado;
                return saldo < 0 ? 0 : saldo;
            }
        }

        [XmlIgnore]
        public bool EstaCancelada => Estado == EstadoCancelada;
    }

    public class DetalleFacturaBE
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
