using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class UsuarioMPP
    {
        private readonly XmlRepository<UsuarioBE> _repo = new XmlRepository<UsuarioBE>();

        public List<UsuarioBE> ObtenerTodos()
        {
            AsegurarDatosIniciales();
            return _repo.GetAll();
        }

        public void Guardar(UsuarioBE usuario) => _repo.Add(usuario);

        public void Crear(UsuarioBE usuario) => _repo.Add(usuario);

        public void Actualizar(UsuarioBE usuario) => _repo.Update(usuario);

        public void Eliminar(int id) => _repo.Delete(id);

        public UsuarioBE ObtenerPorId(int id) => _repo.GetById(id);

        public UsuarioBE BuscarPorNombreYClave(string nombre, string clave)
        {
            return ObtenerTodos().FirstOrDefault(u =>
                string.Equals(u.Nombre, nombre, StringComparison.OrdinalIgnoreCase) &&
                u.Clave == clave);
        }

        private void AsegurarDatosIniciales()
        {
            if (_repo.GetAll().Count > 0)
            {
                return;
            }

            _repo.SaveAll(CrearUsuariosPrueba());
        }

        private static List<UsuarioBE> CrearUsuariosPrueba()
        {
            List<UsuarioBE> listaUsuarios = new List<UsuarioBE>
            {
                new UsuarioBE(1, "Pedro", "111-111", "admin")
                {
                    Permisos = new List<PermisoComponent> { CrearRolAdministrador() }
                },
                new UsuarioBE(2, "José", "222-222", "recepcion")
                {
                    Permisos = new List<PermisoComponent> { CrearRolRecepcionista() }
                },
                new UsuarioBE(3, "Laura", "333-333", "mozo")
                {
                    Permisos = new List<PermisoComponent> { CrearRolMozo() }
                },
                new UsuarioBE(4, "Matías", "444-444", "cocina")
                {
                    Permisos = new List<PermisoComponent> { CrearRolCocinero() }
                },
                new UsuarioBE(5, "Ana", "555-555", "encargado")
                {
                    Permisos = new List<PermisoComponent> { CrearRolRecepcionista(), CrearRolMozo() }
                }
            };

            return listaUsuarios;
        }

        private static Rol CrearRolRecepcionista()
        {
            return PermisosSistema.CrearRolRecepcionista();
        }

        private static Rol CrearRolMozo()
        {
            return PermisosSistema.CrearRolMozo();
        }

        private static Rol CrearRolCocinero()
        {
            return PermisosSistema.CrearRolCocinero();
        }

        private static Rol CrearRolAdministrador()
        {
            return PermisosSistema.CrearRolAdministrador();
        }
    }
}
