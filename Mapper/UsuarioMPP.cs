using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class UsuarioMPP
    {
        private readonly IXmlRepoService<UsuarioBE> _repo = new XmlRepoService<UsuarioBE>();

        public void Crear(UsuarioBE usuario)
        {
            _repo.Alta(usuario);
        }

        public void Actualizar(UsuarioBE usuario)
        {
            _repo.Modificar(usuario);
        }

        public void Desactivar(int id)
        {
            UsuarioBE usuario = _repo.ObtenerPorId(id);
            if (usuario != null && usuario.Activo)
            {
                usuario.Activo = false;
                _repo.Modificar(usuario);
            }
        }

        public UsuarioBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<UsuarioBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(u => u.Activo);
        }

        public List<UsuarioBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }
    }
}
