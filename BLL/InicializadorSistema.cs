using System;
using System.Collections.Generic;
using BE;
using Mapper;
using Services;

namespace BLL
{
    /// <summary>
    /// Inicializa el sistema con datos y configuraciones requeridas.
    /// Se ejecuta la primera vez que se inicia la aplicación.
    /// </summary>
    public class InicializadorSistema
    {
        private readonly UsuarioMPP _usuarioMPP;
        private readonly BitacoraMPP _bitacoraMPP;

        public InicializadorSistema()
        {
            _usuarioMPP = new UsuarioMPP();
            _bitacoraMPP = new BitacoraMPP();
        }

        /// <summary>
        /// Inicializa el sistema con el usuario admin si no existen usuarios.
        /// </summary>
        public void InicializarSistema()
        {
            try
            {
                var usuarios = _usuarioMPP.ObtenerTodos();

                // Si ya hay usuarios, no hacer nada
                if (usuarios.Count > 0)
                    return;

                // Crear usuario admin inicial
                var usuarioAdmin = new UsuarioBE
                {
                    Id = 1,
                    Nombre = "admin",
                    Clave = "admin123",  // Contraseña por defecto
                    Activo = true,
                    ClaveEncriptada = false
                };

                // Asignar rol de administrador
                var rolAdmin = new Rol("Administrador") { Id = 1 };
                rolAdmin.AgregarPermiso(new PermisoSimple("GestionarUsuarios") { Id = 1 });
                rolAdmin.AgregarPermiso(new PermisoSimple("GestionarPermisos") { Id = 2 });
                rolAdmin.AgregarPermiso(new PermisoSimple("RealizarBackup") { Id = 3 });
                rolAdmin.AgregarPermiso(new PermisoSimple("RealizarRestore") { Id = 4 });
                rolAdmin.AgregarPermiso(new PermisoSimple("VerBitacora") { Id = 5 });
                rolAdmin.AgregarPermiso(new PermisoSimple("TomarPedido") { Id = 6 });
                rolAdmin.AgregarPermiso(new PermisoSimple("PrepararPedido") { Id = 7 });
                rolAdmin.AgregarPermiso(new PermisoSimple("GenerarFactura") { Id = 8 });
                rolAdmin.AgregarPermiso(new PermisoSimple("GenerarDashboard") { Id = 9 });
                rolAdmin.AgregarPermiso(new PermisoSimple("GestionarStock") { Id = 10 });

                usuarioAdmin.AgregarPermiso(rolAdmin);

                // Encriptar la contraseña
                usuarioAdmin.EncriptarClave();

                // Guardar usuario
                _usuarioMPP.Crear(usuarioAdmin);

                // Registrar en bitácora
                _bitacoraMPP.RegistrarEvento("SISTEMA", "Sistema inicializado. Usuario admin creado.", 1);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema.", ex);
            }
        }
    }
}
