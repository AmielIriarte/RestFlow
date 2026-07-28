using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class PedidoMPP
    {
        private readonly IXmlRepoService<PedidoBE> _repo;

        public PedidoMPP()
        {
            _repo = new XmlRepoService<PedidoBE>();
        }

        public void Crear(PedidoBE pedido)
        {
            _repo.Alta(pedido);
        }

        public PedidoBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Actualizar(PedidoBE pedido)
        {
            _repo.Modificacion(pedido);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
