using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    public class OrdenCompraBE
    {
        public const int EstadoPendiente = 0;
        public const int EstadoRecibida = 1;
        public const int EstadoCancelada = 2;
        public const int EstadoEnviada = 3;

        public OrdenCompraBE() { }

        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int Estado { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime? FechaRecepcion { get; set; }

        public UsuarioBE Administrador { get; set; }
        public ProveedorBE Proveedor { get; set; }
        public List<DetalleOrdenCompraBE> Detalles { get; set; } = new List<DetalleOrdenCompraBE>();

    }

    public class DetalleOrdenCompraBE
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public int CantidadRecibida { get; set; }
        public float PrecioTotal { get; set; }
        [XmlIgnore]
        public OrdenCompraBE OrdenCompra { get; set; }
        public InsumoBE Insumo { get; set; }

        public DetalleOrdenCompraBE() { }
    }
}

