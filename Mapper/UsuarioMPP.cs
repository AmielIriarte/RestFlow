using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class UsuarioMPP
    {
        private readonly XmlRepository<UsuarioBE> _repo = new XmlRepository<UsuarioBE>();

        public List<UsuarioBE> ObtenerTodos() => _repo.GetAll();

        public void Guardar(UsuarioBE usuario) => _repo.Add(usuario);

        public void Crear(UsuarioBE usuario) => _repo.Add(usuario);

        public void Actualizar(UsuarioBE usuario) => _repo.Update(usuario);

        public void Eliminar(int id) => _repo.Delete(id);

        public UsuarioBE ObtenerPorId(int id) => _repo.GetById(id);

        public UsuarioBE BuscarPorNombreYClave(string nombre, string clave)
            => ObtenerTodos().Find(u => u.Nombre == nombre && u.ValidarClave(clave));
    }
}
