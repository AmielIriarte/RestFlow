using System;

namespace BE
{
    public class ReservaBE
    {
        public const string EstadoPendiente = "Pendiente";
        public const string EstadoConfirmada = "Confirmada";
        public const string EstadoCancelada = "Cancelada";

        public ReservaBE() { }

        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int CantidadPersonas { get; set; }
        public int DuracionMinutos { get; set; } = 120;
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public DateTime? FechaConfirmacion { get; set; }
        public bool CorreoConfirmacionEnviado { get; set; }

        public ClienteBE Cliente { get; set; }
        public MesaBE Mesa { get; set; }
        public UsuarioBE Recepcionista { get; set; }
    }

    public class DisponibilidadMesaBE
    {
        public MesaBE Mesa { get; set; }
        public string Estado { get; set; }
        public string Motivo { get; set; }
        public bool Disponible { get; set; }
    }
}
