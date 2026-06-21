using System;

namespace CTRL_UI
{
    public class BackupVistaDTO
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; }
        public int CantidadArchivos { get; set; }
        public long TamanioTotal { get; set; }
        public string TamanioTotalFormateado { get; set; }
    }

    public class BackupArchivoDTO
    {
        public string Nombre { get; set; }
        public long Tamanio { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string TamanioFormateado { get; set; }
    }
}
