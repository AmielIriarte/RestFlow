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

        /// <summary>
        /// Determina si un descuento es vigente en una fecha determinada.
        /// </summary>
        /// <param name="descuento"></param>
        /// <param name="fecha"></param>
        /// <returns></returns>
        public static bool EsDescuentoVigente(DescuentoBE descuento, DateTime fecha)
        {
            return descuento != null && descuento.Condicion && descuento.Valor > 0
                && (!descuento.FechaDesde.HasValue || descuento.FechaDesde.Value.Date <= fecha.Date)
                && (!descuento.FechaHasta.HasValue || descuento.FechaHasta.Value.Date >= fecha.Date);
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _itemMenuMPP.ObtenerTodos();
        }

        public void CrearItem(ItemMenuBE item)
        {
            ValidarItem(item);
            ValidarNombreDuplicado(item);

            _itemMenuMPP.Crear(item);
        }

        public void ActualizarItem(ItemMenuBE item)
        {
            ValidarItem(item);
            ValidarNombreDuplicado(item);

            _itemMenuMPP.Actualizar(item);
        }

        public void EliminarItem(int itemId)
        {
            var item = _itemMenuMPP.ObtenerPorId(itemId);
            if (item == null)
                throw new InvalidOperationException("Item no encontrado.");

            _itemMenuMPP.Eliminar(itemId);
        }

        /// <summary>
        /// Valida los datos de un item de menu antes de ser creado o actualizado
        /// </summary>
        /// <param name="item"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void ValidarItem(ItemMenuBE item)
        {
            if (item == null) throw new InvalidOperationException("Item invalido.");

            if (string.IsNullOrWhiteSpace(item.Nombre))
            {
                throw new InvalidOperationException("El nombre del item es requerido.");
            }

            if (string.IsNullOrWhiteSpace(item.Categoria))
            {
                throw new InvalidOperationException("La categoria del item es requerido.");
            }

            if (item.Precio <= 0)
            {
                throw new InvalidOperationException("El precio debe ser mayor a 0.");
            }

            if (item.TiempoPreparacion <= 0)
            {
                throw new InvalidOperationException("El tiempo de preparacion debe ser mayor a 0.");            
            }

            if (item.Descuento != null && (item.Descuento.Valor < 0 || item.Descuento.Valor > 100))
            {
                throw new InvalidOperationException("El descuento debe estar entre 0 y 100 por ciento.");

            }

            if (item.Descuento != null && item.Descuento.Valor == 0)
            {
                item.Descuento.Condicion = false;
            }
        }

        private void ValidarNombreDuplicado(ItemMenuBE item)
        {   // Se considera duplicado si hay otro item con el mismo nombre (distinto Id)
            var existente = _itemMenuMPP.ObtenerTodos().FirstOrDefault(
                i => string.Equals(i.Nombre, item.Nombre, StringComparison.OrdinalIgnoreCase) 
                && i.Id != item.Id);

            if (existente != null)
                throw new InvalidOperationException("Ya existe un item con ese nombre.");
        }
    }
}
