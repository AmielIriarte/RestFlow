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


        public RolBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public void Crear(RolBE rol)
        {
            _repo.Alta(rol);
        }

        public void Actualizar(RolBE rol)
        {
            _repo.Modificar(rol);
        }

        public void Eliminar(int id)
        {
            RolBE rol = _repo.ObtenerPorId(id);
            if (rol != null && rol.Activo)
            {
                rol.Activo = false;
                _repo.Modificar(rol);
            }
        }

        public List<RolBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public List<RolBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }

        public void GuardarTodos(List<RolBE> roles)
        {
            _repo.GuardarTodos(roles);
        }
    }
}
