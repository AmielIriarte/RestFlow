using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class RecetaMPP
    {
        private readonly XmlRepository<RecetaBE> _repository;

        public RecetaMPP()
        {
            _repository = new XmlRepository<RecetaBE>();
        }

        public void Crear(RecetaBE receta)
        {
            _repository.Add(receta);
        }

        public RecetaBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public RecetaBE ObtenerPorNombreItem(string nombreItem)
        {
            return _repository.GetAll()
                .FirstOrDefault(r => string.Equals(r.NombreItem, nombreItem, StringComparison.OrdinalIgnoreCase));
        }

        public List<RecetaBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public void Actualizar(RecetaBE receta)
        {
            _repository.Update(receta);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
    }
}
