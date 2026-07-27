using System;

namespace BE
{
    [Serializable]
    public class BackupBE
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int CantidadArchivos { get; set; }
        public long TamanioTotal { get; set; }
        public string TamanioTotalFormateado
        {
            get { return FormatearTamanio(TamanioTotal); }
        }

        protected static string FormatearTamanio(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
    }

    [Serializable]
    public class BackupArchivoBE : BackupBE
    {
        public new string Nombre { get; set; } = string.Empty;
        public new string Ruta { get; set; } = string.Empty;
        public long Tamanio { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string TamanioFormateado
        {
            get { return FormatearTamanio(Tamanio); }
        }

    }
}
