using System.Collections.Generic;

namespace Services
{
    /// <summary>
    /// Clase "Component" del patron Composite.
    /// </summary>
    public abstract class PermisoComponent
    {
        protected PermisoComponent()
        {
            Nombre = string.Empty;
        }

        protected PermisoComponent(string nombre)
        {
            Nombre = nombre;
        }

        public int Id { get; set; }
        public string Nombre { get; set; }

        public abstract bool TienePermiso(string nombrePermiso);
        public abstract void AgregarComponente(PermisoComponent componente);
        public abstract void EliminarComponente(PermisoComponent componente);
        public abstract List<PermisoComponent> ObtenerComponentes();
    }
}
