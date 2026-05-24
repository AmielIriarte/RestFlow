using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    public class PedidoMPP
    {
        private readonly XmlRepository<PedidoBE> _repository;

        public PedidoMPP()
        {
            _repository = new XmlRepository<PedidoBE>();
        }

        public void Crear(PedidoBE pedido)
        {
            _repository.Add(pedido);
        }

        public PedidoBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public void Actualizar(PedidoBE pedido)
        {
            _repository.Update(pedido);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
    }
}
