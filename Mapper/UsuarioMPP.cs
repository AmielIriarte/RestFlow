using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class UsuarioMPP
    {
        private readonly IXmlRepoService<UsuarioBE> _repo = new XmlRepoService<UsuarioBE>();

        public List<UsuarioBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Crear(UsuarioBE usuario)
        {
            _repo.Alta(usuario);
        }

        public void Actualizar(UsuarioBE usuario)
        {
            _repo.Modificacion(usuario);
        }

        // Al principio se usaba la baja lógica, pero luego se cambió a la desactivación de los usuarios
        //public void Eliminar(int id) => _repo.Baja(id);

        public UsuarioBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }
    }
}
