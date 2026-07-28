using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    [XmlInclude(typeof(PagoEfectivoBE))]
    [XmlInclude(typeof(PagoTarjetaBE))]
    [XmlInclude(typeof(PagoTransferenciaBE))]
    public abstract class MetodoPagoBE : ICloneable
    {
        protected MetodoPagoBE()
        {
            Nombre = string.Empty;
            Descripcion = string.Empty;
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

        // Implemento la interfaz ICloneable para permitir la clonación de objetos tipo "métodos de pago"
        public MetodoPagoBE Clonar()
        {
            return (MetodoPagoBE)this.MemberwiseClone();
        }
        
        object ICloneable.Clone()
        {
            return this.Clonar();
        }
    }

    public class PagoEfectivoBE : MetodoPagoBE
    {
        public PagoEfectivoBE() : base() { }
        public PagoEfectivoBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class PagoTarjetaBE : MetodoPagoBE
    {
        public PagoTarjetaBE() : base() { }
        public PagoTarjetaBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class PagoTransferenciaBE : MetodoPagoBE
    {
        public PagoTransferenciaBE() : base() { }
        public PagoTransferenciaBE(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }
}
