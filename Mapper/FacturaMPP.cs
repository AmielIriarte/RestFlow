using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class FacturaMPP
    {
        private readonly XmlRepository<FacturaBE> _repository;

        public FacturaMPP()
        {
            _repository = new XmlRepository<FacturaBE>();
        }

        public void Crear(FacturaBE factura)
        {
            _repository.Add(factura);
        }

        public FacturaBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public List<FacturaBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public void Actualizar(FacturaBE factura)
        {
            _repository.Update(factura);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
    }
}
