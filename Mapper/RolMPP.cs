using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class RolMPP
    {
        private readonly XmlManager<Rol> _repository;

        public RolMPP()
        {
            _repository = new XmlManager<Rol>();
        }

        public List<Rol> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public Rol ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Crear(Rol rol)
        {
            _repository.Alta(rol);
        }

        public void Actualizar(Rol rol)
        {
            _repository.Modificacion(rol);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
