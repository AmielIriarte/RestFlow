using System;
using Services;

namespace BE
{
    [Serializable]
    public class BackupBE : IIdentificable
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Ruta { get; set; } = string.Empty;
        public string UsuarioId { get; set; } = string.Empty;
        public long TamanoBytes { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public BackupBE() { }

        public BackupBE(int id, DateTime fechaHora, string ruta, string usuarioId, long tamanoBytes, string descripcion = "")
        {
            Id = id;
            FechaHora = fechaHora;
            Ruta = ruta;
            UsuarioId = usuarioId;
            TamanoBytes = tamanoBytes;
            Descripcion = descripcion;
        }
    }
}
