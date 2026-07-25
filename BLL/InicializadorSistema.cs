using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    /// <summary>
    /// Esta clase se encarga de inicializar el sistema, asegurando la existencia de permisos, roles y usuarios iniciales.
    /// </summary>
    public class InicializadorSistema
    {
        private readonly UsuarioMPP _usuarioMPP;
        private readonly PermisoMPP _permisoMPP;

        public InicializadorSistema()
        {
            _usuarioMPP = new UsuarioMPP();
            _permisoMPP = new PermisoMPP();
        }

        public void InicializarSistema()
        {
            try
            {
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
        {
            var permisos = _permisoMPP.ObtenerPermisos();

            foreach (var permisoBase in PermisosSistema.ObtenerPermisosBase())
            {
                if (permisos.Any(p => p.Id == permisoBase.Id || p.Nombre == permisoBase.Nombre))
                    continue;

                var idDisponible = permisos.Any(p => p.Id == permisoBase.Id) ? 0 : permisoBase.Id;
                var permiso = new BE.PermisoSimple(permisoBase.Nombre) { Id = idDisponible };
                _permisoMPP.GuardarPermiso(permiso);
                permisos.Add(permiso);
            }
        }

        private void AsegurarRolesPorDefecto()
        {
            var roles = _permisoMPP.ObtenerRoles();
            if (roles.Any())
                return;

            foreach (var rol in ObtenerRolesPorDefecto())
                _permisoMPP.GuardarRol(rol);
        }

        private static IEnumerable<Rol> ObtenerRolesPorDefecto()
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
        {
            var usuarios = _usuarioMPP.ObtenerTodos();
            if (!usuarios.Any())
            {
                CrearUsuariosDesdeXmlSemilla();
                return;
            }
        }

        /// <summary>
        /// Crea los usuarios iniciales a partir del archivo XML de semilla.
        /// </summary>
        private void CrearUsuariosDesdeXmlSemilla()
        {
            var usuariosIniciales = _usuarioMPP.ObtenerUsuariosSemilla();
            if (!usuariosIniciales.Any())
                throw new InvalidOperationException("No se encontraron usuarios iniciales en seed_data/UsuarioBE.xml.");

            foreach (var usuario in usuariosIniciales)
            {
                usuario.Permisos ??= new List<PermisoComponent>();

                if (!usuario.ClaveEncriptada)
                    UsuarioBLL.EncriptarClave(usuario);

                _usuarioMPP.Crear(usuario);
            }
        }
    }
}
