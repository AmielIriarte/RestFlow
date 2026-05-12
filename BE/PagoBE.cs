using System;

namespace BE
{
    public class PagoBE
    {
        public PagoBE() { }
        public PagoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Monto = float.Parse(pO[1].ToString());
        }
        public PagoBE(int pId, float pMonto, MetodoPagoBE pMetodo, BEComprobantePago pComp)
        {
            Id = pId;
            Monto = pMonto;
            MetodoPago = pMetodo;
            Comprobante = pComp;
        }
        public int Id { get; set; }
        public float Monto { get; set; }
        public MetodoPagoBE MetodoPago { get; set; }
        public BEComprobantePago Comprobante { get; set; }

        public class BEComprobantePago
        {
            public int Id { get; set; }
            public DateTime FechaEmision { get; set; }
            public float Monto { get; set; }
            public string Detalle { get; set; }

            public BEComprobantePago() { }
            public BEComprobantePago(object[] pO)
            {
                Id = int.Parse(pO[0].ToString());
                FechaEmision = DateTime.Parse(pO[1].ToString());
                Monto = float.Parse(pO[2].ToString());
                Detalle = pO[3].ToString();
            }
            public BEComprobantePago(int pId, DateTime pFecha, float pMonto, string pDetalle)
            {
                Id = pId; FechaEmision = pFecha; Monto = pMonto; Detalle = pDetalle;
            }
        }
    }
}
