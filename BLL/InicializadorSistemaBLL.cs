using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    /// <summary>
    /// Esta clase se encarga de inicializar el sistema, asegurando la existencia de permisos, roles y usuarios iniciales
    /// </summary>
    public class InicializadorSistemaBLL
    {
        // Defino las constantes para el usuario "admin" inicial
        private const string TelefonoAdministradorInicial = "000-000";
        private const string ClaveAdministradorInicial = "admin";

        private readonly UsuarioMPP _usuarioMPP;
        private readonly PermisoMPP _permisoMPP;
        private readonly RolMPP _rolMPP;

        public InicializadorSistemaBLL()
        {
            _usuarioMPP = new UsuarioMPP();
            _permisoMPP = new PermisoMPP();
            _rolMPP = new RolMPP();
        }

        public void InicializarSistema()
        {
            try
            {   // Aseguro que existan los permisos, roles y usuarios iniciales
                AsegurarPermisosSimplesSistema();
                AsegurarRolesPorDefecto();
                AsegurarUsuariosIniciales();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema.", ex);
            }
        }

        private void AsegurarPermisosSimplesSistema()
        {   // Obtengo la lista de permisos del sistema
            var permisos = _permisoMPP.ObtenerPermisos();

            // Recorro la lista de permisos base del sistema y los agrego si no existen
            foreach (var permisoBase in PermisosSistemaBLL.ObtenerPermisosBase())
            {   // Si ya existe el permiso, continuo
                if (permisos.Any(p => p.Id == permisoBase.Id || p.Nombre == permisoBase.Nombre))
                    continue;

                var permiso = new PermisoSimpleBE(permisoBase.Nombre)
                {
                    Id = permisoBase.Id,
                    Seccion = permisoBase.Seccion,
                    Vista = permisoBase.Vista,
                    OrdenSistema = permisoBase.OrdenSistema,
                    OrdenSeccion = permisoBase.OrdenSeccion,
                    OrdenVista = permisoBase.OrdenVista,
                    OrdenPermiso = permisoBase.OrdenPermiso
                };

                // Si el Id del permiso ya existe en la base de datos, le asigno un Id=0 para que se cree uno nuevo
                if (permisos.Any(p => p.Id == permiso.Id))
                    permiso.Id = 0;

                _permisoMPP.GuardarPermiso(permiso);
                permisos.Add(permiso);
            }
        }

        private void AsegurarRolesPorDefecto()
        {   // Obtengo la lista de roles del sistema para recorrerlos y agregarlos
            var roles = _permisoMPP.ObtenerRoles();
            foreach (var rol in ObtenerRolesPorDefecto())
            {   // Si ya existe el rol, continuo
                if (roles.Any(r => r.Id == rol.Id || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase)))
                    continue;

                _permisoMPP.GuardarRol(rol);
                roles.Add(rol);
            }
        }

        /// <summary>
        /// Voy retornando una lista de roles que deberian estar en el sistema por defecto
        /// </summary>
        /// <returns>Lista iterable de roles</returns>
        private static IEnumerable<RolBE> ObtenerRolesPorDefecto()
        {
            yield return RolBLL.CrearRolRecepcionista();
            yield return RolBLL.CrearRolMozo();
            yield return RolBLL.CrearRolCocinero();
            yield return RolBLL.CrearRolCajero();
            yield return RolBLL.CrearRolGerente();
            yield return RolBLL.CrearRolRepositor();
            yield return RolBLL.CrearRolAdministrador();
        }

        private void AsegurarUsuariosIniciales()
        {   // Obtengo la lista de usuarios del sistema y, si no hay ninguno, creo el usuario administrador inicial
            var usuarios = _usuarioMPP.ObtenerTodos();
            if (!usuarios.Any())
            {
                CrearAdministradorInicial();
            }
        }

        private void CrearAdministradorInicial()
        {   // Obtengo el rol de administrador
            RolBE rolAdministrador = _permisoMPP.ObtenerRoles().FirstOrDefault(
                r => string.Equals(r.Nombre, PermisosSistemaBE.RolAdministrador, StringComparison.OrdinalIgnoreCase));

            // Si no existe el rol, lo creo
            if (rolAdministrador == null)
            {
                rolAdministrador = RolBLL.CrearRolAdministrador();
            }

            // Creo el usuario con el rol
            var administrador = new UsuarioBE
            {
                Nombre = UsuarioBLL.NombreAdministradorBase,
                Telefono = TelefonoAdministradorInicial,
                Clave = ClaveAdministradorInicial,
                ClaveEncriptada = false,
                Activo = true,
                Permisos = new List<PermisosComposite>()
            };

            // Agrego el rol de administrador al usuario
            administrador.Permisos.Add(rolAdministrador);

            // Siempre encripto la 
            UsuarioBLL.EncriptarClave(administrador);
            _usuarioMPP.Crear(administrador);
        }
    }
}
