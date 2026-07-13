using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class RecetaMPP
    {
        private readonly XmlManager<RecetaBE> _repository;

        public RecetaMPP()
        {
            _repository = new XmlManager<RecetaBE>();
        }

        public void Crear(RecetaBE receta)
        {
            _repository.Alta(receta);
        }

        public RecetaBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public RecetaBE ObtenerPorNombreItem(string nombreItem)
        {
            return _repository.ObtenerTodos()
                .FirstOrDefault(r => string.Equals(r.NombreItem, nombreItem, StringComparison.OrdinalIgnoreCase));
        }

        public List<RecetaBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public void Actualizar(RecetaBE receta)
        {
            _repository.Modificacion(receta);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
