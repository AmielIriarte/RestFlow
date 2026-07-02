using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Services;

namespace BE
{
    public class PedidoBE : IIdentificable
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoEnPreparacion = "En Preparacion";
        public const string EstadoListo = "Listo";
        public const string EstadoFinalizado = "Finalizado";
        public const string EstadoEntregado = "Entregado";
        public const string EstadoCompletado = "Completado";
        public const string EstadoCancelado = "Cancelado";

        public PedidoBE() { }
        public PedidoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            FechaHora = DateTime.Parse(pO[1].ToString());
            Estado = pO[2].ToString();
            Cliente = new ClienteBE { Id = int.Parse(pO[3].ToString()) };
            Mozo = new MozoBE { Id = int.Parse(pO[4].ToString()) };
        }

        public PedidoBE(int pId, DateTime pFecha, string pEstado, ClienteBE pCliente, MozoBE pMozo)
        {
            Id = pId;
            FechaHora = pFecha;
            Estado = pEstado;
            Cliente = pCliente;
            Mozo = pMozo;
        }

        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }
        public MesaBE Mesa { get; set; }
        public ClienteBE Cliente { get; set; }
        public MozoBE Mozo { get; set; }
        public CocineroBE Cocinero { get; set; }
        public bool StockDescontado { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public List<DetallePedidoBE> Detalles { get; set; } = [];

        public static bool EsFinalizado(string estado)
        {
            return string.Equals(estado, EstadoFinalizado, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, EstadoListo, StringComparison.OrdinalIgnoreCase);
        }

        public static bool EsEntregado(string estado)
        {
            return string.Equals(estado, EstadoEntregado, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, EstadoCompletado, StringComparison.OrdinalIgnoreCase);
        }
    }

    public class DetallePedidoBE
    {
        public DetallePedidoBE() { }
        public DetallePedidoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Cantidad = int.Parse(pO[1].ToString());
            PrecioTotal = float.Parse(pO[2].ToString());
            TiempoEstimadoTotal = int.Parse(pO[3].ToString());
        }
        public DetallePedidoBE(int pId, int pCantidad, PedidoBE pPedido, ItemMenuBE pItem)
        {
            Id = pId;
            Cantidad = pCantidad;
            Pedido = pPedido;
            Item = pItem;
        }
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public float PrecioTotal { get; set; }
        public int TiempoEstimadoTotal { get; set; }

        [XmlIgnore]
        public PedidoBE Pedido { get; set; }

        public ItemMenuBE Item { get; set; }
    }
}
