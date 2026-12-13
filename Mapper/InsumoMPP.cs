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

        public void Actualizar(InsumoBE insumo)
        {
            _repo.Modificar(insumo);
        }

        public void Eliminar(int id)
        {
            var insumo = _repo.ObtenerPorId(id);
            if (insumo != null && insumo.Activo)
            {
                insumo.Activo = false;
                _repo.Modificar(insumo);
            }
        }

        public List<InsumoBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }
    }
}
