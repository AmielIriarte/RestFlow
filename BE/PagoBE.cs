using System;
using System.Xml.Serialization;

namespace BE
{
    public class PagoBE
    {
        public PagoBE() { }

        public PagoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Monto = decimal.Parse(pO[1].ToString());
            Fecha = pO.Length > 2 ? DateTime.Parse(pO[2].ToString()) : DateTime.Now;
        }

        public PagoBE(int pId, decimal pMonto, MetodoPagoBE pMetodo, BEComprobantePago pComp)
        {
            Id = pId;
            Monto = pMonto;
            MetodoPago = pMetodo;
            Comprobante = pComp;
            Fecha = pComp?.FechaEmision ?? DateTime.Now;
        }

        public int Id { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }

        [XmlElement("Efectivo", typeof(BEPagoEfectivo))]
        [XmlElement("Tarjeta", typeof(BEPagoTarjeta))]
        [XmlElement("Transferencia", typeof(BEPagoTransferencia))]
        public MetodoPagoBE MetodoPago { get; set; }

        public BEComprobantePago Comprobante { get; set; }

        public class BEComprobantePago
        {
            public int Id { get; set; }
            public DateTime FechaEmision { get; set; }
            public decimal Monto { get; set; }
            public string Detalle { get; set; }

            public BEComprobantePago() { }

            public BEComprobantePago(object[] pO)
            {
                Id = int.Parse(pO[0].ToString());
                FechaEmision = DateTime.Parse(pO[1].ToString());
                Monto = decimal.Parse(pO[2].ToString());
                Detalle = pO[3].ToString();
            }

            public BEComprobantePago(int pId, DateTime pFecha, decimal pMonto, string pDetalle)
            {
                Id = pId;
                FechaEmision = pFecha;
                Monto = pMonto;
                Detalle = pDetalle;
            }
        }
    }
}
