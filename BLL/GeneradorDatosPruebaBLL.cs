using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class GeneradorDatosPruebaBLL
    {
        private static readonly Type GenericRepoType = typeof(XmlRepoService<ClienteBE>).GetGenericTypeDefinition();
        private static readonly XNamespace XsdNamespace = "http://www.w3.org/2001/XMLSchema";
        private static readonly XNamespace XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";
        private static readonly string[] ArchivosEsperados =
        {
            "ClienteBE.xml",
            "FacturaBE.xml",
            "InsumoBE.xml",
            "ItemMenuBE.xml",
            "MesaBE.xml",
            "OrdenCompraBE.xml",
            "PedidoBE.xml",
            "ProveedorBE.xml",
            "RecetaBE.xml",
            "ReservaBE.xml"
        };

        public void AsegurarDatosDisponibles(string outputDir)
        {
            if (TieneDatosDisponibles(outputDir)) return;

            Generar(outputDir);
        }

        public void Generar(string outputDir)
        {
            if (string.IsNullOrWhiteSpace(outputDir))
                throw new ArgumentException("La carpeta de salida de sample_data es invalida.", "outputDir");

            Directory.CreateDirectory(outputDir);
            LimpiarArchivosXml(outputDir);

            var admin = CrearUsuario(1, "admin", "000-000");
            var sofia = CrearUsuario(2, "Sofia", "222-222");
            var laura = CrearUsuario(3, "Laura", "333-333");
            var carla = CrearUsuario(5, "Carla", "555-555");

            var clientes = new List<ClienteBE>
            {
                CrearCliente(1, "Martina Rios", "11-4010-1201", "martina.rios@restflow.local", Fecha(1991, 3, 14, 0, 0), "Prefiere cenas tranquilas y postres.", "Suele reservar cerca de la ventana."),
                CrearCliente(2, "Juan Perez", "11-4010-1202", "juan.perez@restflow.local", Fecha(1987, 8, 9, 0, 0), "Menu ejecutivo y almuerzos rapidos.", "Cliente frecuente del mediodia."),
                CrearCliente(3, "Luciana Gomez", "11-4010-1203", "luciana.gomez@restflow.local", Fecha(1994, 1, 22, 0, 0), "Pizzas y bebidas sin alcohol.", "Suele venir con amigos."),
                CrearCliente(4, "Nicolas Ferreyra", "11-4010-1204", "nicolas.ferreyra@restflow.local", Fecha(1989, 11, 30, 0, 0), "Milanesa y postres.", "Prefiere mesas pequenas."),
                CrearCliente(5, "Camila Torres", "11-4010-1205", "camila.torres@restflow.local", Fecha(1996, 7, 11, 0, 0), "Hamburguesas y cenas tardias.", "Le gusta sentarse en patio o salon central."),
                CrearCliente(6, "Tomas Aguirre", "11-4010-1206", "tomas.aguirre@restflow.local", Fecha(1992, 12, 3, 0, 0), "Pastas y ensaladas.", "Consulta opciones livianas."),
                CrearCliente(7, "Valentina Sosa", "11-4010-1207", "valentina.sosa@restflow.local", Fecha(1985, 5, 19, 0, 0), "Tickets grupales y menu ejecutivo.", "Organiza almuerzos de equipo."),
                CrearCliente(8, "Agustin Lopez", "11-4010-1208", "agustin.lopez@restflow.local", Fecha(1998, 9, 27, 0, 0), "Pizzas picantes.", "A veces cancela con poco margen.")
            };

            var pizzaMuzza = CrearItem(1, "Pizza muzzarella", "Pizza clasica con salsa de tomate y muzzarella.", "Pizzas", 9200f, 18, 0f, null, null);
            var pizzaPepperoni = CrearItem(2, "Pizza pepperoni", "Pizza de masa fina con pepperoni y muzzarella.", "Pizzas", 10800f, 20, 0f, null, null);
            var milanesa = CrearItem(3, "Milanesa con papas", "Milanesa tradicional con papas doradas.", "Principales", 7800f, 25, 0f, null, null);
            var ravioles = CrearItem(4, "Ravioles de ricota", "Pasta fresca con salsa suave y ricota.", "Pastas", 7200f, 22, 0f, null, null);
            var ensalada = CrearItem(5, "Ensalada Caesar", "Ensalada con pollo, hojas frescas y aderezo.", "Ensaladas", 5900f, 12, 0f, null, null);
            var limonada = CrearItem(6, "Limonada natural", "Bebida fresca preparada con limon natural.", "Bebidas", 2200f, 5, 0f, null, null);
            var brownie = CrearItem(7, "Brownie con helado", "Brownie tibio con helado de vainilla.", "Postres", 4300f, 8, 5f, Fecha(2026, 7, 15, 0, 0), Fecha(2026, 7, 31, 0, 0));
            var menuEjecutivo = CrearItem(8, "Menu ejecutivo", "Plato del dia con guarnicion y bebida.", "Combos", 8500f, 20, 10f, Fecha(2026, 7, 1, 0, 0), Fecha(2026, 8, 31, 0, 0));
            var hamburguesa = CrearItem(9, "Hamburguesa completa", "Hamburguesa casera con cheddar y tomate.", "Sandwiches", 6900f, 17, 0f, null, null);
            var items = new List<ItemMenuBE> { pizzaMuzza, pizzaPepperoni, milanesa, ravioles, ensalada, limonada, brownie, menuEjecutivo, hamburguesa };

            var harina = CrearInsumo(1, "Harina 0000", "pack", 120f, 30, 12);
            var salsa = CrearInsumo(2, "Salsa de tomate", "pack", 180f, 18, 8);
            var quesoMuzza = CrearInsumo(3, "Queso muzzarella", "pack", 450f, 10, 10);
            var pepperoni = CrearInsumo(4, "Pepperoni", "pack", 520f, 6, 4);
            var carne = CrearInsumo(5, "Carne vacuna", "porcion", 900f, 7, 8);
            var papa = CrearInsumo(6, "Papa prefrita", "porcion", 250f, 5, 6);
            var pastaFresca = CrearInsumo(7, "Pasta fresca", "porcion", 380f, 12, 5);
            var crema = CrearInsumo(8, "Crema de leche", "porcion", 160f, 9, 4);
            var lechuga = CrearInsumo(9, "Lechuga mantecosa", "unidad", 110f, 5, 4);
            var pollo = CrearInsumo(10, "Pollo grillado", "porcion", 650f, 8, 3);
            var limon = CrearInsumo(11, "Limon", "unidad", 80f, 18, 10);
            var azucar = CrearInsumo(12, "Azucar", "porcion", 70f, 15, 5);
            var helado = CrearInsumo(13, "Helado de vainilla", "porcion", 420f, 2, 3);
            var chocolate = CrearInsumo(14, "Chocolate semi amargo", "porcion", 300f, 6, 2);
            var panBrioche = CrearInsumo(15, "Pan brioche", "unidad", 140f, 24, 12);
            var cheddar = CrearInsumo(16, "Queso cheddar", "porcion", 260f, 3, 2);
            var tomate = CrearInsumo(17, "Tomate fresco", "porcion", 130f, 6, 4);
            var ricota = CrearInsumo(18, "Ricota", "porcion", 240f, 7, 3);
            var insumos = new List<InsumoBE> { harina, salsa, quesoMuzza, pepperoni, carne, papa, pastaFresca, crema, lechuga, pollo, limon, azucar, helado, chocolate, panBrioche, cheddar, tomate, ricota };

            var proveedor1 = CrearProveedor(1, "Harinas y Secos SA", "11-4550-1001", "compras@harinasysecos.local");
            var proveedor2 = CrearProveedor(2, "Mercado Fresco", "11-4550-1002", "ventas@mercadofresco.local");
            var proveedor3 = CrearProveedor(3, "Carnes La Hacienda", "11-4550-1003", "pedidos@lahacienda.local");
            var proveedor4 = CrearProveedor(4, "Lacteos y Postres SRL", "11-4550-1004", "comercial@lacteosypostres.local");
            var proveedores = new List<ProveedorBE> { proveedor1, proveedor2, proveedor3, proveedor4 };

            var mesas = new List<MesaBE>
            {
                CrearMesa(1, 1, 2, "Libre", "Interior, ideal para parejas.", null, true),
                CrearMesa(2, 2, 2, "Libre", "Junto a la ventana principal.", null, true),
                CrearMesa(3, 3, 4, "Libre", "Salon central, buena circulacion.", null, true),
                CrearMesa(4, 4, 4, "Libre", "Sector cercano a cocina.", null, true),
                CrearMesa(5, 5, 6, "Libre", "Mesa amplia para grupos.", null, true),
                CrearMesa(6, 6, 6, "Libre", "Patio cubierto.", null, true),
                CrearMesa(7, 7, 8, "Libre", "Sector eventos y reuniones.", null, true),
                CrearMesa(8, 8, 2, "Libre", "Barra lateral.", null, true)
            };

            var recetas = new List<RecetaBE>
            {
                CrearReceta(1, pizzaMuzza, new RecetaDetalleSeed(harina, 2), new RecetaDetalleSeed(salsa, 1), new RecetaDetalleSeed(quesoMuzza, 2)),
                CrearReceta(2, pizzaPepperoni, new RecetaDetalleSeed(harina, 2), new RecetaDetalleSeed(salsa, 1), new RecetaDetalleSeed(quesoMuzza, 2), new RecetaDetalleSeed(pepperoni, 1)),
                CrearReceta(3, milanesa, new RecetaDetalleSeed(carne, 2), new RecetaDetalleSeed(papa, 2)),
                CrearReceta(4, ravioles, new RecetaDetalleSeed(pastaFresca, 2), new RecetaDetalleSeed(ricota, 1), new RecetaDetalleSeed(crema, 1)),
                CrearReceta(5, ensalada, new RecetaDetalleSeed(lechuga, 2), new RecetaDetalleSeed(pollo, 1), new RecetaDetalleSeed(tomate, 1)),
                CrearReceta(6, limonada, new RecetaDetalleSeed(limon, 4), new RecetaDetalleSeed(azucar, 1)),
                CrearReceta(7, brownie, new RecetaDetalleSeed(chocolate, 1), new RecetaDetalleSeed(harina, 1), new RecetaDetalleSeed(helado, 1)),
                CrearReceta(8, menuEjecutivo, new RecetaDetalleSeed(carne, 1), new RecetaDetalleSeed(papa, 1), new RecetaDetalleSeed(lechuga, 1), new RecetaDetalleSeed(tomate, 1)),
                CrearReceta(9, hamburguesa, new RecetaDetalleSeed(carne, 1), new RecetaDetalleSeed(panBrioche, 2), new RecetaDetalleSeed(cheddar, 1), new RecetaDetalleSeed(tomate, 1))
            };

            var pedidos = new List<PedidoBE>
            {
                CrearPedido(1, Fecha(2026, 7, 2, 12, 35), PedidoBE.EstadoCompletado, mesas[2], clientes[1], laura, new PedidoDetalleSeed(menuEjecutivo, 2, "Menu del mediodia"), new PedidoDetalleSeed(limonada, 2, "Sin hielo")),
                CrearPedido(2, Fecha(2026, 7, 4, 20, 10), PedidoBE.EstadoEntregado, mesas[4], clientes[2], laura, new PedidoDetalleSeed(pizzaMuzza, 1, "Clasica"), new PedidoDetalleSeed(pizzaPepperoni, 1, "Compartida"), new PedidoDetalleSeed(limonada, 2, "Jarra")),
                CrearPedido(3, Fecha(2026, 7, 8, 13, 20), PedidoBE.EstadoCompletado, mesas[0], clientes[3], laura, new PedidoDetalleSeed(milanesa, 1, "Con papas crocantes"), new PedidoDetalleSeed(brownie, 1, "Postre")),
                CrearPedido(4, Fecha(2026, 7, 10, 21, 0), PedidoBE.EstadoEnPreparacion, mesas[3], clientes[4], laura, new PedidoDetalleSeed(hamburguesa, 2, "Una sin cebolla"), new PedidoDetalleSeed(limonada, 2, "Vasos grandes")),
                CrearPedido(5, Fecha(2026, 7, 12, 22, 15), PedidoBE.EstadoPendiente, mesas[5], clientes[5], laura, new PedidoDetalleSeed(ravioles, 1, "Salsa suave"), new PedidoDetalleSeed(ensalada, 1, "Aderezo aparte")),
                CrearPedido(6, Fecha(2026, 7, 15, 20, 30), PedidoBE.EstadoEntregado, mesas[1], clientes[0], laura, new PedidoDetalleSeed(ensalada, 1, "Sin croutons"), new PedidoDetalleSeed(pizzaMuzza, 1, "Extra queso")),
                CrearPedido(7, Fecha(2026, 7, 18, 13, 5), PedidoBE.EstadoCompletado, mesas[6], clientes[6], laura, new PedidoDetalleSeed(menuEjecutivo, 3, "Almuerzo de equipo"), new PedidoDetalleSeed(limonada, 3, "Jarra para compartir")),
                CrearPedido(8, Fecha(2026, 7, 19, 21, 40), PedidoBE.EstadoCancelado, mesas[7], clientes[7], laura, new PedidoDetalleSeed(pizzaPepperoni, 1, "Cancelado por demora")),
                CrearPedido(11, Fecha(2026, 7, 28, 12, 45), PedidoBE.EstadoEntregado, mesas[0], clientes[1], laura, new PedidoDetalleSeed(milanesa, 1, "Almuerzo rapido"), new PedidoDetalleSeed(limonada, 1, "Vaso")),
                CrearPedido(17, Fecha(2026, 7, 30, 12, 20), PedidoBE.EstadoEntregado, mesas[2], clientes[4], laura, new PedidoDetalleSeed(milanesa, 1, "Con papas"), new PedidoDetalleSeed(ensalada, 1, "Sin pollo"), new PedidoDetalleSeed(limonada, 1, "Limon extra"))
            };

            var mesasOcupadas = new HashSet<int>(pedidos.Where(
                p => p.Estado != PedidoBE.EstadoEntregado
                && p.Estado != PedidoBE.EstadoCompletado
                && p.Estado != PedidoBE.EstadoCancelado).Select(
                p => p.Mesa != null ? p.Mesa.Id : 0).Where(id => id > 0));

            foreach (var mesa in mesas)
            {
                if (mesasOcupadas.Contains(mesa.Id))
                {
                    mesa.Estado = "Ocupada";
                    mesa.Mozo = laura;
                }
                else
                {
                    mesa.Estado = "Libre";
                    if (mesa.Id == 1 || mesa.Id == 2 || mesa.Id == 7 || mesa.Id == 8)
                        mesa.Mozo = laura;
                }
            }

            var facturas = new List<FacturaBE>
            {
                CrearFactura(1, "F-000001", Fecha(2026, 7, 2, 13, 25), clientes[1], pedidos[0], carla, 1400m, new PagoSeed("Efectivo", 20000m, 20000m, Fecha(2026, 7, 2, 13, 30))),
                CrearFactura(2, "F-000002", Fecha(2026, 7, 4, 21, 5), clientes[2], pedidos[1], carla, 0m, new PagoSeed("Tarjeta", 24400m, 24400m, Fecha(2026, 7, 4, 21, 7))),
                CrearFactura(3, "F-000003", Fecha(2026, 7, 8, 14, 10), clientes[3], pedidos[2], carla, 0m, new PagoSeed("Transferencia", 6000m, 6000m, Fecha(2026, 7, 8, 14, 20))),
                CrearFactura(4, "F-000004", Fecha(2026, 7, 15, 21, 5), clientes[0], pedidos[5], carla, 0m, new PagoSeed("Efectivo", 5000m, 5000m, Fecha(2026, 7, 15, 21, 10)), new PagoSeed("Tarjeta", 10100m, 10100m, Fecha(2026, 7, 15, 21, 12))),
                CrearFactura(5, "F-000005", Fecha(2026, 7, 18, 14, 0), clientes[6], pedidos[6], carla, 2100m, new PagoSeed("Transferencia", 30000m, 30000m, Fecha(2026, 7, 18, 14, 5))),
                CrearFactura(6, "F-000006", Fecha(2026, 7, 28, 13, 30), clientes[1], pedidos[8], carla, 0m, new PagoSeed("Transferencia", 10000m, 10000m, Fecha(2026, 7, 28, 13, 35))),
                CrearFactura(12, "F-000012", Fecha(2026, 7, 30, 13, 10), clientes[4], pedidos[9], carla, 0m)
            };

            var ordenesCompra = new List<OrdenCompraBE>
            {
                CrearOrdenCompra(1, Fecha(2026, 7, 3, 9, 15), OrdenCompraBE.EstadoRecibida, admin, proveedor1, Fecha(2026, 7, 3, 10, 0), Fecha(2026, 7, 4, 8, 30), new OrdenDetalleSeed(harina, 20, null), new OrdenDetalleSeed(azucar, 10, null), new OrdenDetalleSeed(pastaFresca, 12, null)),
                CrearOrdenCompra(2, Fecha(2026, 7, 7, 11, 10), OrdenCompraBE.EstadoRecibida, admin, proveedor2, Fecha(2026, 7, 7, 11, 30), Fecha(2026, 7, 8, 9, 0), new OrdenDetalleSeed(salsa, 15, null), new OrdenDetalleSeed(lechuga, 12, null), new OrdenDetalleSeed(tomate, 15, null)),
                CrearOrdenCompra(3, Fecha(2026, 7, 11, 16, 20), OrdenCompraBE.EstadoEnviada, admin, proveedor3, Fecha(2026, 7, 11, 17, 0), null, new OrdenDetalleSeed(carne, 10, null), new OrdenDetalleSeed(pollo, 8, null)),
                CrearOrdenCompra(4, Fecha(2026, 7, 16, 10, 5), OrdenCompraBE.EstadoPendiente, admin, proveedor4, null, null, new OrdenDetalleSeed(quesoMuzza, 10, null), new OrdenDetalleSeed(ricota, 8, null), new OrdenDetalleSeed(helado, 6, null)),
                CrearOrdenCompra(5, Fecha(2026, 7, 18, 15, 40), OrdenCompraBE.EstadoCancelada, admin, proveedor3, null, null, new OrdenDetalleSeed(carne, 6, null), new OrdenDetalleSeed(papa, 8, null))
            };

            var reservas = new List<ReservaBE>
            {
                CrearReserva(1, Fecha(2026, 6, 28, 20, 0), 2, ReservaBE.EstadoConfirmada, "Cena de aniversario.", clientes[0], mesas[0], sofia, Fecha(2026, 6, 27, 18, 10), true),
                CrearReserva(2, Fecha(2026, 6, 30, 21, 0), 4, ReservaBE.EstadoCancelada, "Cancelada por el cliente.", clientes[1], mesas[2], sofia, null, false),
                CrearReserva(3, Fecha(2026, 7, 3, 13, 0), 2, ReservaBE.EstadoConfirmada, "Almuerzo breve.", clientes[2], mesas[1], sofia, Fecha(2026, 7, 2, 19, 20), true),
                CrearReserva(4, Fecha(2026, 7, 6, 20, 30), 5, ReservaBE.EstadoPendiente, "Reunion familiar.", clientes[3], mesas[4], sofia, null, false),
                CrearReserva(5, Fecha(2026, 7, 9, 21, 15), 6, ReservaBE.EstadoConfirmada, "Cumpleanos en patio.", clientes[4], mesas[5], sofia, Fecha(2026, 7, 8, 16, 5), true),
                CrearReserva(6, Fecha(2026, 7, 13, 19, 45), 4, ReservaBE.EstadoCancelada, "Se reprograma para otra fecha.", clientes[5], mesas[3], sofia, null, false),
                CrearReserva(7, Fecha(2026, 7, 17, 20, 0), 8, ReservaBE.EstadoConfirmada, "Equipo de trabajo.", clientes[6], mesas[6], sofia, Fecha(2026, 7, 16, 14, 15), true),
                CrearReserva(11, Fecha(2026, 7, 29, 20, 15), 2, ReservaBE.EstadoConfirmada, "Cena posterior a reunion.", clientes[1], mesas[7], sofia, Fecha(2026, 7, 29, 11, 30), true)
            };

            SincronizarHistoriales(clientes, pedidos, facturas, reservas);

            GuardarXml(outputDir, clientes);
            GuardarXml(outputDir, items);
            GuardarXml(outputDir, insumos);
            GuardarXml(outputDir, proveedores);
            GuardarXml(outputDir, mesas);
            GuardarXml(outputDir, recetas);
            GuardarXml(outputDir, pedidos);
            GuardarXml(outputDir, facturas);
            GuardarXml(outputDir, ordenesCompra);
            GuardarXml(outputDir, reservas);
        }

        private static bool TieneDatosDisponibles(string outputDir)
        {
            if (!Directory.Exists(outputDir))
            {
                return false;
            }

            return ArchivosEsperados.All(nombre => File.Exists(Path.Combine(outputDir, nombre)));
        }

        private static void LimpiarArchivosXml(string outputDir)
        {
            foreach (var archivo in Directory.GetFiles(outputDir, "*.xml"))
            {
                File.Delete(archivo);
            }
        }

        private static DateTime Fecha(int anio, int mes, int dia, int hora, int minuto)
        {
            return new DateTime(anio, mes, dia, hora, minuto, 0, DateTimeKind.Local);
        }

        private static UsuarioBE CrearUsuario(int id, string nombre, string telefono)
        {
            return new UsuarioBE
            {
                Id = id,
                Nombre = nombre,
                Telefono = telefono,
                Clave = string.Empty,
                ClaveEncriptada = false,
                Activo = true
            };
        }

        private static ClienteBE CrearCliente(int id, string nombre, string telefono, string email, DateTime fechaNacimiento, string preferencias, string comentarios)
        {
            var cliente = new ClienteBE
            {
                Id = id,
                Nombre = nombre,
                Telefono = telefono,
                Email = email,
                FechaNacimiento = fechaNacimiento
            };

            cliente.Historial.Preferencias = preferencias;
            cliente.Historial.Comentarios = comentarios;
            return cliente;
        }

        private static ItemMenuBE CrearItem(int id, string nombre, string descripcion, string categoria, float precio, int tiempoPreparacion, float descuentoValor, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            var item = new ItemMenuBE
            {
                Id = id,
                Nombre = nombre,
                Descripcion = descripcion,
                Categoria = categoria,
                Precio = precio,
                TiempoPreparacion = tiempoPreparacion
            };

            if (descuentoValor > 0)
            {
                item.Descuento = new DescuentoBE
                {
                    Id = id,
                    Condicion = true,
                    Valor = descuentoValor,
                    FechaDesde = fechaDesde,
                    FechaHasta = fechaHasta
                };
            }

            return item;
        }

        private static InsumoBE CrearInsumo(int id, string nombre, string unidad, float precioUnitario, int stockActual, int stockMinimo)
        {
            return new InsumoBE
            {
                Id = id,
                Nombre = nombre,
                UnidadMedida = unidad,
                PrecioUnitario = precioUnitario,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Estado = DeterminarEstadoInsumo(stockActual, stockMinimo)
            };
        }

        private static string DeterminarEstadoInsumo(int stockActual, int stockMinimo)
        {
            if (stockActual <= 0)
                return "Sin stock";
            if (stockActual < stockMinimo)
                return "Bajo";
            if (stockActual == stockMinimo)
                return "En limite";

            return "Disponible";
        }

        private static ProveedorBE CrearProveedor(int id, string nombre, string telefono, string email)
        {
            return new ProveedorBE
            {
                Id = id,
                Nombre = nombre,
                Telefono = telefono,
                Email = email
            };
        }

        private static MesaBE CrearMesa(int id, int nroMesa, int capacidad, string estado, string comentarios, UsuarioBE mozo, bool habilitada)
        {
            return new MesaBE
            {
                Id = id,
                NroMesa = nroMesa,
                Capacidad = capacidad,
                Estado = estado,
                Comentarios = comentarios,
                Mozo = mozo,
                Habilitada = habilitada
            };
        }

        private static RecetaBE CrearReceta(int id, ItemMenuBE item, params RecetaDetalleSeed[] detalles)
        {
            var receta = new RecetaBE
            {
                Id = id,
                ItemMenu = item,
                NombreItem = item.Nombre
            };

            var indice = 1;
            foreach (var detalle in detalles)
            {
                receta.Detalles.Add(new DetalleRecetaBE
                {
                    Id = indice++,
                    Insumo = detalle.Insumo,
                    Cantidad = detalle.Cantidad
                });
            }

            return receta;
        }

        private static PedidoBE CrearPedido(int id, DateTime fechaHora, string estado, MesaBE mesa, ClienteBE cliente, UsuarioBE mozo, params PedidoDetalleSeed[] detalles)
        {
            var pedido = new PedidoBE
            {
                Id = id,
                FechaHora = fechaHora,
                Estado = estado,
                Mesa = mesa,
                Cliente = cliente,
                Mozo = mozo
            };

            var indice = 1;
            foreach (var detalle in detalles)
            {
                pedido.Detalles.Add(new DetallePedidoBE
                {
                    Id = indice++,
                    Cantidad = detalle.Cantidad,
                    PrecioTotal = detalle.Item.Precio * detalle.Cantidad,
                    TiempoEstimadoTotal = detalle.Item.TiempoPreparacion * detalle.Cantidad,
                    Descripcion = detalle.Descripcion,
                    Item = detalle.Item
                });
            }

            var estadoNormalizado = string.IsNullOrWhiteSpace(estado)
                ? string.Empty
                : estado.ToUpperInvariant();

            pedido.StockDescontado = estadoNormalizado == "LISTO"
                                   || estadoNormalizado == "FINALIZADO"
                                   || estadoNormalizado == "ENTREGADO"
                                   || estadoNormalizado == "COMPLETADO";

            if (pedido.StockDescontado)
                pedido.FechaFinalizacion = fechaHora.AddMinutes(25);

            if (estadoNormalizado == "ENTREGADO" || estadoNormalizado == "COMPLETADO")
                pedido.FechaEntrega = fechaHora.AddMinutes(40);

            return pedido;
        }

        private static FacturaBE CrearFactura(int id, string numero, DateTime fecha, ClienteBE cliente, PedidoBE pedido, UsuarioBE usuarioFacturador, decimal descuentoAplicado, params PagoSeed[] pagos)
        {
            var factura = new FacturaBE
            {
                Id = id,
                Numero = numero,
                Fecha = fecha,
                Cliente = cliente,
                Pedido = pedido,
                UsuarioFacturador = usuarioFacturador
            };

            var indice = 1;
            foreach (var detallePedido in pedido.Detalles)
            {
                factura.Detalles.Add(new DetalleFacturaBE
                {
                    Id = indice++,
                    Descripcion = detallePedido.Item != null ? detallePedido.Item.Nombre : "Item",
                    Cantidad = detallePedido.Cantidad,
                    PrecioUnitario = detallePedido.Item != null ? (decimal)detallePedido.Item.Precio : 0m,
                    Subtotal = (decimal)detallePedido.PrecioTotal
                });
            }

            factura.Subtotal = factura.Detalles.Sum(d => d.Subtotal);
            factura.DescuentoAplicado = descuentoAplicado;
            factura.Total = factura.Subtotal - descuentoAplicado;

            foreach (var pago in pagos)
                AgregarPago(factura, pago, usuarioFacturador);

            ActualizarEstadoFactura(factura);
            return factura;
        }

        private static void AgregarPago(FacturaBE factura, PagoSeed pagoSeed, UsuarioBE usuario)
        {
            var pago = new PagoBE
            {
                Id = factura.Pagos.Count + 1,
                Monto = pagoSeed.MontoAplicado,
                MontoRecibido = pagoSeed.MontoRecibido,
                Cambio = pagoSeed.Metodo == "Efectivo" ? pagoSeed.MontoRecibido - pagoSeed.MontoAplicado : 0m,
                Fecha = pagoSeed.Fecha,
                UsuarioCobrador = usuario,
                MetodoPago = CrearMetodoPago(pagoSeed.Metodo),
                Comprobante = new PagoBE.ComprobantePagoBE
                {
                    Id = factura.Pagos.Count + 1,
                    FechaEmision = pagoSeed.Fecha,
                    Monto = pagoSeed.MontoAplicado,
                    Detalle = "Pago de factura " + factura.Numero
                }
            };

            factura.Pagos.Add(pago);
        }

        private static MetodoPagoBE CrearMetodoPago(string nombre)
        {
            if (nombre == "Efectivo")
                return new PagoEfectivoBE { Id = 1, Nombre = "Efectivo", Descripcion = "Pago en efectivo" };

            if (nombre == "Tarjeta")
                return new PagoTarjetaBE { Id = 2, Nombre = "Tarjeta", Descripcion = "Pago con tarjeta" };

            return new PagoTransferenciaBE { Id = 3, Nombre = "Transferencia", Descripcion = "Pago por transferencia" };
        }

        private static void ActualizarEstadoFactura(FacturaBE factura)
        {
            var montoPagado = factura.Pagos.Sum(p => p.Monto);

            if (montoPagado <= 0m)
                factura.Estado = FacturaBE.EstadoPendiente;
            else if (montoPagado >= factura.Total)
                factura.Estado = FacturaBE.EstadoPagada;
            else
                factura.Estado = FacturaBE.EstadoParcial;
        }

        private static OrdenCompraBE CrearOrdenCompra(int id, DateTime fecha, int estado, UsuarioBE administrador, ProveedorBE proveedor, DateTime? fechaEnvio, DateTime? fechaRecepcion, params OrdenDetalleSeed[] detalles)
        {
            var orden = new OrdenCompraBE
            {
                Id = id,
                Fecha = fecha,
                Estado = estado,
                FechaEnvio = fechaEnvio,
                FechaRecepcion = fechaRecepcion,
                Administrador = administrador,
                Proveedor = proveedor
            };

            var indice = 1;
            foreach (var detalle in detalles)
            {
                orden.Detalles.Add(new DetalleOrdenCompraBE
                {
                    Id = indice++,
                    Cantidad = detalle.Cantidad,
                    CantidadRecibida = detalle.CantidadRecibida ?? (estado == OrdenCompraBE.EstadoRecibida ? detalle.Cantidad : 0),
                    PrecioTotal = detalle.Insumo.PrecioUnitario * detalle.Cantidad,
                    Insumo = detalle.Insumo
                });
            }

            return orden;
        }

        private static ReservaBE CrearReserva(int id, DateTime fechaHora, int cantidadPersonas, string estado, string observaciones, ClienteBE cliente, MesaBE mesa, UsuarioBE recepcionista, DateTime? fechaConfirmacion, bool correoConfirmacionEnviado)
        {
            return new ReservaBE
            {
                Id = id,
                FechaHora = fechaHora,
                CantidadPersonas = cantidadPersonas,
                DuracionMinutos = 120,
                Estado = estado,
                Observaciones = observaciones,
                FechaConfirmacion = fechaConfirmacion,
                CorreoConfirmacionEnviado = correoConfirmacionEnviado,
                Cliente = cliente,
                Mesa = mesa,
                Recepcionista = recepcionista
            };
        }

        private static void SincronizarHistoriales(List<ClienteBE> clientes, List<PedidoBE> pedidos, List<FacturaBE> facturas, List<ReservaBE> reservas)
        {
            foreach (var cliente in clientes)
            {
                var pedidosCliente = pedidos.Where(p => p.Cliente != null && p.Cliente.Id == cliente.Id).ToList();
                var facturasCliente = facturas.Where(f => f.Cliente != null && f.Cliente.Id == cliente.Id).ToList();
                var reservasCliente = reservas.Where(r => r.Cliente != null && r.Cliente.Id == cliente.Id).ToList();

                cliente.Historial.ReservasRegistradas = reservasCliente.Count;
                cliente.Historial.ReservasCanceladas = reservasCliente.Count(r => string.Equals(r.Estado, ReservaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase));
                cliente.Historial.PedidosRealizados = pedidosCliente.Count(p => !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
                cliente.Historial.FacturasEmitidas = facturasCliente.Count;
                cliente.Historial.FrecuenciaVisitas = facturasCliente.Count(f => !string.Equals(f.Estado, FacturaBE.EstadoCancelada, StringComparison.OrdinalIgnoreCase));

                var numerosMesa = pedidosCliente.Where(p => p.Mesa != null).Select(p => p.Mesa.NroMesa)
                    .Concat(reservasCliente.Where(r => r.Mesa != null).Select(r => r.Mesa.NroMesa))
                    .ToList();

                if (numerosMesa.Count > 0)
                {
                    var mesaFavorita = numerosMesa.GroupBy(n => n)
                        .OrderByDescending(g => g.Count())
                        .ThenBy(g => g.Key)
                        .First();

                    cliente.Historial.MesaFavorita = "Mesa " + mesaFavorita.Key;
                }

                var platoFavorito = pedidosCliente.SelectMany(p => p.Detalles)
                    .Where(d => d != null && d.Item != null)
                    .GroupBy(d => d.Item.Nombre)
                    .Select(g => new { Nombre = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                    .OrderByDescending(x => x.Cantidad)
                    .ThenBy(x => x.Nombre)
                    .FirstOrDefault();

                if (platoFavorito != null)
                    cliente.Historial.PlatoMasConsumido = platoFavorito.Nombre;

                var fechasActividad = facturasCliente.Select(f => f.Fecha)
                    .Concat(pedidosCliente.Where(p => p.Estado == PedidoBE.EstadoEntregado
                                                   || p.Estado == PedidoBE.EstadoCompletado
                                                   || p.Estado == PedidoBE.EstadoFinalizado
                                                   || p.Estado == PedidoBE.EstadoListo)
                        .Select(p => p.FechaHora))
                    .ToList();

                if (fechasActividad.Count > 0)
                    cliente.Historial.UltimaVisita = fechasActividad.Max();
            }
        }

        private static void GuardarXml<T>(string outputDir, List<T> items) where T : class
        {
            var repoType = GenericRepoType.MakeGenericType(typeof(T));
            var flags = BindingFlags.NonPublic | BindingFlags.Static;
            var obtenerNombreElemento = repoType.GetMethod("ObtenerNombreElemento", flags);
            var serializarObjeto = repoType.GetMethod("SerializarObjeto", flags);

            if (obtenerNombreElemento == null || serializarObjeto == null)
                throw new InvalidOperationException("No se encontraron los metodos de serializacion del repositorio XML.");

            var raiz = new XElement(
                typeof(T).Name + "s",
                new XAttribute(XNamespace.Xmlns + "xsd", XsdNamespace.NamespaceName),
                new XAttribute(XNamespace.Xmlns + "xsi", XsiNamespace.NamespaceName));

            foreach (var item in items)
            {
                if (item == null)
                    continue;

                var nombreElemento = (string)obtenerNombreElemento.Invoke(null, new object[] { item.GetType() });
                var rutaObjetos = new HashSet<object>();
                var elemento = serializarObjeto.Invoke(null, new object[] { item, nombreElemento, rutaObjetos }) as XElement;

                if (elemento != null)
                    raiz.Add(elemento);
            }

            var documento = new XDocument(new XDeclaration("1.0", "utf-8", null), raiz);
            var configuracion = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = false,
                Encoding = new UTF8Encoding(false)
            };

            var rutaArchivo = Path.Combine(outputDir, typeof(T).Name + ".xml");
            using (var escritor = XmlWriter.Create(rutaArchivo, configuracion))
                documento.Save(escritor);
        }
        private sealed class PedidoDetalleSeed
        {
            public PedidoDetalleSeed(ItemMenuBE item, int cantidad, string descripcion)
            {
                Item = item;
                Cantidad = cantidad;
                Descripcion = descripcion;
            }

            public ItemMenuBE Item { get; private set; }
            public int Cantidad { get; private set; }
            public string Descripcion { get; private set; }
        }

        private sealed class PagoSeed
        {
            public PagoSeed(string metodo, decimal montoAplicado, decimal montoRecibido, DateTime fecha)
            {
                Metodo = metodo;
                MontoAplicado = montoAplicado;
                MontoRecibido = montoRecibido;
                Fecha = fecha;
            }

            public string Metodo { get; private set; }
            public decimal MontoAplicado { get; private set; }
            public decimal MontoRecibido { get; private set; }
            public DateTime Fecha { get; private set; }
        }

        private sealed class OrdenDetalleSeed
        {
            public OrdenDetalleSeed(InsumoBE insumo, int cantidad, int? cantidadRecibida)
            {
                Insumo = insumo;
                Cantidad = cantidad;
                CantidadRecibida = cantidadRecibida;
            }

            public InsumoBE Insumo { get; private set; }
            public int Cantidad { get; private set; }
            public int? CantidadRecibida { get; private set; }
        }

        private sealed class RecetaDetalleSeed
        {
            public RecetaDetalleSeed(InsumoBE insumo, int cantidad)
            {
                Insumo = insumo;
                Cantidad = cantidad;
            }

            public InsumoBE Insumo { get; private set; }
            public int Cantidad { get; private set; }
        }
    }
}
