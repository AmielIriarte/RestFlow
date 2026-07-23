using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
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
                AsegurarPermisosYRoles();
                AsegurarUsuarios();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema.", ex);
            }
        }

        private void AsegurarPermisosYRoles()
        {
            var permisos = _permisoMPP.ObtenerPermisos();

            foreach (var permisoBase in PermisosSistema.ObtenerPermisosBase())
            {
                if (permisos.Any(p => p.Nombre == permisoBase.Nombre))
                    continue;

                var idDisponible = permisos.Any(p => p.Id == permisoBase.Id) ? 0 : permisoBase.Id;
                var permiso = new PermisoSimple(permisoBase.Nombre) { Id = idDisponible };
                _permisoMPP.GuardarPermiso(permiso);
                permisos.Add(permiso);
            }

            AsegurarRol(RolBLL.CrearRolRecepcionista());
            AsegurarRol(RolBLL.CrearRolMozo());
            AsegurarRol(RolBLL.CrearRolCocinero());
            AsegurarRol(RolBLL.CrearRolCajero());
            AsegurarRol(RolBLL.CrearRolGerente());
            AsegurarRol(RolBLL.CrearRolRepositor());
            AsegurarRol(RolBLL.CrearRolAdministrador());
        }

        private void AsegurarRol(Rol rolBase)
        {
            var roles = _permisoMPP.ObtenerRoles();
            var rol = roles.FirstOrDefault(r => r.Nombre == rolBase.Nombre);

            if (rol == null)
            {
                _permisoMPP.GuardarRol(rolBase);
                return;
            }

            var cambio = false;
            foreach (var permiso in rolBase.ObtenerComponentes())
            {
                if (permiso is PermisoSimple permisoSimple && !RolTienePermisoSimpleExacto(rol, permisoSimple.Nombre))
                {
                    rol.AgregarComponente(permisoSimple);
                    cambio = true;
                }
                else if (permiso is Rol rolHijo && !rol.Permisos.OfType<Rol>().Any(r => r.Nombre == rolHijo.Nombre))
                {
                    rol.AgregarComponente(rolHijo);
                    cambio = true;
                }
            }

            if (cambio)
                _permisoMPP.ActualizarRol(rol);
        }

        private static bool RolTienePermisoSimpleExacto(Rol rol, string nombrePermiso)
        {
            foreach (var componente in rol.ObtenerComponentes())
            {
                if (componente is PermisoSimple permiso
                    && string.Equals(permiso.Nombre, nombrePermiso, StringComparison.Ordinal))
                    return true;

                if (componente is Rol rolHijo && RolTienePermisoSimpleExacto(rolHijo, nombrePermiso))
                    return true;
            }

            return false;
        }

        private void AsegurarUsuarios()
        {
            var usuarios = _usuarioMPP.ObtenerTodos();
            var requiereMigracionClaves = usuarios.Any(u =>
                !string.IsNullOrWhiteSpace(u.Clave)
                && (!u.ClaveEncriptada || !Encriptacion.EsFormatoActual(u.Clave)));

            if (requiereMigracionClaves)
                _usuarioMPP.RespaldarAntesDeMigrarClaves();

            var admin = usuarios.FirstOrDefault(u => string.Equals(u.Nombre, "admin", StringComparison.OrdinalIgnoreCase));
            if (admin == null)
            {
                admin = new UsuarioBE(0, "admin", "000-000", "admin")
                {
                    Activo = true,
                    ClaveEncriptada = false,
                    Permisos = new List<PermisoComponent> { RolBLL.CrearRolAdministrador() }
                };

                UsuarioBLL.EncriptarClave(admin);
                _usuarioMPP.Crear(admin);
                usuarios.Add(admin);
            }
            else
            {
                var cambioAdmin = false;
                admin.Permisos ??= new List<PermisoComponent>();

                if (!admin.Activo)
                {
                    admin.Activo = true;
                    cambioAdmin = true;
                }

                if (string.IsNullOrWhiteSpace(admin.Clave))
                {
                    admin.Clave = "admin";
                    admin.ClaveEncriptada = false;
                    cambioAdmin = true;
                }

                if (!admin.ClaveEncriptada)
                {
                    UsuarioBLL.EncriptarClave(admin);
                    cambioAdmin = true;
                }

                if (!admin.Permisos.OfType<Rol>().Any(r => r.Nombre == PermisosSistema.RolAdministrador))
                {
                    UsuarioBLL.AgregarPermiso(admin, RolBLL.CrearRolAdministrador());
                    cambioAdmin = true;
                }

                if (cambioAdmin)
                    _usuarioMPP.Actualizar(admin);
            }

            foreach (var usuario in usuarios.Where(u => !string.IsNullOrWhiteSpace(u.Clave)))
            {
                var claveAnterior = usuario.Clave;
                var estabaEncriptada = usuario.ClaveEncriptada;
                UsuarioBLL.EncriptarClave(usuario);

                if (!estabaEncriptada || !string.Equals(claveAnterior, usuario.Clave, StringComparison.Ordinal))
                    _usuarioMPP.Actualizar(usuario);
            }

            AsegurarPermisosDelAdministrador(usuarios);
        }

        private void AsegurarPermisosDelAdministrador(IEnumerable<UsuarioBE> usuarios)
        {
            foreach (var usuario in usuarios.Where(u => u.Permisos?.OfType<Rol>().Any(r => r.Nombre == PermisosSistema.RolAdministrador) == true))
            {
                var cambio = false;
                foreach (var rolAdmin in usuario.Permisos.OfType<Rol>().Where(r => r.Nombre == PermisosSistema.RolAdministrador))
                {
                    foreach (var permiso in PermisosSistema.ObtenerPermisosBase())
                    {
                        if (RolTienePermisoSimpleExacto(rolAdmin, permiso.Nombre))
                            continue;

                        rolAdmin.AgregarComponente(new PermisoSimple(permiso.Nombre) { Id = permiso.Id });
                        cambio = true;
                    }
                }

                if (cambio)
                    _usuarioMPP.Actualizar(usuario);
            }
        }
    }
}
