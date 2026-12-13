using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace BE
{
    /// <summary>
    /// Clase del usuario del sistema. Hereda de PersonaBE
    /// </summary>
    public class UsuarioBE : PersonaBE
    {
        public UsuarioBE() 
        {
            Permisos = new List<PermisoComposite>();
        }

        public string Clave { get; set; } = string.Empty;
        public bool ClaveEncriptada { get; set; } = false;

        [XmlArray]
        private List<PermisoComposite> Permisos { get; set; }
        public void AgregarPermiso(PermisoComposite permiso)
        {
            if (permiso != null)
            {
                Permisos.Add(permiso);
            }

        }
        public void EliminarPermiso(PermisoComposite permiso)
        {
            if (permiso != null)
            {
                Permisos.Remove(permiso);
            }
        }

        public List<PermisoComposite> ObtenerPermisos()
        {
            return Permisos.ToList();
        }
    }
}
