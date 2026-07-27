using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;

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
            ValidarAcceso();
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerTodos();
        }

        public List<PermisoNodoDTO> ObtenerRoles()
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerRoles()
                .Where(r => PermisosSistemaBE.EsRolActor(r.Nombre))
                .OrderBy(r => PermisosSistemaBE.ObtenerOrdenRolActor(r.Nombre))
                .ThenBy(r => r.Nombre)
                .Select(MapearRol)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisos()
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerPermisos()
                .Select(NormalizarPermiso)
                .Where(p => p != null)
                .GroupBy(p => p.Nombre)
                .Select(g => g.First())
                .OrderBy(p => PermisosSistemaBE.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion)
                .ThenBy(p => PermisosSistemaBE.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista)
                .Select(MapearPermiso)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisosPorRol(int rolId)
        {
            ValidarAcceso();
            return ObtenerPermisosVista(_usuarioBLL.ObtenerPermisosDelRol(rolId))
                .Select(MapearPermiso)
                .Where(p => p != null)
                .ToList();
        }

        public List<PermisoNodoDTO> ObtenerRolesPermisosDelUsuario(int usuarioId)
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerPermisosDelUsuario(usuarioId)
                .OrderBy(p => p.Nombre)
                .Select(MapearComponente)
                .Where(p => p != null)
                .ToList();
        }

        public void CrearUsuario(string nombre, string telefono, string clave, bool activo)
        {
            ValidarAcceso();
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
            ValidarAcceso();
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
            ValidarAcceso();
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            ValidarAcceso();
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        public void CrearRol(string nombreRol)
        {
            ValidarAcceso();
            _usuarioBLL.CrearRol(nombreRol, _usuarioAdmin.Id);
        }

        public void ActualizarRol(int idRol, string nombreRol)
        {
            ValidarAcceso();
            _usuarioBLL.ActualizarRol(idRol, nombreRol, _usuarioAdmin.Id);
        }

        public void EliminarRol(int idRol)
        {
            ValidarAcceso();
            _usuarioBLL.EliminarRol(idRol, _usuarioAdmin.Id);
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId)
        {
            ValidarAcceso();
            _usuarioBLL.AsignarRolAUsuario(usuarioId, rolId, _usuarioAdmin.Id);
        }

        public void EliminarRolDeUsuario(int usuarioId, int rolId)
        {
            ValidarAcceso();
            _usuarioBLL.EliminarRolDeUsuario(usuarioId, rolId, _usuarioAdmin.Id);
        }

        public void AsignarPermisoAUsuario(int usuarioId, int permisoId)
        {
            ValidarAcceso();
            _usuarioBLL.AsignarPermisoAUsuario(usuarioId, permisoId, _usuarioAdmin.Id);
        }

        public void EliminarPermisoDeUsuario(int usuarioId, int permisoId)
        {
            ValidarAcceso();
            _usuarioBLL.EliminarPermisoDeUsuario(usuarioId, permisoId, _usuarioAdmin.Id);
        }

        public void AgregarPermisoARol(int rolId, int permisoId)
        {
            ValidarAcceso();
            _usuarioBLL.AgregarPermisoARol(rolId, permisoId, _usuarioAdmin.Id);
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId)
        {
            ValidarAcceso();
            _usuarioBLL.AgregarRolARol(rolPadreId, rolHijoId, _usuarioAdmin.Id);
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId)
        {
            ValidarAcceso();
            _usuarioBLL.EliminarPermisoDeRol(rolId, permisoId, _usuarioAdmin.Id);
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId)
        {
            ValidarAcceso();
            _usuarioBLL.EliminarRolDeRol(rolPadreId, rolHijoId, _usuarioAdmin.Id);
        }

        public static bool PuedeGestionarPermisos(UsuarioBE usuario)
        {
            return usuario != null
                && UsuarioBLL.TienePermiso(usuario, PermisosSistemaBE.GestionRolesPermisos);
        }

        private PermisoNodoDTO MapearComponente(PermisosComposite componente)
        {
            if (componente is RolBE rol)
                return MapearRol(rol);

            if (componente is PermisoSimpleBE permiso)
                return MapearPermiso(permiso);

            return null;
        }

        private PermisoNodoDTO MapearRol(RolBE rol)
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

        private PermisoNodoDTO MapearPermiso(PermisoSimpleBE permiso)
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

        private static List<PermisoSimpleBE> ObtenerPermisosVista(IEnumerable<PermisosComposite> componentes)
        {
            var permisos = new Dictionary<string, PermisoSimpleBE>(StringComparer.Ordinal);

            foreach (var componente in componentes ?? Enumerable.Empty<PermisosComposite>())
                AgregarPermisosVista(componente, permisos);

            return permisos.Values
                .OrderBy(p => PermisosSistemaBE.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion)
                .ThenBy(p => PermisosSistemaBE.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista)
                .ThenBy(p => p.Nombre)
                .ToList();
        }

        private static void AgregarPermisosVista(PermisosComposite componente, IDictionary<string, PermisoSimpleBE> permisos)
        {
            if (componente is PermisoSimpleBE permiso)
            {
                var permisoVista = NormalizarPermiso(permiso);
                if (permisoVista != null && !permisos.ContainsKey(permisoVista.Nombre))
                    permisos.Add(permisoVista.Nombre, permisoVista);

                return;
            }

            if (componente is RolBE rol)
            {
                foreach (var hijo in rol.ObtenerComponentes())
                    AgregarPermisosVista(hijo, permisos);
            }
        }

        private static PermisoSimpleBE NormalizarPermiso(PermisoSimpleBE permiso)
        {
            if (permiso == null)
                return null;

            var nombreVista = PermisosSistemaBE.NormalizarPermiso(permiso.Nombre);
            return PermisosSistemaBE.EsPermisoBase(nombreVista)
                ? PermisoSimpleBLL.Crear(nombreVista)
                : null;
        }

        private void ValidarAcceso()
        {
            if (!PuedeGestionarPermisos(_usuarioAdmin))
                throw new InvalidOperationException("El usuario no tiene permiso para gestionar roles y permisos.");
        }
    }
}
