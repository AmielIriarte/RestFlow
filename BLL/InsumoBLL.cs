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
            var insumos = _insumoMPP.ObtenerTodos();
            foreach (var insumo in insumos)
            {   // Actualizo el estado de cada insumo antes de devolver la lista
                insumo.Estado = DeterminarEstado(insumo);
            }
            return insumos;
        }

        public void ActualizarInsumo(InsumoBE insumo)
        {
            if (insumo == null)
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

        public void AgregarStock(int insumoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser positiva.");
            }

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null)
            {
                throw new InvalidOperationException("Insumo no encontrado.");
            }

            insumo.StockActual += cantidad;
            _insumoMPP.Actualizar(insumo);
        }

        public void ReducirStock(int insumoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser positiva.");
            }

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null)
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
