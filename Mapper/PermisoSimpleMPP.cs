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
            return ObtenerTodos().FirstOrDefault(p => p.Id == id);
        }

        public void Crear(PermisoSimpleBE permiso)
        {
            _repo.Alta(permiso);
        }

        public void Actualizar(PermisoSimpleBE permiso)
        {
            _repo.Modificacion(permiso);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
