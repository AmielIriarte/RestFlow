using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Services;

namespace BE
{
    public class OrdenCompraBE : IIdentificable
    {
        public const int EstadoPendiente = 0;
        public const int EstadoRecibida = 1;
        public const int EstadoCancelada = 2;
        public const int EstadoEnviada = 3;

        public OrdenCompraBE() { }
        public OrdenCompraBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Fecha = DateTime.Parse(pO[1].ToString());
            Estado = int.Parse(pO[2].ToString());
        }
        public OrdenCompraBE(int pId, DateTime pFecha, int pEstado, AdministradorBE pAdmin, ProveedorBE pProv)
        {
            Id = pId;
            Fecha = pFecha;
            Estado = pEstado;
            Administrador = pAdmin;
            Proveedor = pProv;
        }
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int Estado { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime? FechaRecepcion { get; set; }

        public AdministradorBE Administrador { get; set; }
        public ProveedorBE Proveedor { get; set; }
        public List<DetalleOrdenCompraBE> Detalles { get; set; } = [];

        [XmlIgnore]
        public string EstadoDescripcion
        {
            get
            {
                if (Estado == EstadoRecibida) return "Recibida";
                if (Estado == EstadoCancelada) return "Cancelada";
                if (Estado == EstadoEnviada) return "Enviada";
                return "Pendiente";
            }
        }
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
        public DetalleOrdenCompraBE(object[] o)
        {
            Id = int.Parse(o[0].ToString());
            Cantidad = int.Parse(o[1].ToString());
            PrecioTotal = float.Parse(o[2].ToString());
        }
        public DetalleOrdenCompraBE(int id, int cant, float precio, OrdenCompraBE pOrden, InsumoBE insumo)
        {
            Id = id;
            Cantidad = cant; PrecioTotal = precio; OrdenCompra = pOrden; Insumo = insumo;
        }
    }
}

