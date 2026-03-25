using Services;
using System.Xml.Serialization;

namespace Entity
{
    [XmlRoot("BEUsuarios")] // Define el nombre del nodo raíz en el XML
    public class UsuariosCollection
    {
        [XmlElement("BEUsuario")] // Define cómo se llama cada elemento de la lista
        public List<BEUsuario> Usuarios { get; set; } = new List<BEUsuario>();
    }

    public class BEUsuario : BEPersona
    {
        public BEUsuario() { }
        public BEUsuario(object[] pO) : base(pO)
        {
            Clave = pO[3].ToString();
            // Voy construyendo cada rol
            Roles = pO[4].ToString().Split(",").Select(r => new Rol(r)).ToList();

        }
        public BEUsuario(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono)
        {
            Clave = pClave;
        }
        public string Clave { get; set; }
        public List<Rol> Roles { get; set; }
        //public virtual bool Validar(string pNombrePermiso)
        //{
        //    return Rol.ObtenerPermisos().Exists(x => x.Nombre == pNombrePermiso);
        //}
    }

    public class BEProveedor : BEPersona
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
        public List<BEOrdenCompra> OrdenesCompra { get; set; } = [];
    }

    public class BERecepcionista : BEUsuario
    {
        public BERecepcionista() : base() { }
        public BERecepcionista(object[] pO) : base(pO) { }
        public BERecepcionista(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<BEReserva> Reservas { get; set; } = [];
    }
    public class BEMozo : BEUsuario
    {
        public BEMozo() : base() { }
        public BEMozo(object[] pO) : base(pO) { }
        public BEMozo(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<BEMesa> Mesas { get; set; } = [];
        public List<BEPedido> Pedidos { get; set; } = [];

    }
    public class BECajero : BEUsuario
    {
        public BECajero() : base() { }
        public BECajero(object[] pO) : base(pO) { }
        public BECajero(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<BEFactura> Facturas { get; set; } = [];
    }
    public class BECocinero : BEUsuario
    {
        public BECocinero() : base() { }
        public BECocinero(object[] pO) : base(pO) { }
        public BECocinero(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
        public List<BEPedido> Pedidos { get; set; } = [];
    }
    public class BEAdministrador : BEUsuario
    {
        public BEAdministrador() : base() { }
        public BEAdministrador(object[] pO) : base(pO) { }
        public BEAdministrador(int pId, string pNombre, string pTelefono, string pClave) : base(pId, pNombre, pTelefono, pClave) { }
    }
}
