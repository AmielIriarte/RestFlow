using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    public class CtrlPermisos
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlPermisos()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            return _usuarioBLL.ObtenerTodos();
        }

        public List<PermisoNodoDTO> ObtenerRoles()
        {
            return _usuarioBLL.ObtenerRoles()
                .Where(r => PermisosSistema.EsRolActor(r.Nombre))
                .OrderBy(r => PermisosSistema.ObtenerOrdenRolActor(r.Nombre))
                .ThenBy(r => r.Nombre)
                .Select(MapearRol)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisos()
        {
            return _usuarioBLL.ObtenerPermisos()
                .Select(NormalizarPermiso)
                .Where(p => p != null)
                .GroupBy(p => p.Nombre)
                .Select(g => g.First())
                .OrderBy(p => PermisosSistema.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion)
                .ThenBy(p => PermisosSistema.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista)
                .Select(MapearPermiso)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisosPorRol(int rolId)
        {
            return ObtenerPermisosVista(_usuarioBLL.ObtenerPermisosDelRol(rolId))
                .Select(MapearPermiso)
                .Where(p => p != null)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerRolesPermisosDelUsuario(int usuarioId)
        {
            return _usuarioBLL.ObtenerPermisosDelUsuario(usuarioId)
                .OrderBy(p => p.Nombre)
                .Select(MapearComponente)
                .Where(p => p != null)
                .ToList();
        }

        public void CrearUsuario(string nombre, string telefono, string clave, bool activo)
        {
            _usuarioBLL.CrearUsuario(new UsuarioBE
            {
                Nombre = nombre,
                Telefono = telefono,
                Clave = clave,
                ClaveEncriptada = false,
                Activo = activo
            }, _usuarioAdmin.Id);
        }

        public void ActualizarUsuario(int usuarioId, string nombre, string telefono, string nuevaClave, bool activo)
        {
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.Nombre = nombre;
            usuario.Telefono = telefono;
            usuario.Activo = activo;

            if (!string.IsNullOrWhiteSpace(nuevaClave))
            {
                usuario.Clave = nuevaClave;
                usuario.ClaveEncriptada = false;
            }

            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        public void DesactivarUsuario(int usuarioId)
        {
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        public void CrearRol(string nombreRol)
        {
            _usuarioBLL.CrearRol(nombreRol, _usuarioAdmin.Id);
        }

        public void ActualizarRol(int idRol, string nombreRol)
        {
            _usuarioBLL.ActualizarRol(idRol, nombreRol, _usuarioAdmin.Id);
        }

        public void EliminarRol(int idRol)
        {
            _usuarioBLL.EliminarRol(idRol, _usuarioAdmin.Id);
        }

        public void CrearPermiso(string nombrePermiso)
        {
            _usuarioBLL.CrearPermiso(nombrePermiso, _usuarioAdmin.Id);
        }

        public void ActualizarPermiso(int idPermiso, string nombrePermiso)
        {
            _usuarioBLL.ActualizarPermiso(idPermiso, nombrePermiso, _usuarioAdmin.Id);
        }

        public void EliminarPermiso(int idPermiso)
        {
            _usuarioBLL.EliminarPermiso(idPermiso, _usuarioAdmin.Id);
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId)
        {
            _usuarioBLL.AsignarRolAUsuario(usuarioId, rolId, _usuarioAdmin.Id);
        }

        public void EliminarRolDeUsuario(int usuarioId, int rolId)
        {
            _usuarioBLL.EliminarRolDeUsuario(usuarioId, rolId, _usuarioAdmin.Id);
        }

        public void AsignarPermisoAUsuario(int usuarioId, int permisoId)
        {
            _usuarioBLL.AsignarPermisoAUsuario(usuarioId, permisoId, _usuarioAdmin.Id);
        }

        public void EliminarPermisoDeUsuario(int usuarioId, int permisoId)
        {
            _usuarioBLL.EliminarPermisoDeUsuario(usuarioId, permisoId, _usuarioAdmin.Id);
        }

        public void AgregarPermisoARol(int rolId, int permisoId)
        {
            _usuarioBLL.AgregarPermisoARol(rolId, permisoId, _usuarioAdmin.Id);
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId)
        {
            _usuarioBLL.AgregarRolARol(rolPadreId, rolHijoId, _usuarioAdmin.Id);
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId)
        {
            _usuarioBLL.EliminarPermisoDeRol(rolId, permisoId, _usuarioAdmin.Id);
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId)
        {
            _usuarioBLL.EliminarRolDeRol(rolPadreId, rolHijoId, _usuarioAdmin.Id);
        }

        private PermisoNodoDTO MapearComponente(PermisoComponent componente)
        {
            if (componente is Rol rol)
                return MapearRol(rol);

            if (componente is PermisoSimple permiso)
                return MapearPermiso(permiso);

            return null;
        }

        private PermisoNodoDTO MapearRol(Rol rol)
        {
            return new PermisoNodoDTO
            {
                Id = rol.Id,
                Nombre = rol.Nombre,
                Tipo = "Rol",
                Hijos = ObtenerPermisosVista(rol.ObtenerComponentes())
                    .Select(MapearPermiso)
                    .Where(p => p != null)
                    .ToList()
            };
        }

        private PermisoNodoDTO MapearPermiso(PermisoSimple permiso)
        {
            var permisoVista = NormalizarPermiso(permiso);
            if (permisoVista == null)
                return null;

            return new PermisoNodoDTO
            {
                Id = permisoVista.Id,
                Nombre = permisoVista.Nombre,
                Tipo = "Permiso"
            };
        }

        private static List<PermisoSimple> ObtenerPermisosVista(IEnumerable<PermisoComponent> componentes)
        {
            var permisos = new Dictionary<string, PermisoSimple>(StringComparer.Ordinal);

            foreach (var componente in componentes ?? Enumerable.Empty<PermisoComponent>())
                AgregarPermisosVista(componente, permisos);

            return permisos.Values
                .OrderBy(p => PermisosSistema.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion)
                .ThenBy(p => PermisosSistema.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista)
                .ThenBy(p => p.Nombre)
                .ToList();
        }

        private static void AgregarPermisosVista(PermisoComponent componente, IDictionary<string, PermisoSimple> permisos)
        {
            if (componente is PermisoSimple permiso)
            {
                var permisoVista = NormalizarPermiso(permiso);
                if (permisoVista != null && !permisos.ContainsKey(permisoVista.Nombre))
                    permisos.Add(permisoVista.Nombre, permisoVista);

                return;
            }

            if (componente is Rol rol)
            {
                foreach (var hijo in rol.ObtenerComponentes())
                    AgregarPermisosVista(hijo, permisos);
            }
        }

        private static PermisoSimple NormalizarPermiso(PermisoSimple permiso)
        {
            if (permiso == null)
                return null;

            var nombreVista = PermisosSistema.NormalizarPermiso(permiso.Nombre);
            return PermisosSistema.EsPermisoBase(nombreVista)
                ? PermisoSimpleBLL.Crear(nombreVista)
                : null;
        }
    }
}
