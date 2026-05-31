using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    [XmlInclude(typeof(BEPagoEfectivo))]
    [XmlInclude(typeof(BEPagoTarjeta))]
    [XmlInclude(typeof(BEPagoTransferencia))]
    public abstract class MetodoPagoBE
    {
        protected MetodoPagoBE() { }
        protected MetodoPagoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Nombre = pO[1].ToString();
            Descripcion = pO[2].ToString();
        }
        protected MetodoPagoBE(int pId, string pNombre, string pDescripcion)
        {
            Id = pId;
            Nombre = pNombre;
            Descripcion = pDescripcion;
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<PagoBE> Pagos { get; set; } = [];

        public override string ToString()
        {
            return Nombre;
        }
    }

    public class BEPagoEfectivo : MetodoPagoBE
    {
        public BEPagoEfectivo() { }
        public BEPagoEfectivo(object[] pO) : base(pO) { }
        public BEPagoEfectivo(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class BEPagoTarjeta : MetodoPagoBE
    {
        public BEPagoTarjeta() { }
        public BEPagoTarjeta(object[] pO) : base(pO) { }
        public BEPagoTarjeta(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class BEPagoTransferencia : MetodoPagoBE
    {
        public BEPagoTransferencia() { }
        public BEPagoTransferencia(object[] pO) : base(pO) { }
        public BEPagoTransferencia(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }
}
