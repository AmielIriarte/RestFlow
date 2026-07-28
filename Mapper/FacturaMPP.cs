using System;
using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class FacturaMPP
    {
        private readonly IXmlRepoService<FacturaBE> _repo;

        public FacturaMPP()
        {
            _repo = new XmlRepoService<FacturaBE>();
        }

        public void Crear(FacturaBE factura)
        {
            _repo.Alta(factura);
        }

        public FacturaBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<FacturaBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Actualizar(FacturaBE factura)
        {
            _repo.Modificacion(factura);
        }
    }
}
