using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class InsumoMPP
    {
        private readonly IXmlRepoService<InsumoBE> _repo;

        public InsumoMPP()
        {
            _repo = new XmlRepoService<InsumoBE>();
        }

        public void Crear(InsumoBE insumo)
        {
            _repo.Alta(insumo);
        }

        public InsumoBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Actualizar(InsumoBE insumo)
        {
            _repo.Modificacion(insumo);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
