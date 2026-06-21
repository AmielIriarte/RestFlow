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
        public bool ClaveEncriptada { get; set; } = false;
        public bool Activo { get; set; } = true; // Baja lógica

        [XmlArray("Permisos")]
        [XmlArrayItem("Permiso", typeof(PermisoSimple))]
        [XmlArrayItem("Rol", typeof(Rol))]
        public List<PermisoComponent> Permisos { get; set; } = new List<PermisoComponent>();

        /// <summary>
        /// Encripta la contraseña del usuario.
        /// </summary>
        public void EncriptarClave()
        {
            if (!ClaveEncriptada && !string.IsNullOrEmpty(Clave))
            {
                Clave = Encriptacion.Encriptar(Clave);
                ClaveEncriptada = true;
            }
        }

        /// <summary>
        /// Desencripta la contraseña del usuario.
        /// </summary>
        public string ObtenerClaveDesencriptada()
        {
            if (ClaveEncriptada && !string.IsNullOrEmpty(Clave))
            {
                return Encriptacion.Desencriptar(Clave);
            }
            return Clave;
        }

        /// <summary>
        /// Valida si la contraseña proporcionada coincide con la del usuario.
        /// </summary>
        public bool ValidarClave(string claveIntento)
        {
            if (ClaveEncriptada)
            {
                return ObtenerClaveDesencriptada() == claveIntento;
            }
            return Clave == claveIntento;
        }

        public bool TienePermiso(string nombrePermiso)
        {
            // Recorre todos los permisos del usuario (roles y permisos simples)
            return ObtenerTodosPermisosSimples().Any(p => p == nombrePermiso);
        }

        /// <summary>
        /// Obtiene todos los permisos simples del usuario (recursivamente desde roles y permisos directos).
        /// </summary>
        public List<string> ObtenerTodosPermisosSimples()
        {
            var permisosSimples = new List<string>();

            foreach (var permiso in Permisos)
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisosSimples.Add(permisoSimple.Nombre);
                }
                else if (permiso is Rol rol)
                {
                    ObtenerPermisosSimplesDe(rol, permisosSimples);
                }
            }

            return permisosSimples.Distinct().ToList();
        }

        /// <summary>
        /// Recursivamente obtiene permisos simples de un rol.
        /// </summary>
        private void ObtenerPermisosSimplesDe(Rol rol, List<string> permisosSimples)
        {
            foreach (var permiso in rol.ObtenerPermisos())
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisosSimples.Add(permisoSimple.Nombre);
                }
                else if (permiso is Rol rolAnidado)
                {
                    ObtenerPermisosSimplesDe(rolAnidado, permisosSimples);
                }
            }
        }

        public void AgregarPermiso(PermisoComponent permiso)
        {
            if (!Permisos.Any(x => x.Id == permiso.Id && x.GetType() == permiso.GetType()))
            {
                Permisos.Add(permiso);
            }
        }

        public void EliminarPermiso(PermisoComponent permiso)
        {
            Permisos.RemoveAll(x => x.Id == permiso.Id && x.GetType() == permiso.GetType());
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

