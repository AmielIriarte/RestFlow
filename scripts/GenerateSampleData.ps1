param(
    [string]$OutputDir
)

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputDir))
{
    $OutputDir = Join-Path $repoRoot "sample_data"
}

$be = Join-Path $repoRoot "UI\bin\Debug\net48\BE.dll"
$services = Join-Path $repoRoot "UI\bin\Debug\net48\Services.dll"
$mapper = Join-Path $repoRoot "UI\bin\Debug\net48\Mapper.dll"

[System.Reflection.Assembly]::LoadFrom($be) | Out-Null
[System.Reflection.Assembly]::LoadFrom($services) | Out-Null
[System.Reflection.Assembly]::LoadFrom($mapper) | Out-Null

$code = @'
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

public sealed class PedidoDetalleSeed
{
    public ItemMenuBE Item;
    public int Cantidad;
    public string Descripcion;

    public PedidoDetalleSeed(ItemMenuBE item, int cantidad, string descripcion)
    {
        Item = item;
        Cantidad = cantidad;
        Descripcion = descripcion;
    }
}

public sealed class PagoSeed
{
    public string Metodo;
    public decimal MontoAplicado;
    public decimal MontoRecibido;
    public DateTime Fecha;

    public PagoSeed(string metodo, decimal montoAplicado, decimal montoRecibido, DateTime fecha)
    {
        Metodo = metodo;
        MontoAplicado = montoAplicado;
        MontoRecibido = montoRecibido;
        Fecha = fecha;
    }
}

public sealed class OrdenDetalleSeed
{
    public InsumoBE Insumo;
    public int Cantidad;
    public int? CantidadRecibida;

    public OrdenDetalleSeed(InsumoBE insumo, int cantidad, int? cantidadRecibida)
    {
        Insumo = insumo;
        Cantidad = cantidad;
        CantidadRecibida = cantidadRecibida;
    }
}

public sealed class RecetaDetalleSeed
{
    public InsumoBE Insumo;
    public int Cantidad;

    public RecetaDetalleSeed(InsumoBE insumo, int cantidad)
    {
        Insumo = insumo;
        Cantidad = cantidad;
    }
}

public static class RestFlowSampleDataGenerator
{
    private static readonly Type GenericRepoType = typeof(XmlRepoService<ClienteBE>).GetGenericTypeDefinition();
    private static readonly XNamespace XsdNs = "http://www.w3.org/2001/XMLSchema";
    private static readonly XNamespace XsiNs = "http://www.w3.org/2001/XMLSchema-instance";

    public static List<string> Generate(string outputDir)
    {
        Directory.CreateDirectory(outputDir);

        var admin = NewUser(1, "admin", "000-000");
        var sofia = NewUser(2, "Sofia", "222-222");
        var laura = NewUser(3, "Laura", "333-333");
        var carla = NewUser(5, "Carla", "555-555");

        var clientes = new List<ClienteBE>
        {
            NewCliente(1, "Martina Rios", "11-4010-1201", "martina.rios@restflow.local", D(1991, 3, 14, 0, 0), "Prefiere cenas tranquilas y postres.", "Suele reservar cerca de la ventana."),
            NewCliente(2, "Juan Perez", "11-4010-1202", "juan.perez@restflow.local", D(1987, 8, 9, 0, 0), "Menu ejecutivo y almuerzos rapidos.", "Cliente frecuente del mediodia."),
            NewCliente(3, "Luciana Gomez", "11-4010-1203", "luciana.gomez@restflow.local", D(1994, 1, 22, 0, 0), "Pizzas y bebidas sin alcohol.", "Suele venir con amigos."),
            NewCliente(4, "Nicolas Ferreyra", "11-4010-1204", "nicolas.ferreyra@restflow.local", D(1989, 11, 30, 0, 0), "Milanesa y postres.", "Prefiere mesas pequenas."),
            NewCliente(5, "Camila Torres", "11-4010-1205", "camila.torres@restflow.local", D(1996, 7, 11, 0, 0), "Hamburguesas y cenas tardias.", "Le gusta sentarse en patio o salon central."),
            NewCliente(6, "Tomas Aguirre", "11-4010-1206", "tomas.aguirre@restflow.local", D(1992, 12, 3, 0, 0), "Pastas y ensaladas.", "Consulta opciones livianas."),
            NewCliente(7, "Valentina Sosa", "11-4010-1207", "valentina.sosa@restflow.local", D(1985, 5, 19, 0, 0), "Tickets grupales y menu ejecutivo.", "Organiza almuerzos de equipo."),
            NewCliente(8, "Agustin Lopez", "11-4010-1208", "agustin.lopez@restflow.local", D(1998, 9, 27, 0, 0), "Pizzas picantes.", "A veces cancela con poco margen.")
        };

        var pizzaMuzza = NewItem(1, "Pizza muzzarella", "Pizza clasica con salsa de tomate y muzzarella.", "Pizzas", 9200f, 18, 0f, null, null);
        var pizzaPepperoni = NewItem(2, "Pizza pepperoni", "Pizza de masa fina con pepperoni y muzzarella.", "Pizzas", 10800f, 20, 0f, null, null);
        var milanesa = NewItem(3, "Milanesa con papas", "Milanesa tradicional con papas doradas.", "Principales", 7800f, 25, 0f, null, null);
        var ravioles = NewItem(4, "Ravioles de ricota", "Pasta fresca con salsa suave y ricota.", "Pastas", 7200f, 22, 0f, null, null);
        var ensalada = NewItem(5, "Ensalada Caesar", "Ensalada con pollo, hojas frescas y aderezo.", "Ensaladas", 5900f, 12, 0f, null, null);
        var limonada = NewItem(6, "Limonada natural", "Bebida fresca preparada con limon natural.", "Bebidas", 2200f, 5, 0f, null, null);
        var brownie = NewItem(7, "Brownie con helado", "Brownie tibio con helado de vainilla.", "Postres", 4300f, 8, 5f, D(2026, 7, 15, 0, 0), D(2026, 7, 31, 0, 0));
        var menuEjecutivo = NewItem(8, "Menu ejecutivo", "Plato del dia con guarnicion y bebida.", "Combos", 8500f, 20, 10f, D(2026, 7, 1, 0, 0), D(2026, 8, 31, 0, 0));
        var hamburguesa = NewItem(9, "Hamburguesa completa", "Hamburguesa casera con cheddar y tomate.", "Sandwiches", 6900f, 17, 0f, null, null);
        var items = new List<ItemMenuBE> { pizzaMuzza, pizzaPepperoni, milanesa, ravioles, ensalada, limonada, brownie, menuEjecutivo, hamburguesa };

        var harina = NewInsumo(1, "Harina 0000", "pack", 120f, 30, 12);
        var salsa = NewInsumo(2, "Salsa de tomate", "pack", 180f, 18, 8);
        var quesoMuzza = NewInsumo(3, "Queso muzzarella", "pack", 450f, 10, 10);
        var pepperoni = NewInsumo(4, "Pepperoni", "pack", 520f, 6, 4);
        var carne = NewInsumo(5, "Carne vacuna", "porcion", 900f, 7, 8);
        var papa = NewInsumo(6, "Papa prefrita", "porcion", 250f, 5, 6);
        var pastaFresca = NewInsumo(7, "Pasta fresca", "porcion", 380f, 12, 5);
        var crema = NewInsumo(8, "Crema de leche", "porcion", 160f, 9, 4);
        var lechuga = NewInsumo(9, "Lechuga mantecosa", "unidad", 110f, 5, 4);
        var pollo = NewInsumo(10, "Pollo grillado", "porcion", 650f, 8, 3);
        var limon = NewInsumo(11, "Limon", "unidad", 80f, 18, 10);
        var azucar = NewInsumo(12, "Azucar", "porcion", 70f, 15, 5);
        var helado = NewInsumo(13, "Helado de vainilla", "porcion", 420f, 2, 3);
        var chocolate = NewInsumo(14, "Chocolate semi amargo", "porcion", 300f, 6, 2);
        var panBrioche = NewInsumo(15, "Pan brioche", "unidad", 140f, 24, 12);
        var cheddar = NewInsumo(16, "Queso cheddar", "porcion", 260f, 3, 2);
        var tomate = NewInsumo(17, "Tomate fresco", "porcion", 130f, 6, 4);
        var ricota = NewInsumo(18, "Ricota", "porcion", 240f, 7, 3);
        var insumos = new List<InsumoBE> { harina, salsa, quesoMuzza, pepperoni, carne, papa, pastaFresca, crema, lechuga, pollo, limon, azucar, helado, chocolate, panBrioche, cheddar, tomate, ricota };

        var proveedor1 = NewProveedor(1, "Harinas y Secos SA", "11-4550-1001", "compras@harinasysecos.local");
        var proveedor2 = NewProveedor(2, "Mercado Fresco", "11-4550-1002", "ventas@mercadofresco.local");
        var proveedor3 = NewProveedor(3, "Carnes La Hacienda", "11-4550-1003", "pedidos@lahacienda.local");
        var proveedor4 = NewProveedor(4, "Lacteos y Postres SRL", "11-4550-1004", "comercial@lacteosypostres.local");
        var proveedores = new List<ProveedorBE> { proveedor1, proveedor2, proveedor3, proveedor4 };

        var mesas = new List<MesaBE>
        {
            NewMesa(1, 1, 2, "Libre", "Interior, ideal para parejas.", null, true),
            NewMesa(2, 2, 2, "Libre", "Junto a la ventana principal.", null, true),
            NewMesa(3, 3, 4, "Libre", "Salon central, buena circulacion.", null, true),
            NewMesa(4, 4, 4, "Libre", "Sector cercano a cocina.", null, true),
            NewMesa(5, 5, 6, "Libre", "Mesa amplia para grupos.", null, true),
            NewMesa(6, 6, 6, "Libre", "Patio cubierto.", null, true),
            NewMesa(7, 7, 8, "Libre", "Sector eventos y reuniones.", null, true),
            NewMesa(8, 8, 2, "Libre", "Barra lateral.", null, true)
        };

        var recetas = new List<RecetaBE>
        {
            NewReceta(1, pizzaMuzza, new RecetaDetalleSeed(harina, 2), new RecetaDetalleSeed(salsa, 1), new RecetaDetalleSeed(quesoMuzza, 2)),
            NewReceta(2, pizzaPepperoni, new RecetaDetalleSeed(harina, 2), new RecetaDetalleSeed(salsa, 1), new RecetaDetalleSeed(quesoMuzza, 2), new RecetaDetalleSeed(pepperoni, 1)),
            NewReceta(3, milanesa, new RecetaDetalleSeed(carne, 2), new RecetaDetalleSeed(papa, 2)),
            NewReceta(4, ravioles, new RecetaDetalleSeed(pastaFresca, 2), new RecetaDetalleSeed(ricota, 1), new RecetaDetalleSeed(crema, 1)),
            NewReceta(5, ensalada, new RecetaDetalleSeed(lechuga, 2), new RecetaDetalleSeed(pollo, 1), new RecetaDetalleSeed(tomate, 1)),
            NewReceta(6, limonada, new RecetaDetalleSeed(limon, 4), new RecetaDetalleSeed(azucar, 1)),
            NewReceta(7, brownie, new RecetaDetalleSeed(chocolate, 1), new RecetaDetalleSeed(harina, 1), new RecetaDetalleSeed(helado, 1)),
            NewReceta(8, menuEjecutivo, new RecetaDetalleSeed(carne, 1), new RecetaDetalleSeed(papa, 1), new RecetaDetalleSeed(lechuga, 1), new RecetaDetalleSeed(tomate, 1)),
            NewReceta(9, hamburguesa, new RecetaDetalleSeed(carne, 1), new RecetaDetalleSeed(panBrioche, 2), new RecetaDetalleSeed(cheddar, 1), new RecetaDetalleSeed(tomate, 1))
        };

        var pedidos = new List<PedidoBE>
        {
            NewPedido(1, D(2026, 7, 2, 12, 35), PedidoBE.EstadoCompletado, mesas[2], clientes[1], laura, new PedidoDetalleSeed(menuEjecutivo, 2, "Menu del mediodia"), new PedidoDetalleSeed(limonada, 2, "Sin hielo")),
            NewPedido(2, D(2026, 7, 4, 20, 10), PedidoBE.EstadoEntregado, mesas[4], clientes[2], laura, new PedidoDetalleSeed(pizzaMuzza, 1, "Clasica"), new PedidoDetalleSeed(pizzaPepperoni, 1, "Compartida"), new PedidoDetalleSeed(limonada, 2, "Jarra")),
            NewPedido(3, D(2026, 7, 8, 13, 20), PedidoBE.EstadoCompletado, mesas[0], clientes[3], laura, new PedidoDetalleSeed(milanesa, 1, "Con papas crocantes"), new PedidoDetalleSeed(brownie, 1, "Postre")),
            NewPedido(4, D(2026, 7, 10, 21, 0), PedidoBE.EstadoEnPreparacion, mesas[3], clientes[4], laura, new PedidoDetalleSeed(hamburguesa, 2, "Una sin cebolla"), new PedidoDetalleSeed(limonada, 2, "Vasos grandes")),
            NewPedido(5, D(2026, 7, 12, 22, 15), PedidoBE.EstadoPendiente, mesas[5], clientes[5], laura, new PedidoDetalleSeed(ravioles, 1, "Salsa suave"), new PedidoDetalleSeed(ensalada, 1, "Aderezo aparte")),
            NewPedido(6, D(2026, 7, 15, 20, 30), PedidoBE.EstadoEntregado, mesas[1], clientes[0], laura, new PedidoDetalleSeed(ensalada, 1, "Sin croutons"), new PedidoDetalleSeed(pizzaMuzza, 1, "Extra queso")),
            NewPedido(7, D(2026, 7, 18, 13, 5), PedidoBE.EstadoCompletado, mesas[6], clientes[6], laura, new PedidoDetalleSeed(menuEjecutivo, 3, "Almuerzo de equipo"), new PedidoDetalleSeed(limonada, 3, "Jarra para compartir")),
            NewPedido(8, D(2026, 7, 19, 21, 40), PedidoBE.EstadoCancelado, mesas[7], clientes[7], laura, new PedidoDetalleSeed(pizzaPepperoni, 1, "Cancelado por demora")),
            NewPedido(11, D(2026, 7, 28, 12, 45), PedidoBE.EstadoEntregado, mesas[0], clientes[1], laura, new PedidoDetalleSeed(milanesa, 1, "Almuerzo rapido"), new PedidoDetalleSeed(limonada, 1, "Vaso")),
            NewPedido(17, D(2026, 7, 30, 12, 20), PedidoBE.EstadoEntregado, mesas[2], clientes[4], laura, new PedidoDetalleSeed(milanesa, 1, "Con papas"), new PedidoDetalleSeed(ensalada, 1, "Sin pollo"), new PedidoDetalleSeed(limonada, 1, "Limon extra"))
        };

        var mesasOcupadas = new HashSet<int>(pedidos.Where(p => p.Estado != PedidoBE.EstadoEntregado && p.Estado != PedidoBE.EstadoCompletado && p.Estado != PedidoBE.EstadoCancelado).Select(p => p.Mesa != null ? p.Mesa.Id : 0).Where(id => id > 0));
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
            NewFactura(1, "F-000001", D(2026, 7, 2, 13, 25), clientes[1], pedidos[0], carla, 1400m, new PagoSeed("Efectivo", 20000m, 20000m, D(2026, 7, 2, 13, 30))),
            NewFactura(2, "F-000002", D(2026, 7, 4, 21, 5), clientes[2], pedidos[1], carla, 0m, new PagoSeed("Tarjeta", 24400m, 24400m, D(2026, 7, 4, 21, 7))),
            NewFactura(3, "F-000003", D(2026, 7, 8, 14, 10), clientes[3], pedidos[2], carla, 0m, new PagoSeed("Transferencia", 6000m, 6000m, D(2026, 7, 8, 14, 20))),
            NewFactura(4, "F-000004", D(2026, 7, 15, 21, 5), clientes[0], pedidos[5], carla, 0m, new PagoSeed("Efectivo", 5000m, 5000m, D(2026, 7, 15, 21, 10)), new PagoSeed("Tarjeta", 10100m, 10100m, D(2026, 7, 15, 21, 12))),
            NewFactura(5, "F-000005", D(2026, 7, 18, 14, 0), clientes[6], pedidos[6], carla, 2100m, new PagoSeed("Transferencia", 30000m, 30000m, D(2026, 7, 18, 14, 5))),
            NewFactura(6, "F-000006", D(2026, 7, 28, 13, 30), clientes[1], pedidos[8], carla, 0m, new PagoSeed("Transferencia", 10000m, 10000m, D(2026, 7, 28, 13, 35))),
            NewFactura(12, "F-000012", D(2026, 7, 30, 13, 10), clientes[4], pedidos[9], carla, 0m)
        };

        var ordenesCompra = new List<OrdenCompraBE>
        {
            NewOrdenCompra(1, D(2026, 7, 3, 9, 15), OrdenCompraBE.EstadoRecibida, admin, proveedor1, D(2026, 7, 3, 10, 0), D(2026, 7, 4, 8, 30), new OrdenDetalleSeed(harina, 20, null), new OrdenDetalleSeed(azucar, 10, null), new OrdenDetalleSeed(pastaFresca, 12, null)),
            NewOrdenCompra(2, D(2026, 7, 7, 11, 10), OrdenCompraBE.EstadoRecibida, admin, proveedor2, D(2026, 7, 7, 11, 30), D(2026, 7, 8, 9, 0), new OrdenDetalleSeed(salsa, 15, null), new OrdenDetalleSeed(lechuga, 12, null), new OrdenDetalleSeed(tomate, 15, null)),
            NewOrdenCompra(3, D(2026, 7, 11, 16, 20), OrdenCompraBE.EstadoEnviada, admin, proveedor3, D(2026, 7, 11, 17, 0), null, new OrdenDetalleSeed(carne, 10, null), new OrdenDetalleSeed(pollo, 8, null)),
            NewOrdenCompra(4, D(2026, 7, 16, 10, 5), OrdenCompraBE.EstadoPendiente, admin, proveedor4, null, null, new OrdenDetalleSeed(quesoMuzza, 10, null), new OrdenDetalleSeed(ricota, 8, null), new OrdenDetalleSeed(helado, 6, null)),
            NewOrdenCompra(5, D(2026, 7, 18, 15, 40), OrdenCompraBE.EstadoCancelada, admin, proveedor3, null, null, new OrdenDetalleSeed(carne, 6, null), new OrdenDetalleSeed(papa, 8, null))
        };

        var reservas = new List<ReservaBE>
        {
            NewReserva(1, D(2026, 6, 28, 20, 0), 2, ReservaBE.EstadoConfirmada, "Cena de aniversario.", clientes[0], mesas[0], sofia, D(2026, 6, 27, 18, 10), true),
            NewReserva(2, D(2026, 6, 30, 21, 0), 4, ReservaBE.EstadoCancelada, "Cancelada por el cliente.", clientes[1], mesas[2], sofia, null, false),
            NewReserva(3, D(2026, 7, 3, 13, 0), 2, ReservaBE.EstadoConfirmada, "Almuerzo breve.", clientes[2], mesas[1], sofia, D(2026, 7, 2, 19, 20), true),
            NewReserva(4, D(2026, 7, 6, 20, 30), 5, ReservaBE.EstadoPendiente, "Reunion familiar.", clientes[3], mesas[4], sofia, null, false),
            NewReserva(5, D(2026, 7, 9, 21, 15), 6, ReservaBE.EstadoConfirmada, "Cumpleanos en patio.", clientes[4], mesas[5], sofia, D(2026, 7, 8, 16, 5), true),
            NewReserva(6, D(2026, 7, 13, 19, 45), 4, ReservaBE.EstadoCancelada, "Se reprograma para otra fecha.", clientes[5], mesas[3], sofia, null, false),
            NewReserva(7, D(2026, 7, 17, 20, 0), 8, ReservaBE.EstadoConfirmada, "Equipo de trabajo.", clientes[6], mesas[6], sofia, D(2026, 7, 16, 14, 15), true),
            NewReserva(11, D(2026, 7, 29, 20, 15), 2, ReservaBE.EstadoConfirmada, "Cena posterior a reunion.", clientes[1], mesas[7], sofia, D(2026, 7, 29, 11, 30), true)
        };

        SincronizarHistoriales(clientes, pedidos, facturas, reservas);

        WriteRepoXml(outputDir, clientes);
        WriteRepoXml(outputDir, items);
        WriteRepoXml(outputDir, insumos);
        WriteRepoXml(outputDir, proveedores);
        WriteRepoXml(outputDir, mesas);
        WriteRepoXml(outputDir, recetas);
        WriteRepoXml(outputDir, pedidos);
        WriteRepoXml(outputDir, facturas);
        WriteRepoXml(outputDir, ordenesCompra);
        WriteRepoXml(outputDir, reservas);

        return new List<string>
        {
            "ClienteBE: " + clientes.Count,
            "ItemMenuBE: " + items.Count,
            "InsumoBE: " + insumos.Count,
            "ProveedorBE: " + proveedores.Count,
            "MesaBE: " + mesas.Count,
            "RecetaBE: " + recetas.Count,
            "PedidoBE: " + pedidos.Count,
            "FacturaBE: " + facturas.Count,
            "OrdenCompraBE: " + ordenesCompra.Count,
            "ReservaBE: " + reservas.Count
        };
    }

    private static DateTime D(int y, int m, int d, int hh, int mm)
    {
        return new DateTime(y, m, d, hh, mm, 0, DateTimeKind.Local);
    }

    private static UsuarioBE NewUser(int id, string nombre, string telefono)
    {
        var user = new UsuarioBE();
        user.Id = id;
        user.Nombre = nombre;
        user.Telefono = telefono;
        user.Clave = string.Empty;
        user.ClaveEncriptada = false;
        user.Activo = true;
        return user;
    }

    private static ClienteBE NewCliente(int id, string nombre, string telefono, string email, DateTime fechaNacimiento, string preferencias, string comentarios)
    {
        var cliente = new ClienteBE();
        cliente.Id = id;
        cliente.Nombre = nombre;
        cliente.Telefono = telefono;
        cliente.Email = email;
        cliente.FechaNacimiento = fechaNacimiento;
        cliente.Historial.Preferencias = preferencias;
        cliente.Historial.Comentarios = comentarios;
        return cliente;
    }

    private static ItemMenuBE NewItem(int id, string nombre, string descripcion, string categoria, float precio, int tiempoPreparacion, float descuentoValor, DateTime? fechaDesde, DateTime? fechaHasta)
    {
        var item = new ItemMenuBE();
        item.Id = id;
        item.Nombre = nombre;
        item.Descripcion = descripcion;
        item.Categoria = categoria;
        item.Precio = precio;
        item.TiempoPreparacion = tiempoPreparacion;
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

    private static InsumoBE NewInsumo(int id, string nombre, string unidad, float precioUnitario, int stockActual, int stockMinimo)
    {
        var insumo = new InsumoBE();
        insumo.Id = id;
        insumo.Nombre = nombre;
        insumo.UnidadMedida = unidad;
        insumo.PrecioUnitario = precioUnitario;
        insumo.StockActual = stockActual;
        insumo.StockMinimo = stockMinimo;
        insumo.Estado = DeterminarEstadoInsumo(stockActual, stockMinimo);
        return insumo;
    }

    private static string DeterminarEstadoInsumo(int stockActual, int stockMinimo)
    {
        if (stockActual <= 0) return "Sin stock";
        if (stockActual < stockMinimo) return "Bajo";
        if (stockActual == stockMinimo) return "En limite";
        return "Disponible";
    }

    private static ProveedorBE NewProveedor(int id, string nombre, string telefono, string email)
    {
        var proveedor = new ProveedorBE();
        proveedor.Id = id;
        proveedor.Nombre = nombre;
        proveedor.Telefono = telefono;
        proveedor.Email = email;
        return proveedor;
    }

    private static MesaBE NewMesa(int id, int nroMesa, int capacidad, string estado, string comentarios, UsuarioBE mozo, bool habilitada)
    {
        var mesa = new MesaBE();
        mesa.Id = id;
        mesa.NroMesa = nroMesa;
        mesa.Capacidad = capacidad;
        mesa.Estado = estado;
        mesa.Comentarios = comentarios;
        mesa.Mozo = mozo;
        mesa.Habilitada = habilitada;
        return mesa;
    }

    private static RecetaBE NewReceta(int id, ItemMenuBE item, params RecetaDetalleSeed[] detalles)
    {
        var receta = new RecetaBE();
        receta.Id = id;
        receta.ItemMenu = item;
        receta.NombreItem = item.Nombre;
        var index = 1;
        foreach (var seed in detalles)
        {
            receta.Detalles.Add(new DetalleRecetaBE
            {
                Id = index++,
                Insumo = seed.Insumo,
                Cantidad = seed.Cantidad
            });
        }
        return receta;
    }

    private static PedidoBE NewPedido(int id, DateTime fechaHora, string estado, MesaBE mesa, ClienteBE cliente, UsuarioBE mozo, params PedidoDetalleSeed[] detalles)
    {
        var pedido = new PedidoBE();
        pedido.Id = id;
        pedido.FechaHora = fechaHora;
        pedido.Estado = estado;
        pedido.Mesa = mesa;
        pedido.Cliente = cliente;
        pedido.Mozo = mozo;
        var index = 1;
        foreach (var seed in detalles)
        {
            pedido.Detalles.Add(new DetallePedidoBE
            {
                Id = index++,
                Cantidad = seed.Cantidad,
                PrecioTotal = seed.Item.Precio * seed.Cantidad,
                TiempoEstimadoTotal = seed.Item.TiempoPreparacion * seed.Cantidad,
                Descripcion = seed.Descripcion,
                Item = seed.Item
            });
        }
        var estadoNormalizado = string.IsNullOrWhiteSpace(estado) ? string.Empty : estado.ToUpperInvariant();
        pedido.StockDescontado = estadoNormalizado == "LISTO" || estadoNormalizado == "FINALIZADO" || estadoNormalizado == "ENTREGADO" || estadoNormalizado == "COMPLETADO";
        if (pedido.StockDescontado)
            pedido.FechaFinalizacion = fechaHora.AddMinutes(25);
        if (estadoNormalizado == "ENTREGADO" || estadoNormalizado == "COMPLETADO")
            pedido.FechaEntrega = fechaHora.AddMinutes(40);
        return pedido;
    }

    private static FacturaBE NewFactura(int id, string numero, DateTime fecha, ClienteBE cliente, PedidoBE pedido, UsuarioBE usuarioFacturador, decimal descuentoAplicado, params PagoSeed[] pagos)
    {
        var factura = new FacturaBE();
        factura.Id = id;
        factura.Numero = numero;
        factura.Fecha = fecha;
        factura.Cliente = cliente;
        factura.Pedido = pedido;
        factura.UsuarioFacturador = usuarioFacturador;
        var index = 1;
        foreach (var detallePedido in pedido.Detalles)
        {
            factura.Detalles.Add(new DetalleFacturaBE
            {
                Id = index++,
                Descripcion = detallePedido.Item != null ? detallePedido.Item.Nombre : "Item",
                Cantidad = detallePedido.Cantidad,
                PrecioUnitario = detallePedido.Item != null ? (decimal)detallePedido.Item.Precio : 0m,
                Subtotal = (decimal)detallePedido.PrecioTotal
            });
        }
        factura.Subtotal = factura.Detalles.Sum(d => d.Subtotal);
        factura.DescuentoAplicado = descuentoAplicado;
        factura.Total = factura.Subtotal - descuentoAplicado;
        foreach (var pagoSeed in pagos)
        {
            AddPago(factura, pagoSeed, usuarioFacturador);
        }
        ActualizarEstadoFactura(factura);
        return factura;
    }

    private static void AddPago(FacturaBE factura, PagoSeed pagoSeed, UsuarioBE usuario)
    {
        var pago = new PagoBE();
        pago.Id = factura.Pagos.Count + 1;
        pago.Monto = pagoSeed.MontoAplicado;
        pago.MontoRecibido = pagoSeed.MontoRecibido;
        pago.Cambio = pagoSeed.Metodo == "Efectivo" ? pagoSeed.MontoRecibido - pagoSeed.MontoAplicado : 0m;
        pago.Fecha = pagoSeed.Fecha;
        pago.UsuarioCobrador = usuario;
        pago.MetodoPago = NewMetodoPago(pagoSeed.Metodo);
        pago.Comprobante = new PagoBE.ComprobantePagoBE
        {
            Id = pago.Id,
            FechaEmision = pagoSeed.Fecha,
            Monto = pagoSeed.MontoAplicado,
            Detalle = "Pago de factura " + factura.Numero
        };
        factura.Pagos.Add(pago);
    }

    private static MetodoPagoBE NewMetodoPago(string nombre)
    {
        if (nombre == "Efectivo")
            return new PagoEfectivoBE { Id = 1, Nombre = "Efectivo", Descripcion = "Pago en efectivo" };
        if (nombre == "Tarjeta")
            return new PagoTarjetaBE { Id = 2, Nombre = "Tarjeta", Descripcion = "Pago con tarjeta" };
        return new PagoTransferenciaBE { Id = 3, Nombre = "Transferencia", Descripcion = "Pago por transferencia" };
    }

    private static void ActualizarEstadoFactura(FacturaBE factura)
    {
        var pagado = factura.Pagos.Sum(p => p.Monto);
        if (pagado <= 0m)
            factura.Estado = FacturaBE.EstadoPendiente;
        else if (pagado >= factura.Total)
            factura.Estado = FacturaBE.EstadoPagada;
        else
            factura.Estado = FacturaBE.EstadoParcial;
    }

    private static OrdenCompraBE NewOrdenCompra(int id, DateTime fecha, int estado, UsuarioBE administrador, ProveedorBE proveedor, DateTime? fechaEnvio, DateTime? fechaRecepcion, params OrdenDetalleSeed[] detalles)
    {
        var orden = new OrdenCompraBE();
        orden.Id = id;
        orden.Fecha = fecha;
        orden.Estado = estado;
        orden.FechaEnvio = fechaEnvio;
        orden.FechaRecepcion = fechaRecepcion;
        orden.Administrador = administrador;
        orden.Proveedor = proveedor;
        var index = 1;
        foreach (var seed in detalles)
        {
            orden.Detalles.Add(new DetalleOrdenCompraBE
            {
                Id = index++,
                Cantidad = seed.Cantidad,
                CantidadRecibida = seed.CantidadRecibida.HasValue ? seed.CantidadRecibida.Value : (estado == OrdenCompraBE.EstadoRecibida ? seed.Cantidad : 0),
                PrecioTotal = seed.Insumo.PrecioUnitario * seed.Cantidad,
                Insumo = seed.Insumo
            });
        }
        return orden;
    }

    private static ReservaBE NewReserva(int id, DateTime fechaHora, int cantidadPersonas, string estado, string observaciones, ClienteBE cliente, MesaBE mesa, UsuarioBE recepcionista, DateTime? fechaConfirmacion, bool correoConfirmacionEnviado)
    {
        var reserva = new ReservaBE();
        reserva.Id = id;
        reserva.FechaHora = fechaHora;
        reserva.CantidadPersonas = cantidadPersonas;
        reserva.DuracionMinutos = 120;
        reserva.Estado = estado;
        reserva.Observaciones = observaciones;
        reserva.FechaConfirmacion = fechaConfirmacion;
        reserva.CorreoConfirmacionEnviado = correoConfirmacionEnviado;
        reserva.Cliente = cliente;
        reserva.Mesa = mesa;
        reserva.Recepcionista = recepcionista;
        return reserva;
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
                .Concat(reservasCliente.Where(r => r.Mesa != null).Select(r => r.Mesa.NroMesa)).ToList();
            if (numerosMesa.Count > 0)
            {
                var mesaFavorita = numerosMesa.GroupBy(n => n).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First();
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
                .Concat(pedidosCliente.Where(p => p.Estado == PedidoBE.EstadoEntregado || p.Estado == PedidoBE.EstadoCompletado || p.Estado == PedidoBE.EstadoFinalizado || p.Estado == PedidoBE.EstadoListo).Select(p => p.FechaHora))
                .ToList();
            if (fechasActividad.Count > 0)
                cliente.Historial.UltimaVisita = fechasActividad.Max();
        }
    }

    private static void WriteRepoXml<T>(string outputDir, List<T> items) where T : class
    {
        var closedRepoType = GenericRepoType.MakeGenericType(typeof(T));
        var flags = BindingFlags.NonPublic | BindingFlags.Static;
        var getElementName = closedRepoType.GetMethod("ObtenerNombreElemento", flags);
        var serializeObject = closedRepoType.GetMethod("SerializarObjeto", flags);
        var root = new XElement(typeof(T).Name + "s",
            new XAttribute(XNamespace.Xmlns + "xsd", XsdNs.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", XsiNs.NamespaceName));

        foreach (var item in items)
        {
            if (item == null) continue;
            var route = new HashSet<object>();
            var elementName = (string)getElementName.Invoke(null, new object[] { item.GetType() });
            var element = (XElement)serializeObject.Invoke(null, new object[] { item, elementName, route });
            root.Add(element);
        }

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        var settings = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = false, Encoding = new UTF8Encoding(false) };
        using (var writer = XmlWriter.Create(Path.Combine(outputDir, typeof(T).Name + ".xml"), settings))
        {
            doc.Save(writer);
        }
    }
}
'@

Add-Type -TypeDefinition $code -Language CSharp -ReferencedAssemblies @(
    'System.Xml.dll',
    'System.Xml.Linq.dll',
    'System.Core.dll',
    $be,
    $services,
    $mapper
)

$summary = [RestFlowSampleDataGenerator]::Generate($OutputDir)
$summary | ForEach-Object { Write-Output $_ }
