namespace Services
{
    // Gestión de accesos con el patrón Composite
    public abstract class PermisoComponent
    {
        public PermisoComponent() { }
        public PermisoComponent(string pNombre)
        {
            Nombre = pNombre;
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        private string _nombre { get; set; }
        public abstract void AgregarPermiso(PermisoComponent p);
        public abstract IList<PermisoComponent> ObtenerPermisos();
    }

    public class PermisoSimple : PermisoComponent
    {
        public PermisoSimple() : base() { }
        public PermisoSimple(string pNombre) : base(pNombre) { }
        public override void AgregarPermiso(PermisoComponent p) { }
        public override IList<PermisoComponent> ObtenerPermisos()
        {
            return [];
        }
    }
    public class Rol : PermisoComponent
    {
        private List<PermisoComponent> listaPermisos;

        private List<PermisoComponent> listaAuxiliar;
        public Rol() : base()
        {
            listaPermisos = new();
            listaAuxiliar = new();
        }
        public Rol(string pNombre) : base(pNombre)
        {
            listaPermisos = [];
            listaAuxiliar = [];
        }
        public override void AgregarPermiso(PermisoComponent p)
        {
            listaPermisos.Add(p);
        }

        public override List<PermisoComponent> ObtenerPermisos()
        {
            listaAuxiliar = [];
            ObtenerPermisosRecursivo(listaPermisos);

            return listaAuxiliar;
        }
        private void ObtenerPermisosRecursivo(List<PermisoComponent> pListaPermisos)
        {
            foreach (PermisoComponent p in pListaPermisos)
            {
                if (p is PermisoSimple)
                {
                    listaAuxiliar.Add(p);
                }
                else
                {
                    ObtenerPermisosRecursivo((p as Rol).ObtenerPermisos());
                }
            }

        }

    }
}
