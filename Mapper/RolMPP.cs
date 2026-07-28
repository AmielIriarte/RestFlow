using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class RolMPP
    {
        private readonly IXmlRepoService<RolBE> _repo;

        public RolMPP()
        {
            _repo = new XmlRepoService<RolBE>();
        }

        public List<RolBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public RolBE ObtenerPorId(int id)
        {
            return ObtenerTodos().FirstOrDefault(r => r.Id == id);
        }

        public void Crear(RolBE rol)
        {
            _repo.Alta(rol);
        }

        public void Actualizar(RolBE rol)
        {
            _repo.Modificacion(rol);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
