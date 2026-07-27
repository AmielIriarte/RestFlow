using System.Collections.Generic;
using System.IO;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class RolMPP
    {
        private readonly XmlManager<RolBE> _repository;

        public RolMPP()
        {
            _repository = new XmlManager<RolBE>();
        }

        public List<RolBE> ObtenerTodos()
        {
            var rolesActuales = _repository.ObtenerTodos();
            var rolesLegacy = ObtenerLegacy();

            if (!rolesLegacy.Any())
                return rolesActuales;

            var huboCambios = false;
            foreach (var rolLegacy in rolesLegacy)
            {
                if (rolesActuales.Any(r => r.Id == rolLegacy.Id
                    || string.Equals(r.Nombre, rolLegacy.Nombre, System.StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                rolesActuales.Add(rolLegacy);
                huboCambios = true;
            }

            if (huboCambios || !rolesActuales.Any())
                _repository.GuardarTodos(rolesActuales);

            return rolesActuales;
        }

        public RolBE ObtenerPorId(int id)
        {
            return ObtenerTodos().FirstOrDefault(r => r.Id == id);
        }

        public void Crear(RolBE rol)
        {
            _repository.Alta(rol);
        }

        public void Actualizar(RolBE rol)
        {
            _repository.Modificacion(rol);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }

        private List<RolBE> ObtenerLegacy()
        {
            var archivoLegacy = Path.Combine(DirectoryManager.ObtenerDirRepositorio(), "Rol.xml");
            if (!File.Exists(archivoLegacy))
                return new List<RolBE>();

            return _repository.ObtenerDesdeArchivo(archivoLegacy);
        }
    }
}
