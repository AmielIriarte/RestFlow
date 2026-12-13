using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlClientes
    {
        private readonly ClienteBLL _clienteBLL;

        public CtrlClientes()
        {
            _clienteBLL = new ClienteBLL();
        }

        public List<ClienteBE> ObtenerTodos()
        {
            return _clienteBLL.ObtenerTodos();
        }

        /// <summary>
        /// Filtra la lista de clientes para mostrar solo los campos necesarios en la vista
        /// </summary>
        /// <param name="clientes"></param>
        /// <returns></returns>
        public object FiltrarListaParaVista(List<ClienteBE> clientes)
        {
            List<object> listaFiltrada = new List<object>();
            foreach (ClienteBE cliente in clientes)
            {
                listaFiltrada.Add(new
                {
                    cliente.Id,
                    cliente.Nombre,
                    cliente.Telefono,
                    cliente.Email,
                    FechaNacimiento = cliente.FechaNacimiento.ToString("dd/MM/yyyy"),
                });
            }
            return listaFiltrada;
        }

        public void Crear(ClienteBE cliente)
        {
            _clienteBLL.Crear(cliente);
        }

        public void Actualizar(ClienteBE cliente)
        {
            if (cliente == null)
            {
                throw new Exception("Seleccione un cliente para modificar.");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                throw new Exception("Nombre requerido.");
            }

            _clienteBLL.Actualizar(cliente);
        }

        public void Eliminar(ClienteBE cliente)
        {
            _clienteBLL.Eliminar(cliente.Id);
        }

        /// <summary>
        /// Filtra el historial del cliente para mostrar solo los campos necesarios en la vista
        /// </summary>
        /// <param name="historial"></param>
        /// <returns></returns>
        public List<object> ObtenerHistorialVista(ClienteBE.HistorialClienteBE historial)
        {
            if (historial == null)
            {  // Si el historial es nulo, crea un historial vacío para evitar errores
                historial = new ClienteBE.HistorialClienteBE();
            }
            return new List<object>
            {
                new { Dato = "Preferencias", Valor = ObtenerTextoHistorial(historial.Preferencias) },
                new { Dato = "Comentarios", Valor = ObtenerTextoHistorial(historial.Comentarios) },
                new { Dato = "Visitas", Valor = historial.FrecuenciaVisitas.ToString() },
                new { Dato = "Reservas registradas", Valor = historial.ReservasRegistradas.ToString() },
                new { Dato = "Reservas canceladas", Valor = historial.ReservasCanceladas.ToString() },
                new { Dato = "Pedidos realizados", Valor = historial.PedidosRealizados.ToString() },
                new { Dato = "Facturas emitidas", Valor = historial.FacturasEmitidas.ToString() },
                new { Dato = "Mesa favorita", Valor = ObtenerTextoHistorial(historial.MesaFavorita) },
                new { Dato = "Plato más consumido", Valor = ObtenerTextoHistorial(historial.PlatoMasConsumido) },
                new
                {
                    Dato = "Última visita",
                    Valor = historial.UltimaVisita.HasValue
                        ? historial.UltimaVisita.Value.ToString("dd/MM/yyyy HH:mm")
                        : "Sin visitas"
                }
            };
        }

        private string ObtenerTextoHistorial(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? "-" : valor.Trim();
        }
    }
}
