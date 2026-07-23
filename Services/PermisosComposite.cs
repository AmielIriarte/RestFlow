using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Services
{
    /// <summary>
    /// Clase "Component" del patrón Composite
    /// </summary>
    [XmlInclude(typeof(PermisoSimple))]
    [XmlInclude(typeof(Rol))]
    public abstract class PermisoComponent
    {
        public PermisoComponent()
        {
            Nombre = string.Empty;
        }

        public PermisoComponent(string pNombre)
        {
            Nombre = pNombre;
        }
        public int Id { get; set; }

        public abstract bool TienePermiso(string nombrePermiso);
        public string Nombre { get; set; }
        public abstract void AgregarComponente(PermisoComponent p);
        public abstract void EliminarComponente(PermisoComponent p);
        public abstract List<PermisoComponent> ObtenerComponentes();
    }

    /// <summary>
    /// Clase "Leaf" del patrón Composite
    /// </summary>
    [Serializable]
    public class PermisoSimple : PermisoComponent
    {
        public PermisoSimple() : base() { }
        public PermisoSimple(string pNombre) : base(pNombre) { }

        public override bool TienePermiso(string nombrePermiso)
        {
            return PermisosSistema.PermisosEquivalentes(Nombre, nombrePermiso);
        }
        public override void AgregarComponente(PermisoComponent p) { /* No implementado */ }
        public override void EliminarComponente(PermisoComponent p) { /* No implementado */ }
        public override List<PermisoComponent> ObtenerComponentes()
        {
            return new List<PermisoComponent>(); // Devuelve una lista vacía, ya que no tiene componentes hijos
        }
    }

    /// <summary>
    /// Clase "Composite" del patrón Composite
    /// </summary>
    [Serializable]
    public class Rol : PermisoComponent
    {
        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();
        public Rol() : base() { }
        public Rol(string pNombre) : base(pNombre) { }

        public override bool TienePermiso(string nombrePermiso)
        {
            return Permisos.Any(h => h.TienePermiso(nombrePermiso));
        }
        public override void AgregarComponente(PermisoComponent p)
        {
            if (!Permisos.Any(x => x.Id == p.Id && x.GetType() == p.GetType()))
            {
                Permisos.Add(p);
            }
        }
        public override void EliminarComponente(PermisoComponent p)
        {
            Permisos.RemoveAll(x => x.Id == p.Id && x.GetType() == p.GetType());
        }
        public override List<PermisoComponent> ObtenerComponentes()
        {
            return Permisos.ToList();
        }
    }
}
