using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class PermisosBLL
    {
        private readonly PermisoSimpleMPP _permisoSimpleMPP;
        private readonly RolMPP _rolMPP;

        public PermisosBLL()
        {
            _permisoSimpleMPP = new PermisoSimpleMPP();
            _rolMPP = new RolMPP();
        }

        public static List<PermisoComposite> ObtenerPermisosBase()
        {   // Obtiene una copia de los permisos base definidos en PermisosSistemaBE
            return PermisosBaseBE.ObtenerPermisosBase();
        }

        public List<PermisoComposite> ObtenerTodosPermisos()
        {
            return _permisoSimpleMPP.ObtenerTodos().ToList<PermisoComposite>();
        }

        public static PermisoComposite CrearRolRecepcionista()
        {
            return CrearRolActor(PermisosBaseBE.RolRecepcionista);
        }

        public static PermisoComposite CrearRolMozo()
        {
            return CrearRolActor(PermisosBaseBE.RolMozo);
        }

        public static PermisoComposite CrearRolCocinero()
        {
            return CrearRolActor(PermisosBaseBE.RolCocinero);
        }

        public static PermisoComposite CrearRolCajero()
        {
            return CrearRolActor(PermisosBaseBE.RolCajero);
        }

        public static PermisoComposite CrearRolGerente()
        {
            return CrearRolActor(PermisosBaseBE.RolGerente);
        }

        public static PermisoComposite CrearRolRepositor()
        {
            return CrearRolActor(PermisosBaseBE.RolRepositor);
        }

        public static PermisoComposite CrearRolAdministrador()
        {
            return CrearRolActor(PermisosBaseBE.RolAdministrador);
        }

        private static PermisoComposite CrearRolActor(string nombreRol)
        {
            PermisoComposite rol = null;
            foreach (PermisoComposite rolBase in PermisosBaseBE.ObtenerRolesBase())
            {
                if (string.Equals(rolBase.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase))
                {
                    rol = rolBase;
                }
            }

            if (rol == null)
            {
                return new RolBE(nombreRol) { Activo = true };
            }

            return rol;
        }

        private void ValidarNombreRol(string nombreRol, int idRolActual = 0)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
            {
                throw new InvalidOperationException("El nombre del rol es requerido.");
            }

            foreach (PermisoComposite rol in _rolMPP.ObtenerActivos())
            {
                if (rol.Id != idRolActual && string.Equals(rol.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Ya existe un rol con el mismo nombre.");
                }
            }
        }

        public void GuardarTodosPermisos(List<PermisoComposite> permisos)
        {
            _permisoSimpleMPP.GuardarTodos(permisos.OfType<PermisoSimpleBE>().ToList());
        }

        public void GuardarTodosRoles(List<PermisoComposite> roles)
        {
            _rolMPP.GuardarTodos(roles.OfType<RolBE>().ToList());
        }

        public void CrearRol(string nombreRol)
        {
            ValidarNombreRol(nombreRol);

            PermisoComposite nuevoRol = new RolBE(nombreRol) { Activo = true };
            _rolMPP.Crear(nuevoRol as RolBE);
        }

        public void ActualizarRol(PermisoComposite rol, string nombreRol)
        {
            if (rol == null)
            {
                throw new InvalidOperationException("Seleccione un rol válido.");
            }
            rol = _rolMPP.ObtenerPorId(rol.Id);
            if (rol == null || !rol.Activo)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }

            // Valido el nombre del rol, pasando el Id para excluir el rol actual de la validación de duplicados
            ValidarNombreRol(nombreRol, rol.Id);

            rol.Nombre = nombreRol;
            rol.Activo = true;
            _rolMPP.Actualizar(rol as RolBE);
        }

        public void EliminarRol(PermisoComposite rol)
        {
            rol = _rolMPP.ObtenerPorId(rol.Id);
            _rolMPP.Eliminar(rol.Id);
        }

        public void AgregarPermisoARol(PermisoComposite rol, PermisoComposite permiso)
        {
            rol = _rolMPP.ObtenerPorId(rol.Id);
            permiso = _permisoSimpleMPP.ObtenerPorId(permiso.Id);

            if (rol == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }
            if (permiso == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }
            if (rol.TienePermiso(permiso.Nombre))
            {
                throw new InvalidOperationException("El rol ya tiene el permiso.");
            }

            rol.AgregarComponente(permiso);
            rol.Activo = true;
            _rolMPP.Actualizar(rol as RolBE);
        }

        public void AgregarRolARol(PermisoComposite rolPadre, PermisoComposite rolHijo)
        {
            rolPadre = _rolMPP.ObtenerPorId(rolPadre.Id);
            rolHijo = _rolMPP.ObtenerPorId(rolHijo.Id);

            if (rolPadre == null)
            {
                throw new InvalidOperationException("Rol padre no encontrado.");
            }
            if (rolHijo == null)
            {
                throw new InvalidOperationException("Rol hijo no encontrado.");
            }
            if (rolPadre.Id == rolHijo.Id)
            {
                throw new InvalidOperationException("Un rol no puede asociarse a sí mismo.");
            }

            if (RolContieneRol(rolHijo, rolPadre))
            {
                throw new InvalidOperationException("No se puede generar una relación circular entre roles.");
            }

            if (RolContieneRol(rolPadre, rolHijo))
            {
                throw new InvalidOperationException("El rol padre ya contiene al rol.");
            }

            rolPadre.AgregarComponente(rolHijo);
            rolPadre.Activo = true;
            _rolMPP.Actualizar(rolPadre as RolBE);
        }

        public void EliminarPermisoDeRol(PermisoComposite rol, PermisoComposite permiso)
        {
            if (rol == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }
            if (permiso == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }

            rol = _rolMPP.ObtenerPorId(rol.Id);
            if (rol == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }

            PermisoComposite permisoEncontrado = null;
            foreach (PermisoComposite componente in rol.ObtenerComponentes())
            {
                if (componente is PermisoSimpleBE && componente.Id == permiso.Id)
                {
                    permisoEncontrado = componente;
                    break;
                }
            }

            if (permisoEncontrado == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }

            rol.EliminarComponente(permisoEncontrado);
            rol.Activo = true;
            _rolMPP.Actualizar(rol as RolBE);
        }

        public void EliminarRolDeRol(PermisoComposite rolPadre, PermisoComposite rolHijo)
        {
            if (rolPadre == null)
            {
                throw new InvalidOperationException("Rol padre no encontrado.");
            }
            if (rolHijo == null)
            {
                throw new InvalidOperationException("Rol hijo no encontrado.");
            }

            rolPadre = _rolMPP.ObtenerPorId(rolPadre.Id);
            if (rolPadre == null)
            {
                throw new InvalidOperationException("Rol padre no encontrado.");
            }

            PermisoComposite rolHijoEncontrado = null;
            foreach (PermisoComposite componente in rolPadre.ObtenerComponentes())
            {
                if (componente is RolBE && componente.Id == rolHijo.Id)
                {
                    rolHijoEncontrado = componente;
                    break;
                }
            }

            if (rolHijoEncontrado == null)
            {
                throw new InvalidOperationException("Rol hijo no encontrado.");
            }

            rolPadre.EliminarComponente(rolHijoEncontrado);
            rolPadre.Activo = true;
            _rolMPP.Actualizar(rolPadre as RolBE);
        }

        /// <summary>
        /// Verifica de forma recursiva si un rol contiene otro rol, ya sea directamente o a través de roles anidados
        /// </summary>
        /// <param name="rol"></param>
        /// <param name="rolBuscado"></param>
        /// <returns></returns>
        private bool RolContieneRol(PermisoComposite rol, PermisoComposite rolBuscado)
        {
            if (rol == null)
            {
                return false;
            }

            foreach (PermisoComposite componente in rol.ObtenerComponentes())
            {
                if (componente is not RolBE rolHijo) continue;

                if (rolHijo.Id == rolBuscado.Id || RolContieneRol(rolHijo, rolBuscado))
                {
                    return true;
                }
            }

            return false;
        }

        public List<PermisoComposite> ObtenerTodosRoles()
        {
            return _rolMPP.ObtenerActivos().ToList<PermisoComposite>();
        }

        public List<PermisoComposite> ObtenerTodosRolesRegistrados()
        {
            return _rolMPP.ObtenerTodos().Cast<PermisoComposite>().ToList();
        }

        public PermisoComposite ObtenerRolPorId(int id)
        {
            return _rolMPP.ObtenerPorId(id);
        }

        public PermisoComposite ObtenerPermisoPorId(int id)
        {
            return _permisoSimpleMPP.ObtenerPorId(id);
        }

        /// <summary>
        /// Reconstruye las asignaciones de un usuario a partir de los catálogos actuales.
        /// Conserva solo roles y permisos activos, descarta referencias inexistentes y duplicados por ID, y resuelve 
        /// recursivamente los componentes de cada rol. Devuelve copias sin modificar las asignaciones recibidas.
        /// </summary>
        /// <param name="asignaciones"></param>
        /// <param name="rolesCatalogo"></param>
        /// <param name="permisosCatalogo"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public List<PermisoComposite> ResolverAsignacionesVigentes(
            List<PermisoComposite> asignaciones,
            List<PermisoComposite> rolesCatalogo,
            List<PermisoComposite> permisosCatalogo)
        {
            Dictionary<int, RolBE> roles = rolesCatalogo.OfType<RolBE>().Where(
                r => r.Activo).ToDictionary(r => r.Id);

            Dictionary<int, PermisoSimpleBE> permisos = permisosCatalogo.OfType<PermisoSimpleBE>().Where(
                p => p.Activo).ToDictionary(p => p.Id);

            List<PermisoComposite> resultado = new List<PermisoComposite>();
            HashSet<int> rolesVistos = new HashSet<int>();
            HashSet<int> permisosVistos = new HashSet<int>();

            foreach (PermisoComposite asignacion in asignaciones ?? Enumerable.Empty<PermisoComposite>())
            {
                if (asignacion is RolBE && rolesVistos.Add(asignacion.Id))
                {
                    PermisoComposite rolActual = ResolverRol(
                        asignacion.Id, roles, permisos, new HashSet<int>());

                    if (rolActual != null)
                    {
                        resultado.Add(rolActual);
                    }
                }
                else if (asignacion is PermisoSimpleBE && 
                    permisosVistos.Add(asignacion.Id) && 
                    permisos.TryGetValue(asignacion.Id, out PermisoSimpleBE permisoActual))
                {
                    resultado.Add(new PermisoSimpleBE(permisoActual.Nombre)
                    {
                        Id = permisoActual.Id,
                        Activo = true
                    });
                }
            }

            return resultado;
        }

        private static RolBE ResolverRol(
            int id,
            Dictionary<int, RolBE> roles,
            Dictionary<int, PermisoSimpleBE> permisos,
            HashSet<int> camino)
        {
            if (!roles.TryGetValue(id, out RolBE fuente))
            {
                return null;
            }

            if (!camino.Add(id))
            {
                throw new InvalidOperationException("Se detectó un ciclo entre roles.");
            }

            try
            {
                PermisoComposite actual = new RolBE(fuente.Nombre)
                {
                    Id = fuente.Id,
                    Activo = true
                };

                HashSet<int> rolesHijosVistos = new HashSet<int>();
                HashSet<int> permisosHijosVistos = new HashSet<int>();

                foreach (PermisoComposite enlace in fuente.ObtenerComponentes())
                {
                    // Del objeto anidado se toma solamente su ID.
                    if (enlace is RolBE && rolesHijosVistos.Add(enlace.Id))
                    {
                        PermisoComposite hijoActual = ResolverRol(
                            enlace.Id, roles, permisos, camino);

                        if (hijoActual != null)
                        {
                            actual.AgregarComponente(hijoActual);
                        }
                    }
                    else if (enlace is PermisoSimpleBE
                             && permisosHijosVistos.Add(enlace.Id)
                             && permisos.TryGetValue(enlace.Id, out PermisoSimpleBE permisoActual))
                    {
                        actual.AgregarComponente(
                            new PermisoSimpleBE(permisoActual.Nombre)
                            {
                                Id = permisoActual.Id,
                                Activo = true
                            });
                    }
                }

                return actual as RolBE;
            }
            finally
            {
                camino.Remove(id);
            }
        }
    }
}
