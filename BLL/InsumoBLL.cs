using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class InsumoBLL
    {
        private readonly InsumoMPP _insumoMPP;

        public InsumoBLL()
        {
            _insumoMPP = new InsumoMPP();
        }

        /// <summary>
        /// Crea un nuevo insumo después de validar sus atributos
        /// </summary>
        /// <param name="insumo"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void CrearInsumo(InsumoBE insumo)
        {
            if (string.IsNullOrWhiteSpace(insumo.Nombre))
            {
                throw new InvalidOperationException("El nombre del insumo es requerido.");
            }

            if (insumo.StockActual < 0)
            {
                throw new InvalidOperationException("La cantidad no puede ser negativa.");
            }

            if (string.IsNullOrWhiteSpace(insumo.UnidadMedida))
            {
                throw new InvalidOperationException("La unidad de medida es requerida.");
            }

            if (insumo.PrecioUnitario <= 0)
            {
                throw new InvalidOperationException("El precio debe ser mayor a 0.");
            }
            insumo.Activo = true;
            _insumoMPP.Crear(insumo);
        }

        private static string DeterminarEstado(InsumoBE insumo)
        {
            if (insumo.StockActual == 0)
            {
                return "Sin stock";
            }
            else if (insumo.StockActual < insumo.StockMinimo)
            {
                return "Bajo";
            }
            else if (insumo.StockActual == insumo.StockMinimo)
            {
                return "En límite";
            }
            else
            {
                return "Disponible";
            }
        }

        public List<InsumoBE> ObtenerTodos()
        {
            var insumos = _insumoMPP.ObtenerActivos();
            foreach (var insumo in insumos)
            {   // Actualizo el estado de cada insumo antes de devolver la lista
                insumo.Estado = DeterminarEstado(insumo);
            }
            return insumos;
        }

        public void ActualizarInsumo(InsumoBE insumo)
        {
            if (insumo == null || !insumo.Activo)
            { 
                throw new InvalidOperationException("Insumo inválido.");
            }

            if (string.IsNullOrWhiteSpace(insumo.Nombre))
            {
                throw new InvalidOperationException("El nombre del insumo es requerido.");
            }

            if (insumo.PrecioUnitario <= 0)
            {
                throw new InvalidOperationException("El precio debe ser mayor a 0.");
            }

            _insumoMPP.Actualizar(insumo);
        }

        public void EliminarInsumo(int insumoId)
        {
            _insumoMPP.Eliminar(insumoId);
        }

        /// <summary>
        /// Agrega stock a un insumo existente después de validar la cantidad
        /// </summary>
        /// <param name="insumoId"></param>
        /// <param name="cantidad"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void AgregarStock(int insumoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser positiva.");
            }

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null || !insumo.Activo)
            {
                throw new InvalidOperationException("Insumo no encontrado.");
            }

            insumo.StockActual += cantidad;
            _insumoMPP.Actualizar(insumo);
        }

        /// <summary>
        /// Reduce el stock de un insumo existente después de validar la cantidad y verificar que haya suficiente stock
        /// </summary>
        /// <param name="insumoId"></param>
        /// <param name="cantidad"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void ReducirStock(int insumoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser positiva.");
            }

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null || !insumo.Activo)
            {
                throw new InvalidOperationException("Insumo no encontrado.");
            }

            if (insumo.StockActual < cantidad)
            {
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {insumo.StockActual}");
            }

            insumo.StockActual -= cantidad;
            _insumoMPP.Actualizar(insumo);
        }
    }
}
