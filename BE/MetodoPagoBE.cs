using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    [XmlInclude(typeof(PagoEfectivoBE))]
    [XmlInclude(typeof(PagoTarjetaBE))]
    [XmlInclude(typeof(PagoTransferenciaBE))]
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

    public class PagoEfectivoBE : MetodoPagoBE
    {
        public PagoEfectivoBE() { }
        public PagoEfectivoBE(object[] pO) : base(pO) { }
        public PagoEfectivoBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class PagoTarjetaBE : MetodoPagoBE
    {
        public PagoTarjetaBE() { }
        public PagoTarjetaBE(object[] pO) : base(pO) { }
        public PagoTarjetaBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class PagoTransferenciaBE : MetodoPagoBE
    {
        public PagoTransferenciaBE() { }
        public PagoTransferenciaBE(object[] pO) : base(pO) { }
        public PagoTransferenciaBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }
}
