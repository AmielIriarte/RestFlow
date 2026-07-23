using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Services;

namespace BE
{
    /// <summary>
    /// Clase "Leaf" del patron Composite.
    /// </summary>
    [Serializable]
    public class PermisoSimple : PermisoComponent
    {
        public PermisoSimple() : base() { }
        public PermisoSimple(string nombre) : base(nombre) { }

        public override bool TienePermiso(string nombrePermiso)
        {
            return PermisosSistema.PermisosEquivalentes(Nombre, nombrePermiso);
        }

        public override void AgregarComponente(PermisoComponent componente) { }

        public override void EliminarComponente(PermisoComponent componente) { }

        public override List<PermisoComponent> ObtenerComponentes()
        {
            return new List<PermisoComponent>();
        }
    }

    /// <summary>
    /// Clase "Composite" del patron Composite.
    /// </summary>
    [Serializable]
    public class Rol : PermisoComponent
    {
        public Rol() : base() { }
        public Rol(string nombre) : base(nombre) { }

        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();

        public override bool TienePermiso(string nombrePermiso)
        {
            return Permisos.Any(componente => componente.TienePermiso(nombrePermiso));
        }

        public override void AgregarComponente(PermisoComponent componente)
        {
            if (componente == null)
                return;

            if (!Permisos.Any(x => x.Id == componente.Id && x.GetType() == componente.GetType()))
                Permisos.Add(componente);
        }

        public override void EliminarComponente(PermisoComponent componente)
        {
            if (componente == null)
                return;

            Permisos.RemoveAll(x => x.Id == componente.Id && x.GetType() == componente.GetType());
        }

        public override List<PermisoComponent> ObtenerComponentes()
        {
            return Permisos.ToList();
        }
    }
}
