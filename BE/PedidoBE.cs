using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    public class PedidoBE
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoEnPreparacion = "En Preparacion";
        public const string EstadoListo = "Listo";
        public const string EstadoFinalizado = "Finalizado";
        public const string EstadoEntregado = "Entregado";
        public const string EstadoCompletado = "Completado";
        public const string EstadoCancelado = "Cancelado";

        public PedidoBE() { }

        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }
        public MesaBE Mesa { get; set; }
        public ClienteBE Cliente { get; set; }
        public UsuarioBE Mozo { get; set; }
        public bool StockDescontado { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public List<DetallePedidoBE> Detalles { get; set; } = new List<DetallePedidoBE>();

    }

    public class DetallePedidoBE
    {
        public DetallePedidoBE() { }

        public int Id { get; set; }
        public int Cantidad { get; set; }
        public float PrecioTotal { get; set; }
        public int TiempoEstimadoTotal { get; set; }
        public string Descripcion { get; set; }
        public ItemMenuBE Item { get; set; }
    }
}
