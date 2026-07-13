using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class FacturaMPP
    {
        private readonly XmlManager<FacturaBE> _repository;

        public FacturaMPP()
        {
            _repository = new XmlManager<FacturaBE>();
        }

        public void Crear(FacturaBE factura)
        {
            _repository.Alta(factura);
        }

        public FacturaBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public List<FacturaBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public void Actualizar(FacturaBE factura)
        {
            _repository.Modificacion(factura);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
