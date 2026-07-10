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
            if (string.IsNullOrEmpty(Clave))
                return;

            if (ClaveEncriptada && Encriptacion.EsFormatoActual(Clave))
                return;

            var clavePlana = ClaveEncriptada
                ? Encriptacion.Desencriptar(Clave)
                : Clave;

            Clave = Encriptacion.Encriptar(clavePlana);
            ClaveEncriptada = true;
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

        public bool TieneRol(string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(nombreRol) || Permisos == null)
                return false;

            return Permisos.OfType<Rol>().Any(rol => RolCoincideORolAnidado(rol, nombreRol));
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

        private static bool RolCoincideORolAnidado(Rol rol, string nombreRol)
        {
            if (rol == null)
                return false;

            if (string.Equals(rol.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase))
                return true;

            foreach (var permiso in rol.ObtenerPermisos())
            {
                if (permiso is Rol rolAnidado && RolCoincideORolAnidado(rolAnidado, nombreRol))
                    return true;
            }

            return false;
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

