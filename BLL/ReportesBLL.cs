
using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BLL
{
    public class ReportesBLL
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly PedidoBLL _pedidoBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly OrdenCompraBLL _ordenCompraBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly RecetaBLL _recetaBLL;
        private readonly ItemMenuBLL _itemMenuBLL;

        // Atributos que contendrán la información filtrada para evitar recalcularla en cada filtro de cada reporte
        private List<FacturaBE> _facturasActivasTemp = null;
        private List<PedidoBE> _pedidosTemp = null;
        private List<InsumoBE> _insumosTemp = null;
        private List<OrdenCompraBE> _ordenesTemp = null;
        private List<ReservaBE> _reservasTemp = null;
        private List<RecetaBE> _recetasTemp = null;
        private List<ItemMenuBE> _itemsTemp = null;
        private List<FacturaBE> _facturasFiltradasTemp = null;
        private List<PedidoBE> _pedidosFiltradosTemp = null;
        private List<OrdenCompraBE> _ordenesFiltradasTemp = null;
        private List<ReservaBE> _reservasFiltradasTemp = null;
        private List<DashboardPuntoDTO> _productosVendidosTemp = null;
        private string _ultimaClaveFiltro = string.Empty;

        public ReportesBLL()
        {
            // Instancio los BLL necesarios para obtener los datos de los reportes
            _facturaBLL = new FacturaBLL();
            _pedidoBLL = new PedidoBLL();
            _insumoBLL = new InsumoBLL();
            _ordenCompraBLL = new OrdenCompraBLL();
            _reservaBLL = new ReservaBLL();
            _recetaBLL = new RecetaBLL();
            _itemMenuBLL = new ItemMenuBLL();
        }

        public DashboardResumenDTO ObtenerResumenKPIs(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<FacturaBE> facturas = ObtenerFacturasFiltradas(filtro);
            List<PedidoBE> pedidos = ObtenerPedidosEnRango(filtro);
            List<InsumoBE> insumos = ObtenerInsumosBase();
            List<OrdenCompraBE> ordenes = ObtenerOrdenesEnRango(filtro);

            return new DashboardResumenDTO
            {
                TotalFacturado = facturas.Sum(f => f.Total),
                TotalCobrado = facturas.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                TotalPendiente = facturas.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                CantidadFacturas = facturas.Count,
                FacturasPagadas = facturas.Count(f => _facturaBLL.ObtenerEstadoPago(f) == FacturaBE.EstadoPagada),
                FacturasPendientes = facturas.Count(f => _facturaBLL.CalcularSaldoPendiente(f) > 0),
                PedidosActivos = pedidos.Count(p => !PedidoBLL.EsEntregado(p.Estado) && p.Estado != PedidoBE.EstadoCancelado),
                PedidosCompletados = pedidos.Count(p => PedidoBLL.EsEntregado(p.Estado)),
                StockBajo = insumos.Count(i => i.StockActual <= i.StockMinimo),
                OrdenesPendientes = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoPendiente || o.Estado == OrdenCompraBE.EstadoEnviada),
                OrdenesRecibidas = ordenes.Count(o => o.Estado == OrdenCompraBE.EstadoRecibida)
            };
        }

        public object ObtenerFacturacion(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<FacturaBE> facturas = OrdenarFacturas(ObtenerFacturasFiltradas(filtro), filtro.Orden);

            return facturas.Select(
                f => new {
                    Factura = f.Numero,
                    Cliente = f.Cliente?.Nombre ?? "N/A",
                    Pedido = f.Pedido?.Id > 0 ? f.Pedido.Id.ToString() : "Manual",
                    Subtotal = f.Subtotal.ToString("N2"),
                    Descuento = f.DescuentoAplicado.ToString("N2"),
                    Total = f.Total.ToString("N2"),
                    Cobrado = _facturaBLL.CalcularTotalPagado(f).ToString("N2"),
                    Pendiente = _facturaBLL.CalcularSaldoPendiente(f).ToString("N2"),
                    Estado = _facturaBLL.ObtenerEstadoPago(f),
                    Fecha  = f.Fecha.ToString("dd/MM/yyyy HH:mm")
                }).ToList();
        }

        public object ObtenerPedidosPorEstado(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerPedidosEnRango(filtro).GroupBy(
                p => p.Estado ?? "Sin estado").Select(g => new {
                    Estado = g.Key,
                    Pedidos = g.Count().ToString(),
                    Items = g.Sum(p => p.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                    Total = g.Sum(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2"),
                    TicketPromedio = g.Any() ? g.Average(
                        p => p.Detalles?.Sum(d => d.PrecioTotal
                    ) ?? 0).ToString("N2") : "0,00",
                    Ultimo = g.Max(p => p.FechaHora).ToString("dd/MM/yyyy HH:mm")
                }).ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Total), r => r.Estado);
        }

        public object ObtenerStockDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerInsumosBase().Select(i => new {
                Insumo  = i.Nombre,
                Actual = i.StockActual.ToString(),
                Minimo = i.StockMinimo.ToString(),
                Diferencia = (i.StockActual - i.StockMinimo).ToString(),
                Unidad = i.UnidadMedida,
                CostoUnitario = i.PrecioUnitario.ToString("N2"),
                Valorizado = (i.StockActual * i.PrecioUnitario).ToString("N2"),
                i.Estado
            }).ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Valorizado), r => r.Insumo);
        }

        public object ObtenerCompras(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<OrdenCompraBE> ordenes = ObtenerOrdenesBase().Where(
                o => EstaEnRango(o.Fecha, filtro.Desde, filtro.Hasta)).ToList();

            switch (filtro.Orden)
            {
                case ReporteOrden.MenorAMayor:
                    ordenes = ordenes.OrderBy(o => o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToList();
                    break;
                case ReporteOrden.AlfabeticoAZ:
                    ordenes = ordenes.OrderBy(o => o.Proveedor?.Nombre ?? string.Empty).ToList();
                    break;
                case ReporteOrden.AlfabeticoZA:
                    ordenes = ordenes.OrderByDescending(o => o.Proveedor?.Nombre ?? string.Empty).ToList();
                    break;
                default:
                    ordenes = ordenes.OrderByDescending(o => o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToList();
                    break;
            }

            return ordenes.Select(o => new {
                Orden = o.Id.ToString(),
                Proveedor = o.Proveedor?.Nombre ?? "N/A",
                Estado = OrdenCompraBLL.ObtenerDescripcionEstado(o),
                Total = (o.Detalles?.Sum(d => d.PrecioTotal) ?? 0).ToString("N2"),
                Unidades = (o.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                Insumos = (o.Detalles?.Count ?? 0).ToString(),
                Fecha = o.Fecha.ToString("dd/MM/yyyy HH:mm")
            }).ToList();
        }

        public object ObtenerProductosVendidosDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<DashboardPuntoDTO> productos = OrdenarPuntos(ObtenerProductosVendidos(filtro), filtro.Orden, true).ToList();
            decimal totalVentas = productos.Sum(p => p.Valor);

            return AplicarLimite(productos, filtro.TopLimite).Select(p => new {
                Plato = p.Etiqueta,
                Unidades = p.Cantidad.ToString(),
                Ingresos = p.Valor.ToString("N2"),
                PrecioPromedio = (p.Cantidad > 0 ? p.Valor / p.Cantidad : 0).ToString("N2"),
                PorcentajeVentas = (totalVentas > 0 ? p.Valor * 100 / totalVentas : 0).ToString("N2") + "%"
            }).ToList();
        }

        private static decimal? CalcularCostoUnitarioDeReceta(
            string nombreProducto,
            List<ItemMenuBE> items,
            List<RecetaBE> recetas,
            Dictionary<int, InsumoBE> insumos)
        {
            ItemMenuBE item = items.FirstOrDefault(i => CoincideNombre(i.Nombre, nombreProducto));

            RecetaBE receta = recetas.FirstOrDefault(
                r => item?.Id > 0 && r.ItemMenu?.Id == item.Id)
                ?? recetas.FirstOrDefault(r => CoincideNombre(r.NombreItem, nombreProducto));

            if (receta?.Detalles?.Any() != true)
            {
                return null;
            }

            return receta.Detalles.Sum(d =>
            {
                InsumoBE insumo = d.Insumo != null && insumos.TryGetValue(d.Insumo.Id, out InsumoBE actual)
                    ? actual : d.Insumo;

                return (decimal)(insumo?.PrecioUnitario ?? 0) * d.Cantidad;
            });
        }

        public object ObtenerRentabilidadProductos(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<DashboardPuntoDTO> productos = ObtenerProductosVendidos(filtro);
            List<ItemMenuBE> items = ObtenerItemsBase();
            List<RecetaBE> recetas = ObtenerRecetasBase();
            Dictionary<int, InsumoBE> insumos = ObtenerInsumosBase().ToDictionary(i => i.Id);

            var rentabilidades = productos.Select(producto => {
                decimal? costoCalculado = CalcularCostoUnitarioDeReceta(producto.Etiqueta, items, recetas, insumos);

                bool tieneCosto = costoCalculado.HasValue;
                decimal costoUnitario = costoCalculado ?? 0m;
                decimal costoTotal = costoUnitario * producto.Cantidad;
                decimal margen = producto.Valor - costoTotal;
                decimal porcentaje = producto.Valor > 0 ? margen * 100 / producto.Valor : 0m;

                return new {
                    Producto = producto.Etiqueta,
                    Unidades = producto.Cantidad,
                    Ingresos = producto.Valor,
                    TieneCosto = tieneCosto,
                    CostoUnitario = costoUnitario,
                    CostoTotal = costoTotal,
                    Margen = margen,
                    PorcentajeMargen = porcentaje
                };
            }).ToList();

            switch (filtro.Orden)
            {
                case ReporteOrden.MenorAMayor:
                    rentabilidades = rentabilidades.OrderByDescending(r => r.TieneCosto).ThenBy(
                        r => r.Margen).ToList();
                    break;
                case ReporteOrden.AlfabeticoAZ:
                    rentabilidades = rentabilidades.OrderBy(r => r.Producto).ToList();
                    break;
                case ReporteOrden.AlfabeticoZA:
                    rentabilidades = rentabilidades.OrderByDescending(r => r.Producto).ToList();
                    break;
                default:
                    rentabilidades = rentabilidades.OrderByDescending(
                        r => r.TieneCosto).ThenByDescending(r => r.Margen).ToList();
                    break;
            }

            if (filtro.TopLimite != int.MaxValue)
            {
                rentabilidades = rentabilidades.Take(filtro.TopLimite).ToList();
            }

            return rentabilidades.Select(r => new {
                r.Producto,
                Unidades = r.Unidades.ToString(),
                Ingresos = r.Ingresos.ToString(),
                CostoUnitario = r.TieneCosto ? r.CostoUnitario.ToString() : "N/D",
                CostoTotal = r.TieneCosto ? r.CostoTotal.ToString() : "N/D",
                Margen = r.TieneCosto ? r.Margen.ToString() : "N/D",
                PorcentajeMargen = r.TieneCosto
                    ? r.PorcentajeMargen.ToString("N2") + "%" : "N/D",
                Estado = ObtenerEstadoMargen(r.TieneCosto, r.PorcentajeMargen)
            }).ToList();
        }

        public object ObtenerClientesDetalle(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var clientes = ObtenerFacturasFiltradas(filtro).GroupBy(
                f => f.Cliente?.Nombre ?? "Consumidor final").Select(
                g => new {
                    Nombre = g.Key,
                    Facturas = g.Count(),
                    Total = g.Sum(f => f.Total),
                    Cobrado = g.Sum(f => _facturaBLL.CalcularTotalPagado(f)),
                    Pendiente = g.Sum(f => _facturaBLL.CalcularSaldoPendiente(f)),
                    UltimaCompra = g.Max(f => f.Fecha),
                    Contacto = g.Select(f => f.Cliente?.Email).FirstOrDefault(
                        e => !string.IsNullOrWhiteSpace(e)) ?? "N/A"});

            switch (filtro.Orden)
            {
                case ReporteOrden.MenorAMayor:
                    clientes = clientes.OrderBy(c => c.Total);
                    break;
                case ReporteOrden.AlfabeticoAZ:
                    clientes = clientes.OrderBy(c => c.Nombre);
                    break;
                case ReporteOrden.AlfabeticoZA:
                    clientes = clientes.OrderByDescending(c => c.Nombre);
                    break;
                default:
                    clientes = clientes.OrderByDescending(c => c.Total);
                    break;
            }

            return clientes.Take(filtro.TopLimite).Select(c => new {
                Cliente = c.Nombre,
                Facturas = c.Facturas.ToString(),
                Facturado = c.Total.ToString("N2"),
                Cobrado = c.Cobrado.ToString("N2"),
                Pendiente = c.Pendiente.ToString("N2"),
                TicketPromedio = (c.Facturas > 0 ? c.Total / c.Facturas : 0).ToString("N2"),
                UltimaCompra = c.UltimaCompra.ToString("dd/MM/yyyy HH:mm"),
                c.Contacto
            }).ToList();
        }

        public object ObtenerPagosPorMetodo(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<PagoBE> pagos = ObtenerFacturasActivasBase().Where(
                f => CoincideCliente(f, filtro.ClienteId)).Where(
                f => CoincideEstado(f, filtro.EstadoFactura)).SelectMany(
                f => f.Pagos ?? new List<PagoBE>()).Where(
                p => EstaEnRango(p.Fecha, filtro.Desde, filtro.Hasta)).Where(
                p => CoincideMetodo(p, filtro.MetodoPago)).ToList();
            decimal total = pagos.Sum(p => p.Monto);
            var filas = pagos.GroupBy(p => p.MetodoPago?.Nombre ?? "Sin especificar").Select(
                g => new {
                    Medio = g.Key,
                    Operaciones = g.Count().ToString(),
                    Cobrado = g.Sum(p => p.Monto).ToString("N2"),
                    Promedio = g.Average(p => p.Monto).ToString("N2"),
                    PorcCobros = (total > 0 ? g.Sum(p => p.Monto) * 100 / total : 0).ToString("N2") + "%",
                    UltimoPago = g.Max(p => p.Fecha).ToString("dd/MM/yyyy HH:mm")
                }).ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Cobrado), r => r.Medio);
        }

        public object ObtenerActividadHoraria(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            var filas = ObtenerPedidosEnRango(filtro).Where(
                p => p.Estado != PedidoBE.EstadoCancelado).GroupBy(
                p => p.FechaHora.Hour).Select(
                g => {
                    int clientes = g.Select(ObtenerClaveCliente).Where(
                        c => !string.IsNullOrWhiteSpace(c)).Distinct().Count();

                    float total = g.Sum(p => p.Detalles?.Sum(d => d.PrecioTotal) ?? 0);

                    return new {
                        Horario = $"{g.Key:00}:00 - {g.Key:00}:59",
                        Clientes = clientes.ToString(),
                        Pedidos = g.Count().ToString(),
                        Items = g.Sum(p => p.Detalles?.Sum(d => d.Cantidad) ?? 0).ToString(),
                        Ventas = total.ToString("N2"),
                        TicketPromedio = (g.Any() ? total / g.Count() : 0).ToString("N2")
                    };
                }).ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Ventas), r => r.Horario);
        }

        public object ObtenerReservasPorPeriodo(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            AsegurarDatosFiltrados(filtro);

            var filas = _reservasFiltradasTemp.GroupBy(r => new { r.FechaHora.Year, r.FechaHora.Month }).Select(g => new {
                Periodo = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MM/yyyy"),
                Reservas = g.Count().ToString(),
                Confirmadas = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoConfirmada, StringComparison.OrdinalIgnoreCase)).ToString(),
                Pendientes = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoPendiente, StringComparison.OrdinalIgnoreCase)).ToString(),
                Canceladas = g.Count(r => string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase)).ToString(),
                Clientes = g.Select(r => r.Cliente?.Id ?? 0).Where(id => id > 0).Distinct().Count().ToString(),
                PromedioPersonas = (g.Any() ? g.Average(r => r.CantidadPersonas) : 0).ToString("N1")
            }).ToList();

            return OrdenarFilas(filas, filtro.Orden, r => ParseDecimal(r.Reservas), r => r.Periodo);
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorFecha(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            IEnumerable<DashboardPuntoDTO> puntos = ObtenerFacturasFiltradas(filtro).GroupBy(
                f => f.Fecha.Date).Select(
                g => new DashboardPuntoDTO {
                    Etiqueta = g.Key.ToString("dd/MM"),
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count(),
                    Fecha = g.Key
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesTop(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            IEnumerable<DashboardPuntoDTO> puntos = ObtenerFacturasFiltradas(filtro).GroupBy(
                f => f.Cliente?.Nombre ?? "Consumidor final").Select(
                g => new DashboardPuntoDTO {
                    Etiqueta = g.Key,
                    Valor = g.Sum(f => f.Total),
                    Cantidad = g.Count()
                });

            return AplicarLimite(OrdenarPuntos(puntos, filtro.Orden), filtro.TopLimite).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerProductosMasVendidos(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            return AplicarLimite(OrdenarPuntos(ObtenerProductosVendidos(filtro), filtro.Orden, true),
                    filtro.TopLimite).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerResumenRentabilidad(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<ItemMenuBE> items = ObtenerItemsBase();
            List<RecetaBE> recetas = ObtenerRecetasBase();
            Dictionary<int, InsumoBE> insumos = ObtenerInsumosBase().ToDictionary(i => i.Id);

            decimal ingresos = 0m;
            decimal costos = 0m;
            bool hayProductosConReceta = false;
            foreach (DashboardPuntoDTO producto in ObtenerProductosVendidos(filtro))
            {
                decimal? costoUnitario = CalcularCostoUnitarioDeReceta(
                    producto.Etiqueta, items, recetas, insumos);

                if (costoUnitario.HasValue)
                {
                    hayProductosConReceta = true;
                    ingresos += producto.Valor;
                    costos += costoUnitario.Value * producto.Cantidad;
                }
            }

            if (!hayProductosConReceta)
            {
                return new List<DashboardPuntoDTO>();
            }

            return new List<DashboardPuntoDTO>
            {
                new DashboardPuntoDTO { Etiqueta = "Ingresos", Valor = ingresos },
                new DashboardPuntoDTO { Etiqueta = "Costos", Valor = costos },
                new DashboardPuntoDTO { Etiqueta = "Margen bruto", Valor = ingresos - costos }
            };
        }

        public List<DashboardPuntoDTO> ObtenerVentasPorCategoria(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            List<ItemMenuBE> items = ObtenerItemsBase();
            IEnumerable<DashboardPuntoDTO> puntos = ObtenerProductosVendidos(filtro).GroupBy(
                producto => {
                    ItemMenuBE item = items.FirstOrDefault(i => CoincideNombre(i.Nombre, producto.Etiqueta));
                    return string.IsNullOrWhiteSpace(item?.Categoria) ? "Sin categoría" : item.Categoria;
                }).Select(grupo => new DashboardPuntoDTO {
                    Etiqueta = grupo.Key,
                    Valor = grupo.Sum(p => p.Valor),
                    Cantidad = grupo.Sum(p => p.Cantidad)
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        public List<DashboardPuntoDTO> ObtenerClientesPorHorario(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            IEnumerable<DashboardPuntoDTO> puntos = ObtenerPedidosEnRango(filtro).Where(
                p => p.Estado != PedidoBE.EstadoCancelado).GroupBy(
                p => p.FechaHora.Hour).Select(
                g => {
                    int cantidadClientes = g.Select(ObtenerClaveCliente).Where(
                        c => !string.IsNullOrWhiteSpace(c)).Distinct().Count();

                    if (cantidadClientes == 0)
                    {
                        cantidadClientes = g.Count();
                    }

                    return new DashboardPuntoDTO
                    {
                        Etiqueta = $"{g.Key:00}:00",
                        Cantidad = cantidadClientes,
                        Valor = cantidadClientes,
                        Orden = g.Key
                    };
                });

            return OrdenarPuntos(puntos, filtro.Orden).ToList();
        }

        private List<DashboardPuntoDTO> ObtenerProductosVendidos(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);

            if (_productosVendidosTemp != null)
            {
                return _productosVendidosTemp;
            }

            _productosVendidosTemp = _facturasFiltradasTemp.SelectMany(ObtenerDetallesVendidos).Where(
                d => !string.IsNullOrWhiteSpace(d.Etiqueta)).GroupBy(
                d => d.Etiqueta).Select(g => new DashboardPuntoDTO {
                    Etiqueta = g.Key,
                    Valor = g.Sum(d => d.Valor),
                    Cantidad = g.Sum(d => d.Cantidad)
                }).ToList();

            return _productosVendidosTemp;
        }

        private static IEnumerable<DashboardPuntoDTO> ObtenerDetallesVendidos(FacturaBE factura)
        {
            if (factura.Detalles?.Any() == true)
            {
                return factura.Detalles.Select(d => new DashboardPuntoDTO
                {
                    Etiqueta = d.Descripcion,
                    Valor = d.Subtotal,
                    Cantidad = d.Cantidad
                });
            }

            if (factura.Pedido?.Detalles?.Any() == true)
            {
                return factura.Pedido.Detalles.Where(d => d.Item != null).Select(
                    d => new DashboardPuntoDTO {
                        Etiqueta = d.Item.Nombre,
                        Valor = (decimal)d.PrecioTotal,
                        Cantidad = d.Cantidad
                    });
            }

            return Enumerable.Empty<DashboardPuntoDTO>();
        }

        private static string ObtenerClaveCliente(PedidoBE pedido)
        {
            if (pedido?.Cliente == null)
            {
                return string.Empty;
            }

            if (pedido.Cliente.Id > 0)
            {
                return pedido.Cliente.Id.ToString();
            } else
            {
                return pedido.Cliente.Nombre;
            }
        }

        private static bool CoincideNombre(string primero, string segundo)
        {
            if (string.IsNullOrWhiteSpace(primero) || string.IsNullOrWhiteSpace(segundo))
            {
                return false;
            }

            return string.Equals(primero, segundo, StringComparison.OrdinalIgnoreCase)
                || primero.IndexOf(segundo, StringComparison.OrdinalIgnoreCase) >= 0
                || segundo.IndexOf(primero, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ObtenerEstadoMargen(bool tieneCosto, decimal porcentajeMargen)
        {
            if (!tieneCosto) return "Sin receta/costo";
            if (porcentajeMargen < 0m) return "Margen negativo";
            if (porcentajeMargen < 25m) return "Margen bajo";
            return "Saludable";
        }

        private List<FacturaBE> ObtenerFacturasFiltradas(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _facturasFiltradasTemp;
        }

        private static bool CoincideCliente(FacturaBE factura, int clienteId)
        {
            return clienteId <= 0 || factura?.Cliente?.Id == clienteId;
        }

        private bool CoincideEstado(FacturaBE factura, string estado)
        {
            return string.IsNullOrWhiteSpace(estado)
                || string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase)
                || string.Equals(_facturaBLL.ObtenerEstadoPago(factura), estado, StringComparison.OrdinalIgnoreCase);
        }

        private static bool CoincideMetodo(PagoBE pago, string metodo)
        {
            return string.IsNullOrWhiteSpace(metodo)
                || string.Equals(metodo, "Todos", StringComparison.OrdinalIgnoreCase)
                || string.Equals(pago?.MetodoPago?.Nombre, metodo, StringComparison.OrdinalIgnoreCase);
        }

        private static List<FacturaBE> OrdenarFacturas(IEnumerable<FacturaBE> facturas, ReporteOrden orden)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return facturas.OrderBy(f => f.Total).ToList();
                case ReporteOrden.AlfabeticoAZ:
                    return facturas.OrderBy(f => f.Cliente?.Nombre ?? string.Empty).ToList();
                case ReporteOrden.AlfabeticoZA:
                    return facturas.OrderByDescending(f => f.Cliente?.Nombre ?? string.Empty).ToList();
                default:
                    return facturas.OrderByDescending(f => f.Total).ToList();
            }
        }

        private static IEnumerable<DashboardPuntoDTO> OrdenarPuntos(
            IEnumerable<DashboardPuntoDTO> puntos, ReporteOrden orden, bool porCantidad = false)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return porCantidad
                        ? puntos.OrderBy(p => p.Cantidad).ThenBy(p => p.Valor)
                        : puntos.OrderBy(p => p.Valor).ThenBy(p => p.Cantidad);
                case ReporteOrden.AlfabeticoAZ:
                    return puntos.OrderBy(p => p.Etiqueta);
                case ReporteOrden.AlfabeticoZA:
                    return puntos.OrderByDescending(p => p.Etiqueta);
                default:
                    return porCantidad
                        ? puntos.OrderByDescending(p => p.Cantidad).ThenByDescending(p => p.Valor)
                        : puntos.OrderByDescending(p => p.Valor).ThenByDescending(p => p.Cantidad);
            }
        }

        private static List<T> OrdenarFilas<T>(
            IEnumerable<T> filas, ReporteOrden orden, Func<T, decimal> valor, Func<T, string> texto)
        {
            switch (orden)
            {
                case ReporteOrden.MenorAMayor:
                    return filas.OrderBy(valor).ToList();
                case ReporteOrden.AlfabeticoAZ:
                    return filas.OrderBy(texto).ToList();
                case ReporteOrden.AlfabeticoZA:
                    return filas.OrderByDescending(texto).ToList();
                default:
                    return filas.OrderByDescending(valor).ToList();
            }
        }

        private static IEnumerable<DashboardPuntoDTO> AplicarLimite(IEnumerable<DashboardPuntoDTO> puntos, int limite)
        {
            return limite == int.MaxValue ? puntos : puntos.Take(limite);
        }

        private static decimal ParseDecimal(string valor)
        {
            if (decimal.TryParse(valor, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal numero))
            {
                return numero;
            }

            return decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out numero)
                ? numero : 0;
        }

        private static ReporteFiltroDTO NormalizarFiltro(ReporteFiltroDTO filtro)
        {
            filtro = filtro ?? new ReporteFiltroDTO {
                Desde = DateTime.MinValue,
                Hasta = DateTime.MaxValue,
                ClienteId = 0,
                EstadoFactura = "Todos",
                MetodoPago = "Todos",
                Orden = ReporteOrden.MayorAMenor,
                TopLimite = int.MaxValue
            };

            if (filtro.Desde > filtro.Hasta)
            {
                DateTime auxiliar = filtro.Desde;
                filtro.Desde = filtro.Hasta;
                filtro.Hasta = auxiliar;
            }

            filtro.EstadoFactura = string.IsNullOrWhiteSpace(filtro.EstadoFactura) ? "Todos" : filtro.EstadoFactura;
            filtro.MetodoPago = string.IsNullOrWhiteSpace(filtro.MetodoPago) ? "Todos" : filtro.MetodoPago;
            filtro.TopLimite = filtro.TopLimite <= 0 ? int.MaxValue : filtro.TopLimite;
            return filtro;
        }

        private List<PedidoBE> ObtenerPedidosEnRango(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _pedidosFiltradosTemp;
        }

        private List<OrdenCompraBE> ObtenerOrdenesEnRango(ReporteFiltroDTO filtro)
        {
            AsegurarDatosFiltrados(filtro);
            return _ordenesFiltradasTemp;
        }

        private List<FacturaBE> ObtenerFacturasActivasBase()
        {
            if (_facturasActivasTemp == null)
            {
                _facturasActivasTemp = _facturaBLL.ObtenerActivas();
            }

            return _facturasActivasTemp;
        }

        private List<PedidoBE> ObtenerPedidosBase()
        {
            if (_pedidosTemp == null)
            {
                _pedidosTemp = _pedidoBLL.ObtenerTodos();
            }

            return _pedidosTemp;
        }

        private List<InsumoBE> ObtenerInsumosBase()
        {
            if (_insumosTemp == null)
            {
                _insumosTemp = _insumoBLL.ObtenerTodos();
            }

            return _insumosTemp;
        }

        private List<OrdenCompraBE> ObtenerOrdenesBase()
        {
            if (_ordenesTemp == null)
            {
                _ordenesTemp = _ordenCompraBLL.ObtenerTodos();
            }

            return _ordenesTemp;
        }

        private List<ReservaBE> ObtenerReservasBase()
        {
            if (_reservasTemp == null)
                _reservasTemp = _reservaBLL.ObtenerTodas();

            return _reservasTemp;
        }

        private List<RecetaBE> ObtenerRecetasBase()
        {
            if (_recetasTemp == null)
            {
                _recetasTemp = _recetaBLL.ObtenerTodas();
            }

            return _recetasTemp;
        }

        private List<ItemMenuBE> ObtenerItemsBase()
        {
            if (_itemsTemp == null)
            {
                _itemsTemp = _itemMenuBLL.ObtenerTodos();
            }

            return _itemsTemp;
        }

        /// <summary>
        /// Se encarga de normalizar el filtro, armar una clave única en base a la combinación de filtros
        /// seleccionados y asegurarse de que esté aplicado ese filtro para las listas de facturas, 
        /// pedidos, ordenes y reservas.
        /// </summary>
        /// <param name="filtro"></param>
        private void AsegurarDatosFiltrados(ReporteFiltroDTO filtro)
        {
            filtro = NormalizarFiltro(filtro);
            string claveFiltro = string.Join("|",
                filtro.Desde.Date.Ticks,
                filtro.Hasta.Date.Ticks,
                filtro.ClienteId,
                (filtro.EstadoFactura ?? "Todos").Trim().ToUpperInvariant(),
                (filtro.MetodoPago ?? "Todos").Trim().ToUpperInvariant());

            if (!(string.Equals(_ultimaClaveFiltro, claveFiltro, StringComparison.Ordinal)))
            {
                _ultimaClaveFiltro = claveFiltro;
                _productosVendidosTemp = null;

                // Filtrar las facturas, pedidos, ordenes y reservas según el filtro proporcionado
                _facturasFiltradasTemp = ObtenerFacturasActivasBase().Where(
                    f => EstaEnRango(f.Fecha, filtro.Desde, filtro.Hasta)).Where(
                    f => CoincideCliente(f, filtro.ClienteId)).Where(
                    f => CoincideEstado(f, filtro.EstadoFactura)).Where(
                    f => string.Equals(filtro.MetodoPago, "Todos", StringComparison.OrdinalIgnoreCase) || 
                    (f.Pagos?.Any(p => CoincideMetodo(p, filtro.MetodoPago)) ?? false)).ToList();

                _pedidosFiltradosTemp = ObtenerPedidosBase().Where(
                    p => EstaEnRango(p.FechaHora, filtro.Desde, filtro.Hasta)).Where(
                    p => filtro.ClienteId <= 0 || p.Cliente?.Id == filtro.ClienteId).ToList();

                _ordenesFiltradasTemp = ObtenerOrdenesBase().Where(
                    o => EstaEnRango(o.Fecha, filtro.Desde, filtro.Hasta)).ToList();

                _reservasFiltradasTemp = ObtenerReservasBase().Where(
                    r => EstaEnRango(r.FechaHora, filtro.Desde, filtro.Hasta)).Where(
                    r => filtro.ClienteId <= 0 || r.Cliente?.Id == filtro.ClienteId).ToList();
            }
        }

        private static bool EstaEnRango(DateTime fecha, DateTime desde, DateTime hasta)
        {
            DateTime desdeNormalizado = desde == DateTime.MinValue ? DateTime.MinValue : desde.Date;
            DateTime hastaNormalizado = hasta == DateTime.MaxValue ? DateTime.MaxValue : hasta.Date.AddDays(1).AddTicks(-1);

            return fecha >= desdeNormalizado && fecha <= hastaNormalizado;
        }
    }
}
