using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Services
{
    // Gestión de accesos con el patrón Composite
    [XmlInclude(typeof(PermisoSimple))]
    [XmlInclude(typeof(Rol))]
    public abstract class PermisoComponent : IIdentificable
    {
        protected PermisoComponent()
        {
            Nombre = string.Empty;
        }

        public int Id { get; set; }

        public PermisoComponent(string pNombre)
        {
            Nombre = pNombre;
        }

        public abstract bool TienePermiso(string nombrePermiso);
        public string Nombre { get; set; }
        public abstract void AgregarPermiso(PermisoComponent p);
        public abstract void EliminarPermiso(PermisoComponent p);
        public abstract List<PermisoComponent> ObtenerPermisos();
    }

    [Serializable]
    public class PermisoSimple : PermisoComponent
    {
        public PermisoSimple() : base(string.Empty) { }

        public PermisoSimple(string pNombre) : base(pNombre) { }

        public override bool TienePermiso(string nombrePermiso)
        {
            return Nombre == nombrePermiso;
        }
        public override void AgregarPermiso(PermisoComponent p) { /* No implementado */ }
        public override void EliminarPermiso(PermisoComponent p) { /* No implementado */ }
        public override List<PermisoComponent> ObtenerPermisos()
        {
            return new List<PermisoComponent>(); // Devuelve una lista vacía, ya que no tiene permisos hijos
        }
    }

    [Serializable]
    public class Rol : PermisoComponent
    {
        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();

        public Rol() : base(string.Empty) { }

        public Rol(string pNombre) : base(pNombre) { }

        public override bool TienePermiso(string nombrePermiso)
        {
            return Permisos.Any(h => h.TienePermiso(nombrePermiso));
        }
        public override void AgregarPermiso(PermisoComponent p)
        {
            if (!Permisos.Any(x => x.Id == p.Id && x.GetType() == p.GetType()))
            {
                Permisos.Add(p);
            }
        }
        public override void EliminarPermiso(PermisoComponent p)
        {
            Permisos.RemoveAll(x => x.Id == p.Id && x.GetType() == p.GetType());
        }
        public override List<PermisoComponent> ObtenerPermisos()
        {
            return Permisos.ToList();
        }
    }
}
