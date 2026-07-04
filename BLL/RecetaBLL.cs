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
        private readonly BitacoraBLL _bitacoraBLL;

        public RecetaBLL()
        {
            _recetaMPP = new RecetaMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<RecetaBE> ObtenerTodas()
        {
            return _recetaMPP.ObtenerTodos();
        }

        public RecetaBE ObtenerPorItem(string nombreItem)
        {
            if (string.IsNullOrWhiteSpace(nombreItem))
                return null;

            var recetas = _recetaMPP.ObtenerTodos();
            return recetas.FirstOrDefault(r => CoincideItem(r.NombreItem, nombreItem));
        }

        public RecetaBE ObtenerPorItem(ItemMenuBE item)
        {
            if (item == null)
                return null;

            var recetas = _recetaMPP.ObtenerTodos();
            return recetas.FirstOrDefault(r => r.ItemMenu?.Id > 0 && r.ItemMenu.Id == item.Id)
                ?? recetas.FirstOrDefault(r => CoincideItem(r.NombreItem, item.Nombre));
        }

        public RecetaBE ObtenerPorId(int recetaId)
        {
            return _recetaMPP.ObtenerPorId(recetaId);
        }

        public void CrearReceta(RecetaBE receta, int usuarioId)
        {
            ValidarReceta(receta);
            ValidarNombreDuplicado(receta);
            NormalizarDetalle(receta);

            _recetaMPP.Crear(receta);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Receta", receta.NombreItem);
        }

        public void ActualizarReceta(RecetaBE receta, int usuarioId)
        {
            ValidarReceta(receta);
            ValidarNombreDuplicado(receta);
            NormalizarDetalle(receta);

            _recetaMPP.Actualizar(receta);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Receta", receta.NombreItem);
        }

        public void EliminarReceta(int recetaId, int usuarioId)
        {
            var receta = _recetaMPP.ObtenerPorId(recetaId);
            if (receta == null)
                throw new InvalidOperationException("Receta no encontrada.");

            _recetaMPP.Eliminar(recetaId);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Receta", receta.NombreItem);
        }

        public void GuardarReceta(RecetaBE receta)
        {
            ValidarReceta(receta);
            NormalizarDetalle(receta);

            if (receta.Id == 0)
                _recetaMPP.Crear(receta);
            else
                _recetaMPP.Actualizar(receta);
        }

        private static void ValidarReceta(RecetaBE receta)
        {
            if (receta == null)
                throw new InvalidOperationException("Receta invalida.");

            if (receta.ItemMenu != null && !string.IsNullOrWhiteSpace(receta.ItemMenu.Nombre))
                receta.NombreItem = receta.ItemMenu.Nombre;

            if (string.IsNullOrWhiteSpace(receta.NombreItem))
                throw new InvalidOperationException("La receta debe indicar el item del menu.");

            if (receta.Detalles == null || receta.Detalles.Count == 0)
                throw new InvalidOperationException("La receta debe tener al menos un insumo.");

            if (receta.Detalles.Any(d => d.Insumo == null || d.Insumo.Id <= 0 || d.Cantidad <= 0))
                throw new InvalidOperationException("Cada insumo de la receta debe tener cantidad positiva.");
        }

        private void ValidarNombreDuplicado(RecetaBE receta)
        {
            var existente = _recetaMPP.ObtenerTodos()
                .FirstOrDefault(r =>
                    r.Id != receta.Id
                    && ((receta.ItemMenu?.Id > 0 && r.ItemMenu?.Id == receta.ItemMenu.Id)
                        || string.Equals(r.NombreItem, receta.NombreItem, StringComparison.OrdinalIgnoreCase)));

            if (existente != null)
                throw new InvalidOperationException("Ya existe una receta para ese item.");
        }

        private static void NormalizarDetalle(RecetaBE receta)
        {
            var detalles = receta.Detalles
                .GroupBy(d => d.Insumo.Id)
                .Select((grupo, index) => new DetalleRecetaBE
                {
                    Id = index + 1,
                    Insumo = grupo.First().Insumo,
                    Cantidad = grupo.Sum(d => d.Cantidad)
                })
                .ToList();

            receta.Detalles = detalles;
        }

        private static bool CoincideItem(string recetaItem, string pedidoItem)
        {
            if (string.IsNullOrWhiteSpace(recetaItem) || string.IsNullOrWhiteSpace(pedidoItem))
                return false;

            if (string.Equals(recetaItem, pedidoItem, StringComparison.OrdinalIgnoreCase))
                return true;

            return pedidoItem.IndexOf(recetaItem, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
