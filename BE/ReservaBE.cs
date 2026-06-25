using System;
using Services;

namespace BE
{
    public class ReservaBE : IIdentificable
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoConfirmada = "Confirmada";
        public const string EstadoCancelada = "Cancelada";

        public ReservaBE() { }

        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int CantidadPersonas { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }

        public ClienteBE Cliente { get; set; }
        public MesaBE Mesa { get; set; }
        public BERecepcionista Recepcionista { get; set; }
    }
}
