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

        [XmlArray]
        private PagoEfectivoBE Efectivo { get; set; }
        [XmlArray]
        private PagoTarjetaBE Tarjeta { get; set; }
        [XmlArray]
        private PagoTransferenciaBE Transferencia { get; set; }

        [XmlIgnore]
        public MetodoPagoBE MetodoPago
        {
            get
            {
                if (Efectivo != null) return Efectivo;
                if (Tarjeta != null) return Tarjeta;
                if (Transferencia != null) return Transferencia;
                return null;
            }
            set
            {
                Efectivo = null;
                Tarjeta = null;
                Transferencia = null;

                if (value is PagoEfectivoBE efectivo)
                {
                    Efectivo = efectivo;
                }
                else if (value is PagoTarjetaBE tarjeta)
                {
                    Tarjeta = tarjeta;
                }
                else if (value is PagoTransferenciaBE transferencia)
                {
                    Transferencia = transferencia;
                }
            }
        }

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
