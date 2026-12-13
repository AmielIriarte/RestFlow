using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlRecetas
    {
        private readonly RecetaBLL _recetaBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly UsuarioBE _usuario;

        public CtrlRecetas()
        {
            _usuario = CtrlSesionUsuario.UsuarioActual;
            _recetaBLL = new RecetaBLL();
            _insumoBLL = new InsumoBLL();
            _itemMenuBLL = new ItemMenuBLL();
        }

        /// <summary>
        /// Construye un resumen de la receta, mostrando la cantidad, unidad de medida y nombre de cada insumo
        /// </summary>
        /// <param name="receta"></param>
        /// <returns></returns>
        public string ConstruirResumen(RecetaBE receta)
        {
            if (receta?.Detalles == null || receta.Detalles.Count == 0)
            {
                return "Sin insumos";
            }

            return string.Join(", ", receta.Detalles.Select(d =>
                $"{d.Cantidad} {d.Insumo?.UnidadMedida} {d.Insumo?.Nombre}".Trim()));
        }

        public List<RecetaBE> ObtenerRecetas()
        {
            return _recetaBLL.ObtenerTodas();
        }

        public List<InsumoBE> ObtenerInsumos()
        {
            List<InsumoBE> insumos = _insumoBLL.ObtenerTodos();
            if (!insumos.Any())
            {
                insumos.Add(new InsumoBE { Id = 0, Nombre = "Sin insumos cargados" });
            }
            return insumos;

        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            List<ItemMenuBE> itemsMenu = _itemMenuBLL.ObtenerTodos();
            if (!itemsMenu.Any())
            {
                itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados" });
            }
            return itemsMenu;
        }

        public void CrearReceta(RecetaBE receta)
        {
            _recetaBLL.CrearReceta(receta, _usuario.Id);
        }

        public void ActualizarReceta(RecetaBE receta)
        {
            _recetaBLL.ActualizarReceta(receta, _usuario.Id);
        }

        public void EliminarReceta(int recetaId)
        {
            _recetaBLL.EliminarReceta(recetaId, _usuario.Id);
        }

        public RecetaBE ConstruirRecetaDesdeCampos(object selectedItemMenu, List<DetalleRecetaBE> detalleActual)
        {
            if (selectedItemMenu is not ItemMenuBE item || item.Id == 0)
            {
                throw new InvalidOperationException("Seleccione un item del menu.");
            }

            if (detalleActual.Count == 0)
            {
                throw new InvalidOperationException("Agregue al menos un insumo.");
            }

            return new RecetaBE
            {
                ItemMenu = item,
                NombreItem = item.Nombre,
                Detalles = detalleActual.Select((d, index) => new DetalleRecetaBE {
                    Id = index + 1,
                    Insumo = d.Insumo,
                    Cantidad = d.Cantidad
                }).ToList()
            };
        }

        public void ReordenarDetalle(List<DetalleRecetaBE> detalleActual)
        {
            for (int i = 0; i < detalleActual.Count; i++)
            {
                detalleActual[i].Id = i + 1;
            }
        }
    }
}
