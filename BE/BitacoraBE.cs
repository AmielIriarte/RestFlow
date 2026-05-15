using System;
using Services;

namespace BE
{
    /// <summary>
    /// Registra eventos importantes del sistema: login, logout, backup, restore, etc.
    /// Permite trazabilidad de acciones en el sistema.
    /// </summary>
    [Serializable]
    public class BitacoraBE : IIdentificable
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Detalle { get; set; } = string.Empty;
        public string UsuarioId { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty; // LOGIN, LOGOUT, BACKUP, RESTORE, ALTA, BAJA, MODIFICACION

        public BitacoraBE() { }

        public BitacoraBE(int id, DateTime fechaHora, string detalle, string usuarioId, string accion)
        {
            Id = id;
            FechaHora = fechaHora;
            Detalle = detalle;
            UsuarioId = usuarioId;
            Accion = accion;
        }

        public override string ToString()
        {
            return $"[{FechaHora:yyyy-MM-dd HH:mm:ss}] {Accion} - {Detalle} (Usuario: {UsuarioId})";
        }
    }
}
