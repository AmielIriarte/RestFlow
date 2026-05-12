using System;
using System.Collections.Generic;
using System.Linq;
using Services;
using System.Xml.Serialization;

namespace BE
{
    public class UsuarioBE : PersonaBE
    {
        public UsuarioBE() { }

        public UsuarioBE(object[] pO) : base(pO)
        {
            Clave = pO[3].ToString();
        }

        public UsuarioBE(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono)
        {
            Clave = pClave;
        }

        public string Clave { get; set; } = string.Empty;

        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();

        public bool TienePermiso(string nombrePermiso)
        {
            return Permisos.Any(p => p.TienePermiso(nombrePermiso));
        }

        public void AgregarPermiso(PermisoComponent permiso)
        {
            if (!Permisos.Contains(permiso))
            {
                Permisos.Add(permiso);
            }
        }

        public void EliminarPermiso(PermisoComponent permiso)
        {
            Permisos.RemoveAll(x => x.Id == permiso.Id);
        }
    }

    public class BEProveedor : PersonaBE
    {
        public BEProveedor() : base() { }
        public BEProveedor(object[] pO) : base(pO)
        {
            Email = pO[4].ToString();
        }
        public BEProveedor(int pId, string pNombre, string pTelefono, string pEmail) : base(pId, pNombre, pTelefono)
        {
            Email = pEmail;
        }

        public string Email { get; set; }
        public List<OrdenCompraBE> OrdenesCompra { get; set; } = [];
    }

    public class BERecepcionista : UsuarioBE
    {
        public BERecepcionista() : base() { }
        public BERecepcionista(object[] pO) : base(pO) { }
        public BERecepcionista(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<ReservaBE> Reservas { get; set; } = [];
    }
    public class BEMozo : UsuarioBE
    {
        public BEMozo() : base() { }
        public BEMozo(object[] pO) : base(pO) { }
        public BEMozo(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<MesaBE> Mesas { get; set; } = [];
        public List<PedidoBE> Pedidos { get; set; } = [];

    }
    public class BECajero : UsuarioBE
    {
        public BECajero() : base() { }
        public BECajero(object[] pO) : base(pO) { }
        public BECajero(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<FacturaBE> Facturas { get; set; } = [];
    }
    public class BECocinero : UsuarioBE
    {
        public BECocinero() : base() { }
        public BECocinero(object[] pO) : base(pO) { }
        public BECocinero(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<PedidoBE> Pedidos { get; set; } = [];
    }
    public class BEAdministrador : UsuarioBE
    {
        public BEAdministrador() : base() { }
        public BEAdministrador(object[] pO) : base(pO) { }
        public BEAdministrador(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
    }
}
