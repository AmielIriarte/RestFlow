using System;
using System.Xml.Serialization;

namespace BE
{
    public class PagoBE
    {
        public PagoBE() { }

        public int Id { get; set; }
        public decimal Monto { get; set; }
        public decimal MontoRecibido { get; set; }
        public decimal Cambio { get; set; }
        public DateTime Fecha { get; set; }
        public UsuarioBE UsuarioCobrador { get; set; }

        [XmlElement("Efectivo", typeof(PagoEfectivoBE))]
        [XmlElement("Tarjeta", typeof(PagoTarjetaBE))]
        [XmlElement("Transferencia", typeof(PagoTransferenciaBE))]
        public MetodoPagoBE MetodoPago { get; set; }

        public ComprobantePagoBE Comprobante { get; set; }

        public class ComprobantePagoBE
        {
            public ComprobantePagoBE() { }

            public int Id { get; set; }
            public DateTime FechaEmision { get; set; }
            public decimal Monto { get; set; }
            public string Detalle { get; set; }
        }
    }
}
