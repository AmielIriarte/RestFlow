using System;
using Services;

namespace BE
{
    /// <summary>
    /// Representa un backup del sistema.
    /// Almacena información sobre cuándo se realizó y dónde está ubicado.
    /// </summary>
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

        /// <summary>
        /// Formato legible de la fecha del backup.
        /// </summary>
        public string FechaFormato => FechaHora.ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// Tamaño del backup en formato legible (KB, MB, etc.).
        /// </summary>
        public string TamanoFormato
        {
            get
            {
                const long KB = 1024;
                const long MB = KB * 1024;
                const long GB = MB * 1024;

                if (TamanoBytes >= GB)
                    return $"{(double)TamanoBytes / GB:F2} GB";
                if (TamanoBytes >= MB)
                    return $"{(double)TamanoBytes / MB:F2} MB";
                if (TamanoBytes >= KB)
                    return $"{(double)TamanoBytes / KB:F2} KB";
                return $"{TamanoBytes} B";
            }
        }

        public override string ToString()
        {
            return $"[{FechaFormato}] {TamanoFormato} - {Descripcion}";
        }
    }
}
