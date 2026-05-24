using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class InsumoMPP
    {
        private readonly XmlRepository<InsumoBE> _repository;

        public InsumoMPP()
        {
            _repository = new XmlRepository<InsumoBE>();
        }

        public void Crear(InsumoBE insumo)
        {
            _repository.Add(insumo);
        }

        public InsumoBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public void Actualizar(InsumoBE insumo)
        {
            _repository.Update(insumo);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
    }
}
