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
            return _insumoBLL.ObtenerTodos();
        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            return _itemMenuBLL.ObtenerTodos();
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
    }
}
