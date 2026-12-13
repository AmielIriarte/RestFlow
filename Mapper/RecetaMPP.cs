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

        public void Actualizar(RecetaBE receta)
        {
            _repo.Modificar(receta);
        }

        public void Eliminar(int id)
        {
            RecetaBE receta = _repo.ObtenerPorId(id);
            if (receta != null)
            {
                receta.Activo = false;
                _repo.Modificar(receta);
            }
        }
        public List<RecetaBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }
    }
}
