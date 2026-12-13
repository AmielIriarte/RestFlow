using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace BE
{
    /// <summary>
    /// Clase "Component" del patron Composite.
    /// </summary>
    public abstract class PermisoComposite
    {
        public PermisoComposite() : this(string.Empty) { }

        public PermisoComposite(string nombre)
        {
            Nombre = nombre;
        }
        // Atributos necesarios para el manejo de permisos y roles dentro del sistema
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }

        // Métodos abstractos del patrón Composite a implementar
        public abstract bool TienePermiso(string nombrePermiso);
        public abstract void AgregarComponente(PermisoComposite componente);
        public abstract void EliminarComponente(PermisoComposite componente);
        public abstract List<PermisoComposite> ObtenerComponentes();
    }

    /// <summary>
    /// Clase "Leaf" del patron Composite.
    /// </summary>
    public class PermisoSimpleBE : PermisoComposite
    {
        public PermisoSimpleBE() { }

        public PermisoSimpleBE(string nombre) : base(nombre) { }

        public override void AgregarComponente(PermisoComposite componente) { }

        public override void EliminarComponente(PermisoComposite componente) { }

        public override List<PermisoComposite> ObtenerComponentes()
        {
            return new List<PermisoComposite>();
        }
        public override bool TienePermiso(string nombrePermiso)
        {
            // Compara el mismo permiso con el nombre del permiso pasado como parámetro
            return string.Equals(
                NormalizarPermiso(Nombre), NormalizarPermiso(nombrePermiso), StringComparison.Ordinal);
        }

        private string NormalizarPermiso(string nombrePermiso)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
            {
                return nombrePermiso;
            }

            return nombrePermiso.Trim();
        }
    }

    /// <summary>
    /// Clase "Composite" del patron Composite.
    /// </summary>
    public class RolBE : PermisoComposite
    {
        [XmlArray]
        private List<PermisoComposite> Permisos { get; set; }
        public RolBE() 
        {
            Permisos = new List<PermisoComposite>();
        }

        public RolBE(string nombre) : base(nombre) 
        {
            Permisos = new List<PermisoComposite>();
        }

        public override bool TienePermiso(string nombrePermiso)
        {
            foreach (PermisoComposite componente in Permisos)
            {
                if (componente.TienePermiso(nombrePermiso))
                {
                    return true;
                }
            } 
            return false;
        }

        public override void AgregarComponente(PermisoComposite componente)
        {
            Permisos.Add(componente);
        }

        public override void EliminarComponente(PermisoComposite componente)
        {
            Permisos.Remove(componente);
        }

        public override List<PermisoComposite> ObtenerComponentes()
        {
            return Permisos.ToList();
        }
    }
}
