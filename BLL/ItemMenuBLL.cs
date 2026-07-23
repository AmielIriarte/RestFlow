using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class ItemMenuBLL
    {
        private readonly ItemMenuMPP _itemMenuMPP;

        public ItemMenuBLL()
        {
            _itemMenuMPP = new ItemMenuMPP();
        }

        public static bool EsDescuentoVigente(DescuentoBE descuento, DateTime fecha)
        {
            return descuento != null
                && descuento.Condicion
                && descuento.Valor > 0
                && (!descuento.FechaDesde.HasValue || descuento.FechaDesde.Value.Date <= fecha.Date)
                && (!descuento.FechaHasta.HasValue || descuento.FechaHasta.Value.Date >= fecha.Date);
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _itemMenuMPP.ObtenerTodos();
        }

        public ItemMenuBE ObtenerPorId(int itemId)
        {
            return _itemMenuMPP.ObtenerPorId(itemId);
        }

        public void CrearItem(ItemMenuBE item, int usuarioId)
        {
            ValidarItem(item);
            ValidarNombreDuplicado(item);

            _itemMenuMPP.Crear(item);
        }

        public void ActualizarItem(ItemMenuBE item, int usuarioId)
        {
            ValidarItem(item);
            ValidarNombreDuplicado(item);

            _itemMenuMPP.Actualizar(item);
        }

        public void EliminarItem(int itemId, int usuarioId)
        {
            var item = _itemMenuMPP.ObtenerPorId(itemId);
            if (item == null)
                throw new InvalidOperationException("Item no encontrado.");

            _itemMenuMPP.Eliminar(itemId);
        }

        private static void ValidarItem(ItemMenuBE item)
        {
            if (item == null)
                throw new InvalidOperationException("Item invalido.");

            if (string.IsNullOrWhiteSpace(item.Nombre))
                throw new InvalidOperationException("El nombre del item es requerido.");

            if (string.IsNullOrWhiteSpace(item.Tipo))
                throw new InvalidOperationException("El tipo/categoria del item es requerido.");

            if (item.Precio <= 0)
                throw new InvalidOperationException("El precio debe ser mayor a 0.");

            if (item.TiempoPreparacion <= 0)
                throw new InvalidOperationException("El tiempo de preparacion debe ser mayor a 0.");

            if (item.Descuento != null && (item.Descuento.Valor < 0 || item.Descuento.Valor > 100))
                throw new InvalidOperationException("El descuento debe estar entre 0 y 100 por ciento.");

            if (item.Descuento != null && item.Descuento.Valor == 0)
                item.Descuento.Condicion = false;
        }

        private void ValidarNombreDuplicado(ItemMenuBE item)
        {
            var existente = _itemMenuMPP.ObtenerTodos()
                .FirstOrDefault(i => string.Equals(i.Nombre, item.Nombre, StringComparison.OrdinalIgnoreCase)
                    && i.Id != item.Id);

            if (existente != null)
                throw new InvalidOperationException("Ya existe un item con ese nombre.");
        }
    }
}
