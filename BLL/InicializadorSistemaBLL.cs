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
    public static class InicializadorSistemaBLL
    {
        private static readonly UsuarioBLL _usuarioBLL = new UsuarioBLL();
        private static readonly PermisosBLL _permisosBLL = new PermisosBLL();

        public static void InicializarSistema()
        {
            try
            {   // Aseguro que existan los permisos, roles y usuarios iniciales
                List<PermisoComposite> permisosGuardados = _permisosBLL.ObtenerTodosPermisos();
                List<PermisoComposite> rolesGuardados = _permisosBLL.ObtenerTodosRolesRegistrados();

                AsegurarPermisosSimplesSistema(permisosGuardados);
                _permisosBLL.GuardarTodosPermisos(permisosGuardados);

                // Si no existen roles, los creo y los guardo
                if (rolesGuardados.Count == 0)
                {
                    AsegurarRolesPorDefecto(rolesGuardados, permisosGuardados);
                    _permisosBLL.GuardarTodosRoles(rolesGuardados);
                }

                // Aseguro que exista el usuario administrador inicial
                AsegurarUsuariosIniciales();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema.", ex);
            }
        }

        private static void AsegurarPermisosSimplesSistema(List<PermisoComposite> permisosGuardados)
        {
            foreach (PermisoComposite permisoBase in PermisosBLL.ObtenerPermisosBase())
            {
                PermisoComposite permisoExistente = BuscarComponentePorNombre(permisosGuardados, permisoBase.Nombre);

                if (permisoExistente == null)
                {
                    permisosGuardados.Add(
                        new PermisoSimpleBE(permisoBase.Nombre) { Id = permisoBase.Id, Activo = true}
                        );
                }
            }
        }

        private static void AsegurarRolesPorDefecto(List<PermisoComposite> rolesGuardados, List<PermisoComposite> permisosGuardados)
        {
            // Itero sobre los roles por defecto y los comparo con los roles guardados
            foreach (PermisoComposite rolDefault in ObtenerRolesPorDefecto())
            {
                PermisoComposite rolPersistido = BuscarComponentePorNombre(rolesGuardados, rolDefault.Nombre);

                if (rolPersistido == null)
                {
                    rolPersistido = new RolBE(rolDefault.Nombre)
                    {
                        Id = rolDefault.Id,
                        Activo = true
                    };

                    rolesGuardados.Add(rolPersistido);
                }
                // Itero sobre los componentes del rol por defecto y los comparo con los componentes del rol persistido
                foreach (PermisoComposite componenteDefault in rolDefault.ObtenerComponentes())
                {   // Si ya existe el componente en el rol persistido, continuo
                    if (ExisteComponenteEnRol(rolPersistido, componenteDefault))
                    {
                        continue;
                    }

                    if (componenteDefault is PermisoSimpleBE)
                    {   // Busco el permiso simple en la lista de permisos guardados y lo agrego al rol persistido
                        PermisoComposite permisoPersistido = BuscarComponentePorNombre(
                            permisosGuardados, componenteDefault.Nombre);

                        if (permisoPersistido != null)
                        {
                            rolPersistido.AgregarComponente(permisoPersistido);
                        }
                    }
                    else if (componenteDefault is RolBE)
                    {   // Busco el rol hijo en la lista de roles guardados y lo agrego al rol persistido
                        PermisoComposite rolHijoPersistido = BuscarComponentePorNombre(
                            rolesGuardados, componenteDefault.Nombre);

                        if (rolHijoPersistido != null)
                        {
                            rolPersistido.AgregarComponente(rolHijoPersistido);
                        }
                    }
                }
            }
        }

        private static PermisoComposite BuscarComponentePorNombre(List<PermisoComposite> permisos, string nombre)
        {   // Busco dentro de la lista de componentes si coincide el nombre de este con el dado por parámetro
            foreach (PermisoComposite permiso in permisos)
            {
                if (string.Equals(permiso.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return permiso;
                }
            }
            return null;
        }

        private static bool ExisteComponenteEnRol(PermisoComposite rol, PermisoComposite componente)
        {
            foreach (PermisoComposite componenteRol in rol.ObtenerComponentes())
            {
                bool mismoTipo = componenteRol.GetType() == componente.GetType();
                bool mismoNombre = string.Equals(componenteRol.Nombre, componente.Nombre, StringComparison.OrdinalIgnoreCase);

                if (mismoTipo && mismoNombre)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Voy retornando una lista de roles que deberian estar en el sistema por defecto
        /// </summary>
        /// <returns>Lista iterable de roles</returns>
        private static IEnumerable<PermisoComposite> ObtenerRolesPorDefecto()
        {
            yield return PermisosBLL.CrearRolRecepcionista();
            yield return PermisosBLL.CrearRolMozo();
            yield return PermisosBLL.CrearRolCocinero();
            yield return PermisosBLL.CrearRolCajero();
            yield return PermisosBLL.CrearRolGerente();
            yield return PermisosBLL.CrearRolRepositor();
            yield return PermisosBLL.CrearRolAdministrador();
        }

        private static void AsegurarUsuariosIniciales()
        {   // Obtengo la lista de usuarios del sistema y, si no hay ninguno, creo el usuario administrador inicial
            List<UsuarioBE> usuarios = _usuarioBLL.ObtenerTodos();
            if (usuarios.Count() == 0)
            {
                CrearAdministradorInicial();
            }
        }

        private static void CrearAdministradorInicial()
        {   // Obtengo el rol de administrador
            PermisoComposite rolAdministrador = _permisosBLL.ObtenerTodosRoles().FirstOrDefault(
                r => string.Equals(r.Nombre, PermisosBaseBE.RolAdministrador, StringComparison.OrdinalIgnoreCase));

            // Creo el usuario con el rol
            UsuarioBE administrador = new UsuarioBE
            {
                Nombre = UsuarioBLL.NombreAdministradorBase,
                Telefono = "000-000",
                Clave = "admin",
                ClaveEncriptada = false,
                Activo = true,
            };

            // Agrego el rol de administrador al usuario
            administrador.AgregarPermiso(rolAdministrador);

            // Creo el usuario administrador
            _usuarioBLL.CrearUsuario(administrador);
        }
    }
}
