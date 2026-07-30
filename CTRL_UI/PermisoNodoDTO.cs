using System.Collections.Generic;

namespace CTRL_UI
{
    /// <summary>
    /// Clase para visualizar los permisos y roles en el treeview
    /// </summary>
    public class PermisoNodoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public List<PermisoNodoDTO> Hijos { get; set; } = new List<PermisoNodoDTO>();

        public bool EsRol => Tipo == "Rol";

        public bool EsPermiso => Tipo == "Permiso";
    }
}
