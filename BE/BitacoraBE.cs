using System;
using Services;

namespace BE
{
    /// <summary>
    /// Representa un evento auditable del sistema.
    /// </summary>
    [Serializable]
    public class BitacoraBE : IIdentificable
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Detalle { get; set; } = string.Empty;
        public string UsuarioId { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty; // LOGIN, LOGOUT, BACKUP, RESTORE

        public BitacoraBE() { }

        public BitacoraBE(int id, DateTime fechaHora, string detalle, string usuarioId, string accion)
        {
            Id = id;
            FechaHora = fechaHora;
            Detalle = detalle;
            UsuarioId = usuarioId;
            Accion = accion;
        }
    }
}
