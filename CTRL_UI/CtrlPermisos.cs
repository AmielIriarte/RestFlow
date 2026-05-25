using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;
using Mapper;
using Services;

namespace CTRL_UI
{
    /// <summary>
    /// Controlador para la gestión de usuarios y permisos.
    /// Maneja ABM de usuarios, asignación de permisos y encriptación de contraseñas.
    /// </summary>
    public class CtrlPermisos
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly UsuarioMPP _usuarioMPP;
        private readonly XmlRepository<Rol> _repoRoles;
        private readonly XmlRepository<PermisoSimple> _repoPermisos;
        private UsuarioBE _usuarioAdmin;

        public CtrlPermisos()
        {
            _usuarioMPP = new UsuarioMPP();
            _repoRoles = new XmlRepository<Rol>();
            _repoPermisos = new XmlRepository<PermisoSimple>();
        }

        public CtrlPermisos(UsuarioBE usuarioAdmin) : this()
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        // ==================== MÉTODOS COMPATIBLES CON FORMULARIO ANTERIOR ====================

        /// <summary>
        /// Obtiene todos los usuarios del sistema (método compatible con formulario anterior).
        /// </summary>
        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            return _usuarioMPP.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene todos los roles del sistema (método compatible con formulario anterior).
        /// </summary>
        public List<Rol> ObtenerTodosRoles()
        {
            return _repoRoles.GetAll();
        }

        /// <summary>
        /// Obtiene todos los permisos simples del sistema (método compatible con formulario anterior).
        /// </summary>
        public List<PermisoSimple> ObtenerTodosPermisos()
        {
            return _repoPermisos.GetAll();
        }

        // ==================== MÉTODOS NUEVOS PARA ABM DE USUARIOS ====================

        /// <summary>
        /// Obtiene todos los usuarios activos.
        /// </summary>
        public List<UsuarioBE> ObtenerUsuarios()
        {
            if (_usuarioBLL == null)
                return ObtenerTodosUsuarios();
            return _usuarioBLL.ObtenerActivos();
        }

        /// <summary>
        /// Obtiene todos los usuarios incluyendo inactivos.
        /// </summary>
        public List<UsuarioBE> ObtenerTodosLosUsuarios()
        {
            if (_usuarioBLL == null)
                return ObtenerTodosUsuarios();
            return _usuarioBLL.ObtenerTodos();
        }

        /// <summary>
        /// Crea un nuevo usuario con contraseña encriptada.
        /// </summary>
        public void CrearUsuario(string nombre, string telefono, string clave, List<PermisoComponent> permisos)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("El nombre del usuario es requerido.");

            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 4)
                throw new InvalidOperationException("La contraseña debe tener al menos 4 caracteres.");

            var usuarioExistente = _usuarioBLL.ObtenerTodos().FirstOrDefault(u => u.Nombre == nombre);
            if (usuarioExistente != null)
                throw new InvalidOperationException("Ya existe un usuario con ese nombre.");

            var nuevoUsuario = new UsuarioBE
            {
                Nombre = nombre,
                Clave = clave,
                ClaveEncriptada = false,
                Activo = true
            };

            if (!string.IsNullOrEmpty(telefono))
                nuevoUsuario.Telefono = telefono;

            if (permisos != null && permisos.Count > 0)
            {
                foreach (var permiso in permisos)
                {
                    nuevoUsuario.AgregarPermiso(permiso);
                }
            }

            _usuarioBLL.CrearUsuario(nuevoUsuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        public void ActualizarUsuario(UsuarioBE usuario)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            if (usuario == null)
                throw new InvalidOperationException("Usuario inválido.");

            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Desactiva un usuario (baja lógica).
        /// </summary>
        public void DesactivarUsuario(int usuarioId)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Reactiva un usuario desactivado.
        /// </summary>
        public void ReactivarUsuario(int usuarioId)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            _usuarioBLL.ReactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        // ==================== GESTIÓN DE CONTRASEÑAS ====================

        /// <summary>
        /// Obtiene la contraseña desencriptada de un usuario (solo para demostración).
        /// Registra en bitácora.
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Cambia la contraseña de un usuario.
        /// </summary>
        public void CambiarClave(int usuarioId, string claveActual, string claveNueva)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 4)
                throw new InvalidOperationException("La nueva contraseña debe tener al menos 4 caracteres.");

            _usuarioBLL.CambiarClave(usuarioId, claveActual, claveNueva, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Resetea la contraseña de un usuario (solo admin).
        /// </summary>
        public void ResetearClave(int usuarioId, string claveNueva)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 4)
                throw new InvalidOperationException("La nueva contraseña debe tener al menos 4 caracteres.");

            _usuarioBLL.ResetearClave(usuarioId, claveNueva, _usuarioAdmin.Id);
        }

        // ==================== GESTIÓN DE PERMISOS ====================

        /// <summary>
        /// Obtiene todos los permisos simples disponibles en el sistema.
        /// </summary>
        public List<PermisoSimple> ObtenerPermisosSimples()
        {
            return new List<PermisoSimple>
            {
                // GESTIÓN DE RESERVAS
                new PermisoSimple("ConsultarDisponibilidad") { Id = 1 },
                new PermisoSimple("RegistrarReserva") { Id = 2 },
                new PermisoSimple("ModificarReserva") { Id = 3 },
                new PermisoSimple("CancelarReserva") { Id = 4 },
                new PermisoSimple("ConfirmarReserva") { Id = 5 },
                new PermisoSimple("RegistrarCliente") { Id = 6 },
                new PermisoSimple("ModificarCliente") { Id = 7 },
                new PermisoSimple("ConsultarHistorialCliente") { Id = 8 },

                // GESTIÓN DE VENTAS Y FACTURACIÓN - Facturación
                new PermisoSimple("GenerarFactura") { Id = 9 },
                new PermisoSimple("AplicarDescuentos") { Id = 10 },
                new PermisoSimple("EmitirFactura") { Id = 11 },

                // GESTIÓN DE VENTAS Y FACTURACIÓN - Pagos
                new PermisoSimple("RegistrarPago") { Id = 12 },
                new PermisoSimple("ValidarTransaccion") { Id = 13 },
                new PermisoSimple("EmitirRecibo") { Id = 14 },

                // GESTIÓN OPERATIVA - Mesas
                new PermisoSimple("OcuparMesa") { Id = 15 },
                new PermisoSimple("LiberarMesa") { Id = 16 },
                new PermisoSimple("ConsultarEstadoMesas") { Id = 17 },

                // GESTIÓN OPERATIVA - Pedidos
                new PermisoSimple("RegistrarPedido") { Id = 18 },
                new PermisoSimple("EntregarPedido") { Id = 19 },
                new PermisoSimple("ConsultarPedidosOperativo") { Id = 20 },

                // GESTIÓN OPERATIVA - Cocina
                new PermisoSimple("ConsultarPedidosCocinero") { Id = 21 },
                new PermisoSimple("PreparerPedido") { Id = 22 },
                new PermisoSimple("FinalizarPedido") { Id = 23 },

                // GESTIÓN DE INVENTARIO - Control de Stock
                new PermisoSimple("DescontarInsumos") { Id = 24 },
                new PermisoSimple("ConsultarStock") { Id = 25 },
                new PermisoSimple("GestionarAlertas") { Id = 26 },

                // GESTIÓN DE INVENTARIO - Gestión de Insumos
                new PermisoSimple("RegistrarInsumo") { Id = 27 },
                new PermisoSimple("IngresarInsumo") { Id = 28 },
                new PermisoSimple("ActualizarInsumo") { Id = 29 },

                // GESTIÓN DE INVENTARIO - Proveedores
                new PermisoSimple("RegistrarProveedor") { Id = 30 },
                new PermisoSimple("ConsultarProveedores") { Id = 31 },
                new PermisoSimple("ModificarProveedor") { Id = 32 },

                // GESTIÓN DE INVENTARIO - Órdenes de Compra
                new PermisoSimple("GenerarOrdenCompra") { Id = 33 },
                new PermisoSimple("EnviarOrdenProveedor") { Id = 34 },
                new PermisoSimple("RecibirMercaderia") { Id = 35 },

                // GESTIÓN DE REPORTES
                new PermisoSimple("GenerarReporteVentas") { Id = 36 },
                new PermisoSimple("GenerarReporteStock") { Id = 37 },
                new PermisoSimple("GenerarReporteFinanciero") { Id = 38 },
                new PermisoSimple("GenerarReportePedidos") { Id = 39 },

                // GESTIÓN DE ADMINISTRACIÓN Y SISTEMA
                new PermisoSimple("GestionarPermisos") { Id = 40 },
                new PermisoSimple("GestionarRoles") { Id = 41 },
                new PermisoSimple("GestionarUsuarios") { Id = 42 },
                new PermisoSimple("VerRegistrosAuditoria") { Id = 43 },
                new PermisoSimple("ConfigurarSistema") { Id = 44 }
            };
        }

        /// <summary>
        /// Crea un rol con los permisos especificados.
        /// </summary>
        public Rol CrearRol(string nombreRol, List<PermisoComponent> permisos = null)
        {
            var rol = new Rol(nombreRol);

            if (permisos != null && permisos.Count > 0)
            {
                foreach (var permiso in permisos)
                {
                    rol.AgregarPermiso(permiso);
                }
            }

            return rol;
        }

        /// <summary>
        /// Crea un nuevo rol y lo persiste en XML.
        /// </summary>
        public void CrearRol(string nombreRol)
        {
            var rol = new Rol(nombreRol) { Id = _repoRoles.GetAll().Count > 0 ? _repoRoles.GetAll().Max(r => r.Id) + 1 : 1 };
            _repoRoles.Add(rol);
        }

        /// <summary>
        /// Actualiza un rol existente.
        /// </summary>
        public void ActualizarRol(int idRol, string nombreRol)
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol != null)
            {
                rol.Nombre = nombreRol;
                _repoRoles.Update(rol);
            }
        }

        /// <summary>
        /// Elimina un rol del sistema.
        /// </summary>
        public void EliminarRol(int idRol)
        {
            _repoRoles.Delete(idRol);
        }

        /// <summary>
        /// Crea un nuevo permiso simple.
        /// </summary>
        public void CrearPermiso(string nombrePermiso)
        {
            var permiso = new PermisoSimple(nombrePermiso) { Id = _repoPermisos.GetAll().Count > 0 ? _repoPermisos.GetAll().Max(p => p.Id) + 1 : 1 };
            _repoPermisos.Add(permiso);
        }

        /// <summary>
        /// Elimina un permiso del sistema.
        /// </summary>
        public void EliminarPermiso(int idPermiso)
        {
            _repoPermisos.Delete(idPermiso);
        }

        /// <summary>
        /// Verifica si un rol contiene un permiso específico.
        /// </summary>
        public bool RolContienePermiso(int rolId, int permisoId)
        {
            var rol = _repoRoles.GetById(rolId);
            if (rol == null) return false;

            return rol.ObtenerPermisos().Any(p => p.Id == permisoId);
        }

        /// <summary>
        /// Agrega un permiso a un rol.
        /// </summary>
        public void AgregarPermisoARol(int rolId, PermisoSimple permiso)
        {
            var rol = _repoRoles.GetById(rolId);
            if (rol != null)
            {
                rol.AgregarPermiso(permiso);
                _repoRoles.Update(rol);
            }
        }

        /// <summary>
        /// Elimina un permiso de un rol.
        /// </summary>
        public void EliminarPermisoDeRol(int rolId, PermisoSimple permiso)
        {
            var rol = _repoRoles.GetById(rolId);
            if (rol != null)
            {
                rol.EliminarPermiso(permiso);
                _repoRoles.Update(rol);
            }
        }

        /// <summary>
        /// Verifica si un usuario tiene un rol específico.
        /// </summary>
        public bool UsuarioTieneRol(int usuarioId, int rolId)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null) return false;

            return usuario.Permisos.Any(p => p.Id == rolId);
        }

        /// <summary>
        /// Asigna un rol a un usuario.
        /// </summary>
        public void AsignarRolAUsuario(int usuarioId, Rol rol)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.AgregarPermiso(rol);
                _usuarioMPP.Actualizar(usuario);
            }
        }

        /// <summary>
        /// Elimina un rol de un usuario.
        /// </summary>
        public void EliminarRolDeUsuario(int usuarioId, Rol rol)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.EliminarPermiso(rol);
                _usuarioMPP.Actualizar(usuario);
            }
        }

        /// <summary>
        /// Verifica si un usuario tiene un permiso directo (no a través de rol).
        /// </summary>
        public bool UsuarioTienePermisoDirecto(int usuarioId, int permisoId)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null) return false;

            return usuario.Permisos.OfType<PermisoSimple>().Any(p => p.Id == permisoId);
        }

        /// <summary>
        /// Asigna un permiso directo a un usuario.
        /// </summary>
        public void AsignarPermisoAUsuario(int usuarioId, PermisoSimple permiso)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.AgregarPermiso(permiso);
                _usuarioMPP.Actualizar(usuario);
            }
        }

        /// <summary>
        /// Elimina un permiso directo de un usuario.
        /// </summary>
        public void EliminarPermisoDeUsuario(int usuarioId, PermisoSimple permiso)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.EliminarPermiso(permiso);
                _usuarioMPP.Actualizar(usuario);
            }
        }

        /// <summary>
        /// Agrega un permiso a un usuario.
        /// </summary>
        public void AgregarPermisoAUsuario(int usuarioId, PermisoComponent permiso)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.AgregarPermiso(permiso);
            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Quita un permiso de un usuario.
        /// </summary>
        public void QuitarPermisoDeUsuario(int usuarioId, PermisoComponent permiso)
        {
            if (_usuarioBLL == null)
                throw new InvalidOperationException("No hay usuario admin autenticado");

            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.EliminarPermiso(permiso);
            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Obtiene todos los permisos de un usuario (simples y compuestos).
        /// </summary>
        public List<PermisoComponent> ObtenerPermisosDelUsuario(int usuarioId)
        {
            if (_usuarioBLL == null)
            {
                var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
                if (usuario == null)
                    return new List<PermisoComponent>();
                return usuario.Permisos;
            }

            var usr = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usr == null)
                return new List<PermisoComponent>();

            return usr.Permisos;
        }

        /// <summary>
        /// Obtiene todos los permisos simples que tiene un usuario (incluyendo los de los roles).
        /// </summary>
        public List<PermisoSimple> ObtenerPermisosSimpleDelUsuario(int usuarioId)
        {
            var permisos = new List<PermisoSimple>();
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);

            if (usuario == null)
                return permisos;

            foreach (var permiso in usuario.Permisos)
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisos.Add(permisoSimple);
                }
                else if (permiso is Rol rol)
                {
                    // Obtener permisos simples del rol recursivamente
                    permisos.AddRange(ObtenerPermisosSimpleDelRol(rol));
                }
            }

            return permisos.Distinct().ToList();
        }

        /// <summary>
        /// Obtiene recursivamente todos los permisos simples de un rol.
        /// </summary>
        private List<PermisoSimple> ObtenerPermisosSimpleDelRol(Rol rol)
        {
            var permisos = new List<PermisoSimple>();

            foreach (var permiso in rol.ObtenerPermisos())
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisos.Add(permisoSimple);
                }
                else if (permiso is Rol rolAnidado)
                {
                    permisos.AddRange(ObtenerPermisosSimpleDelRol(rolAnidado));
                }
            }

            return permisos;
        }
    }
}
