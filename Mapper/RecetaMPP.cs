using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class RecetaMPP
    {
        private readonly IXmlRepoService<RecetaBE> _repo;

        public RecetaMPP()
        {
            _repo = new XmlRepoService<RecetaBE>();
        }

        public void Crear(RecetaBE receta)
        {
            _repo.Alta(receta);
        }

        public RecetaBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public RecetaBE ObtenerPorNombreItem(string nombreItem)
        {
            return _repo.ObtenerTodos()
                .FirstOrDefault(r => string.Equals(r.NombreItem, nombreItem, StringComparison.OrdinalIgnoreCase));
        }

        public List<RecetaBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Actualizar(RecetaBE receta)
        {
            _repo.Modificacion(receta);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
