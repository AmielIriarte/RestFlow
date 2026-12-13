using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class RecetaBLL
    {
        private readonly RecetaMPP _recetaMPP;

        public RecetaBLL()
        {
            _recetaMPP = new RecetaMPP();
        }

        public List<RecetaBE> ObtenerTodas()
        {
            return _recetaMPP.ObtenerActivos();
        }

        public RecetaBE ObtenerPorItem(ItemMenuBE item)
        {
            if (item == null || !item.Activo)
            {
                return null;
            }

            var recetas = _recetaMPP.ObtenerActivos();
            // Primero intenta encontrar una receta que coincida por Id del item, si no encuentra, busca por nombre del item
            return recetas.FirstOrDefault(r => r.ItemMenu?.Id > 0 && r.ItemMenu.Id == item.Id)
                ?? recetas.FirstOrDefault(r => CoincideItem(r.NombreItem, item.Nombre));
        }

        private static bool CoincideItem(string recetaItem, string pedidoItem)
        {
            if (string.IsNullOrWhiteSpace(recetaItem) || string.IsNullOrWhiteSpace(pedidoItem))
            {
                return false;
            }

            // Si los nombres son iguales (ignorando mayúsculas/minúsculas), se considera una coincidencia
            if (string.Equals(recetaItem, pedidoItem, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            // Si el nombre del item de la receta está contenido en el nombre del item del pedido
            // (ignorando mayúsculas/minúsculas), se considera una coincidencia
            return pedidoItem.IndexOf(recetaItem, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public void CrearReceta(RecetaBE receta, int usuarioId)
        {
            ValidarReceta(receta);
            ValidarNombreDuplicado(receta);
            NormalizarDetalle(receta);
            receta.Activo = true;
            _recetaMPP.Crear(receta);
        }

        public void ActualizarReceta(RecetaBE receta, int usuarioId)
        {
            ValidarReceta(receta);
            ValidarNombreDuplicado(receta);
            NormalizarDetalle(receta);

            receta.Activo = true;
            _recetaMPP.Actualizar(receta);
        }

        public void EliminarReceta(int recetaId, int usuarioId)
        {
            _recetaMPP.Eliminar(recetaId);
        }

        private static void ValidarReceta(RecetaBE receta)
        {
            if (receta == null)
            {
                throw new InvalidOperationException("Receta invalida.");
            }

            if (receta.ItemMenu != null && !string.IsNullOrWhiteSpace(receta.ItemMenu.Nombre))
            {
                receta.NombreItem = receta.ItemMenu.Nombre;
            }

            if (string.IsNullOrWhiteSpace(receta.NombreItem))
            {
                throw new InvalidOperationException("La receta debe indicar el item del menu.");
            }

            if (receta.Detalles == null || receta.Detalles.Count == 0)
            {
                throw new InvalidOperationException("La receta debe tener al menos un insumo.");
            }

            if (receta.Detalles.Any(d => d.Insumo == null || d.Insumo.Id <= 0 || d.Cantidad <= 0))
            {
                throw new InvalidOperationException("Cada insumo de la receta debe tener cantidad positiva.");
            }
        }

        private void ValidarNombreDuplicado(RecetaBE receta)
        {
            var duplicada = _recetaMPP.ObtenerActivos().FirstOrDefault(
                r => r.Id != receta.Id && ((receta.ItemMenu?.Id > 0 && r.ItemMenu?.Id == receta.ItemMenu.Id)
                || string.Equals(r.NombreItem, receta.NombreItem, StringComparison.OrdinalIgnoreCase)));

            if (duplicada != null)
            {
                throw new InvalidOperationException("Ya existe una receta para ese item.");
            }
        }

        /// <summary>
        /// Normaliza los detalles de la receta, agrupando por insumo y sumando las cantidades
        /// </summary>
        /// <param name="receta"></param>
        private static void NormalizarDetalle(RecetaBE receta)
        {
            var detalles = receta.Detalles.GroupBy(
                d => d.Insumo.Id).Select(
                (grupo, index) => new DetalleRecetaBE {
                    Id = index + 1,
                    Insumo = grupo.First().Insumo,
                    Cantidad = grupo.Sum(d => d.Cantidad)
                }).ToList();

            receta.Detalles = detalles;
        }
    }
}
