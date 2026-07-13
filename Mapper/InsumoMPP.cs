using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class InsumoMPP
    {
        private readonly XmlManager<InsumoBE> _repository;

        public InsumoMPP()
        {
            _repository = new XmlManager<InsumoBE>();
        }

        public void Crear(InsumoBE insumo)
        {
            _repository.Alta(insumo);
        }

        public InsumoBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public void Actualizar(InsumoBE insumo)
        {
            _repository.Modificacion(insumo);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
