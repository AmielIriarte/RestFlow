using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class PedidoMPP
    {
        private readonly XmlManager<PedidoBE> _repository;

        public PedidoMPP()
        {
            _repository = new XmlManager<PedidoBE>();
        }

        public void Crear(PedidoBE pedido)
        {
            _repository.Alta(pedido);
        }

        public PedidoBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public void Actualizar(PedidoBE pedido)
        {
            _repository.Modificacion(pedido);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
