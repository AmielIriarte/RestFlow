using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlFacturas
    {
        private readonly FacturaBLL _facturaBLL = new FacturaBLL();
        private readonly ClienteBLL _clienteBLL = new ClienteBLL();
        private readonly UsuarioBE _usuarioLogueado;
        // Defino variables temporales para no estar llamando al repositorio cada vez
        private List<ClienteBE> _clientesTemp;
        private List<PedidoFacturaOpcionDTO> _pedidosFacturablesTemp;
        private List<FacturaBE> _facturasActivasTemp;

        public CtrlFacturas()
        {
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
            _pedidosFacturablesTemp = null;
            _facturasActivasTemp = null;
        }

        public void GenerarFactura(FacturaBE factura)
        {
            _facturaBLL.GenerarFactura(factura, _usuarioLogueado);
            // Libero las variables temporales para recargar los datos
            _pedidosFacturablesTemp = null;
            _facturasActivasTemp = null;
        }

        /// <summary>
        /// Calculo el subtotal de un item, validando los campos, y devolviendo el precio y cantidad convertidos a valores numéricos
        /// </summary>
        /// <param name="descripcion"></param>
        /// <param name="precio"></param>
        /// <param name="cantidad"></param>
        /// <param name="_precio"></param>
        /// <param name="_cantidad"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public decimal CalcularSubtotalItem(string descripcion, string precio, string cantidad, out decimal _precio, out int _cantidad)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new ArgumentException("Descripcion requerida.");
            }

            if (!decimal.TryParse(precio, out _precio) || _precio <= 0)
            {
                throw new ArgumentException("Precio invalido.");
            }

            if (!int.TryParse(cantidad, out _cantidad) || _cantidad <= 0)
            {
                throw new ArgumentException("Cantidad invalida.");
            }

            return _precio * _cantidad;
        }

        public void GenerarPdf(int facturaId, string ruta)
        {
            // Genero la factura PDF
            _facturaBLL.GenerarPdfFactura(facturaId, ruta);
        }

        public List<ClienteBE> ObtenerClientes()
        {
            if (_clientesTemp == null)
            {
                _clientesTemp = _clienteBLL.ObtenerTodos();
                if (_clientesTemp.Count == 0)
                {
                    _clientesTemp.Add(new ClienteBE() { Nombre = "Sin Clientes disponibles" });
                }
            }

            return _clientesTemp;
        }

        public List<PedidoFacturaOpcionDTO> ObtenerPedidosFacturables()
        {   // Obtengo todos los pedidos facturables y devuelvo la lista para cargar en el combobox
            if (_pedidosFacturablesTemp == null)
            {
                List<PedidoFacturaOpcionDTO> opciones = new List<PedidoFacturaOpcionDTO>
                {
                    new PedidoFacturaOpcionDTO(null)
                };

                opciones.AddRange(_facturaBLL.ObtenerPedidosFacturables().Select(
                    p => new PedidoFacturaOpcionDTO(p)));

                _pedidosFacturablesTemp = opciones;
            }

            return _pedidosFacturablesTemp;
        }

        private decimal CalcularDescuentoClienteFrecuente(ClienteBE cliente, decimal montoBase)
        {
            if (_facturasActivasTemp == null)
            {
                _facturasActivasTemp = _facturaBLL.ObtenerActivas();
            }

            return _facturaBLL.CalcularDescuentoClienteFrecuente(cliente, montoBase, _facturasActivasTemp);
        }

        public bool EsDescuentoVigente(DescuentoBE descuento, DateTime fecha)
        {
            return ItemMenuBLL.EsDescuentoVigente(descuento, fecha);
        }

        /// <summary>
        /// Calcula los descuentos aplicables a una factura según el cliente seleccionado, el subtotal y los descuentos promocionales.
        /// Devuelve el resultado de los descuentos aplicados y el total final de la factura
        /// </summary>
        /// <param name="clienteSeleccionado"></param>
        /// <param name="descuentoPorcentaje"></param>
        /// <param name="subtotal"></param>
        /// <param name="descuentoPromociones"></param>
        /// <param name="descuentoClienteFrecuente"></param>
        /// <param name="descuentoManual"></param>
        /// <param name="descuento"></param>
        /// <param name="total"></param>
        public void CalcularDescuentos(
            ClienteBE clienteSeleccionado,
            string descuentoPorcentaje,
            decimal subtotal,
            decimal descuentoPromociones,
            out decimal descuentoClienteFrecuente,
            out decimal descuento,
            out decimal total)
        {
            decimal porcentajeManual = 0;
            if (TryParsePorcentaje(descuentoPorcentaje, out decimal porcentaje) && porcentaje >= 0)
            {
                porcentajeManual = porcentaje;
            }

            decimal montoBaseFrecuente = Math.Max(0, subtotal - descuentoPromociones);
            descuentoClienteFrecuente = CalcularDescuentoClienteFrecuente(clienteSeleccionado, montoBaseFrecuente);

            decimal montoBaseManual = Math.Max(0, montoBaseFrecuente - descuentoClienteFrecuente);
            decimal descuentoManual = montoBaseManual * (porcentajeManual / 100m);

            descuento = descuentoPromociones + descuentoClienteFrecuente + descuentoManual;
            total = subtotal - descuento;
        }
        
        /// <summary>
        /// Intenta pasar un string a porcentaje.
        /// </summary>
        /// <param name="texto"></param>
        /// <param name="porcentaje"></param>
        /// <returns></returns>
        public bool TryParsePorcentaje(string texto, out decimal porcentaje)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out porcentaje)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out porcentaje);
        }
    }
}
