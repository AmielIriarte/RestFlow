using System.Collections.Generic;
using System.Xml.Serialization;
using Services;

namespace BE
{
    public class UsuarioBE : PersonaBE
    {
        public UsuarioBE() { }

        public UsuarioBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono)
        {
            Clave = pClave;
        }

        public string Clave { get; set; } = string.Empty;
        public bool ClaveEncriptada { get; set; } = false;
        public bool Activo { get; set; } = true;

        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();
    }

    public class RecepcionistaBE : UsuarioBE
    {
        public RecepcionistaBE() : base() { }
        public RecepcionistaBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<ReservaBE> Reservas { get; set; } = [];
    }

    public class MozoBE : UsuarioBE
    {
        public MozoBE() : base() { }
        public MozoBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<MesaBE> Mesas { get; set; } = [];
        public List<PedidoBE> Pedidos { get; set; } = [];
    }

    public class CajeroBE : UsuarioBE
    {
        public CajeroBE() : base() { }
        public CajeroBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<FacturaBE> Facturas { get; set; } = [];
    }

    public class CocineroBE : UsuarioBE
    {
        public CocineroBE() : base() { }
        public CocineroBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<PedidoBE> Pedidos { get; set; } = [];
    }

    public class AdministradorBE : UsuarioBE
    {
        public AdministradorBE() : base() { }
        public AdministradorBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
    }
}
