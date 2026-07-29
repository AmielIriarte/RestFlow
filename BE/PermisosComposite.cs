using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace BE
{
    /// <summary>
    /// Clase "Component" del patron Composite.
    /// </summary>
    public abstract class PermisosComposite
    {
        protected PermisosComposite() : this(string.Empty) { }

        protected PermisosComposite(string nombre)
        {
            Nombre = nombre;
        }
        // Atributos necesarios para el manejo de permisos y roles dentro del sistema
        public int Id { get; set; }
        public string Nombre { get; set; }

        [XmlIgnore]
        public string Seccion { get; set; } = "Otros";

        [XmlIgnore]
        public string Vista { get; set; } = "Otros";

        [XmlIgnore]
        public int OrdenSistema { get; set; } = int.MaxValue;

        [XmlIgnore]
        public int OrdenSeccion { get; set; } = int.MaxValue;

        [XmlIgnore]
        public int OrdenVista { get; set; } = int.MaxValue;

        [XmlIgnore]
        public int OrdenPermiso { get; set; } = int.MaxValue;

        // Métodos abstractos del patrón Composite a implementar
        public abstract bool TienePermiso(string nombrePermiso);
        public abstract void AgregarComponente(PermisosComposite componente);
        public abstract void EliminarComponente(PermisosComposite componente);
        public abstract List<PermisosComposite> ObtenerComponentes();
    }

    /// <summary>
    /// Clase "Leaf" del patron Composite.
    /// </summary>
    [Serializable]
    public class PermisoSimpleBE : PermisosComposite
    {
        // Constructor vacío necesario para la serialización XML
        public PermisoSimpleBE() { }

        public PermisoSimpleBE(string nombre) : base(nombre) { }


        public override void AgregarComponente(PermisosComposite componente) { }

        public override void EliminarComponente(PermisosComposite componente) { }

        public override List<PermisosComposite> ObtenerComponentes()
        {
            return new List<PermisosComposite>();
        }
        public override bool TienePermiso(string nombrePermiso)
        {
            // Compara el mismo permiso con el nombre del permiso pasado como parámetro
            return string.Equals(
                NormalizarPermiso(Nombre), NormalizarPermiso(nombrePermiso), StringComparison.Ordinal);
        }

        private string NormalizarPermiso(string nombrePermiso)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso)) return nombrePermiso;

            return nombrePermiso.Trim();
        }
    }

    /// <summary>
    /// Clase "Composite" del patron Composite.
    /// </summary>
    [Serializable]
    public class RolBE : PermisosComposite
    {
        // Constructor vacío necesario para la serialización XML
        public RolBE() { }

        public RolBE(string nombre) : base(nombre) { }

        [XmlArray("Permisos")]
        [XmlArrayItem("PermisoSimpleBE", typeof(PermisoSimpleBE))]
        [XmlArrayItem("RolBE", typeof(RolBE))]
        public List<PermisosComposite> Permisos { get; set; } = new List<PermisosComposite>();

        public override bool TienePermiso(string nombrePermiso)
        {
            return Permisos.Any(componente => componente.TienePermiso(nombrePermiso));
        }

        public override void AgregarComponente(PermisosComposite componente)
        {
            if (componente == null)
                return;

            if (!Permisos.Any(x => x.Id == componente.Id && x.GetType() == componente.GetType()))
                Permisos.Add(componente);
        }

        public override void EliminarComponente(PermisosComposite componente)
        {
            if (componente == null)
                return;

            Permisos.RemoveAll(x => x.Id == componente.Id && x.GetType() == componente.GetType());
        }

        public override List<PermisosComposite> ObtenerComponentes()
        {
            return Permisos.ToList();
        }
    }
}
