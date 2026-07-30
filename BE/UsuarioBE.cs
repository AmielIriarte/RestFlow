using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    /// <summary>
    /// Clase del usuario del sistema. Hereda de PersonaBE
    /// </summary>
    public class UsuarioBE : PersonaBE
    {
        public UsuarioBE() { }

        public string Clave { get; set; } = string.Empty;
        public bool ClaveEncriptada { get; set; } = false;
        public bool Activo { get; set; } = true;

        // PermisosComposite puede ser un PermisoSimpleBE o un RolBE, por lo que especifico el tipo para serializarlo correctamente
        [XmlArray("Permisos")]
        [XmlArrayItem("PermisoSimpleBE", typeof(PermisoSimpleBE))]
        [XmlArrayItem("RolBE", typeof(RolBE))]
        public List<PermisosComposite> Permisos { get; set; } = new List<PermisosComposite>();
    }
}
