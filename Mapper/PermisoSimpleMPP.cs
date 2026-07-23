using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class PermisoSimpleMPP
    {
        private readonly XmlManager<PermisoSimple> _repository;

        public PermisoSimpleMPP()
        {
            _repository = new XmlManager<PermisoSimple>();
        }

        public List<PermisoSimple> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public PermisoSimple ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Crear(PermisoSimple permiso)
        {
            _repository.Alta(permiso);
        }

        public void Actualizar(PermisoSimple permiso)
        {
            _repository.Modificacion(permiso);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
