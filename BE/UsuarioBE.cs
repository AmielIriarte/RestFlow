using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    public class UsuarioBE : PersonaBE
    {
        public UsuarioBE() { }

        public string Clave { get; set; } = string.Empty;
        public bool ClaveEncriptada { get; set; } = false;
        public bool Activo { get; set; } = true;

        [XmlArray("Permisos")]
        [XmlArrayItem("PermisoSimpleBE", typeof(PermisoSimpleBE))]
        [XmlArrayItem("RolBE", typeof(RolBE))]
        public List<PermisosComposite> Permisos { get; set; } = new List<PermisosComposite>();
    }
}
