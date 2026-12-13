using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class PermisoSimpleMPP
    {
        private readonly IXmlRepoService<PermisoSimpleBE> _repo;

        public PermisoSimpleMPP()
        {
            _repo = new XmlRepoService<PermisoSimpleBE>();
        }

        public List<PermisoSimpleBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public PermisoSimpleBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public void GuardarTodos(List<PermisoSimpleBE> permisos)
        {
            _repo.GuardarTodos(permisos);
        }
    }
}
