using System.Collections.Generic;
using System.IO;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class PermisoSimpleMPP
    {
        private readonly XmlManager<PermisoSimpleBE> _repository;

        public PermisoSimpleMPP()
        {
            _repository = new XmlManager<PermisoSimpleBE>();
        }

        public List<PermisoSimpleBE> ObtenerTodos()
        {
            var permisosActuales = _repository.ObtenerTodos();
            var permisosLegacy = ObtenerLegacy();

            if (!permisosLegacy.Any())
                return permisosActuales;

            var huboCambios = false;
            foreach (var permisoLegacy in permisosLegacy)
            {
                if (permisosActuales.Any(p => p.Id == permisoLegacy.Id
                    || string.Equals(p.Nombre, permisoLegacy.Nombre, System.StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                permisosActuales.Add(permisoLegacy);
                huboCambios = true;
            }

            if (huboCambios || !permisosActuales.Any())
                _repository.GuardarTodos(permisosActuales);

            return permisosActuales;
        }

        public PermisoSimpleBE ObtenerPorId(int id)
        {
            return ObtenerTodos().FirstOrDefault(p => p.Id == id);
        }

        public void Crear(PermisoSimpleBE permiso)
        {
            _repository.Alta(permiso);
        }

        public void Actualizar(PermisoSimpleBE permiso)
        {
            _repository.Modificacion(permiso);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }

        private List<PermisoSimpleBE> ObtenerLegacy()
        {
            var archivoLegacy = Path.Combine(DirectoryManager.ObtenerDirRepositorio(), "PermisoSimple.xml");
            if (!File.Exists(archivoLegacy))
                return new List<PermisoSimpleBE>();

            return _repository.ObtenerDesdeArchivo(archivoLegacy);
        }
    }
}
