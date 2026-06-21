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
        private readonly BitacoraBLL _bitacoraBLL;

        public InsumoBLL()
        {
            _insumoMPP = new InsumoMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public void CrearInsumo(InsumoBE insumo, int usuarioId)
        {
            if (string.IsNullOrWhiteSpace(insumo.Nombre))
                throw new InvalidOperationException("El nombre del insumo es requerido.");

            if (insumo.StockActual < 0)
                throw new InvalidOperationException("La cantidad no puede ser negativa.");

            _insumoMPP.Crear(insumo);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Insumo", $"{insumo.Nombre} - Stock: {insumo.StockActual}");
        }

        public InsumoBE ObtenerPorId(int insumoId)
        {
            return _insumoMPP.ObtenerPorId(insumoId);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _insumoMPP.ObtenerTodos();
        }

        public void ActualizarInsumo(InsumoBE insumo, int usuarioId)
        {
            if (insumo == null)
                throw new InvalidOperationException("Insumo inválido.");

            if (string.IsNullOrWhiteSpace(insumo.Nombre))
                throw new InvalidOperationException("El nombre del insumo es requerido.");

            if (insumo.PrecioUnitario <= 0)
                throw new InvalidOperationException("El precio debe ser mayor a 0.");

            _insumoMPP.Actualizar(insumo);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Insumo", insumo.Nombre);
        }

        public void EliminarInsumo(int insumoId, int usuarioId)
        {
            _insumoMPP.Eliminar(insumoId);
            _bitacoraBLL.RegistrarBaja(usuarioId, "Insumo", $"Id {insumoId}");
        }

        public List<InsumoBE> ObtenerBajoStock(int minimo = 10)
        {
            return _insumoMPP.ObtenerTodos()
                .Where(i => i.StockActual <= minimo)
                .ToList();
        }

        public void AgregarStock(int insumoId, int cantidad, int usuarioId)
        {
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser positiva.");

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null)
                throw new InvalidOperationException("Insumo no encontrado.");

            insumo.StockActual += cantidad;
            _insumoMPP.Actualizar(insumo);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Stock", $"+{cantidad} unidades de {insumo.Nombre}");
        }

        public void ReducirStock(int insumoId, int cantidad, int usuarioId)
        {
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser positiva.");

            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null)
                throw new InvalidOperationException("Insumo no encontrado.");

            if (insumo.StockActual < cantidad)
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {insumo.StockActual}");

            insumo.StockActual -= cantidad;
            _insumoMPP.Actualizar(insumo);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Stock", $"-{cantidad} unidades de {insumo.Nombre}");
        }

        public void ActualizarPrecio(int insumoId, decimal nuevoPrecio, int usuarioId)
        {
            var insumo = _insumoMPP.ObtenerPorId(insumoId);
            if (insumo == null)
                throw new InvalidOperationException("Insumo no encontrado.");

            var precioAnterior = insumo.PrecioUnitario;
            insumo.PrecioUnitario = (float)nuevoPrecio;
            _insumoMPP.Actualizar(insumo);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Precio", $"{insumo.Nombre}: ${precioAnterior} ? ${nuevoPrecio}");
        }
    }
}
