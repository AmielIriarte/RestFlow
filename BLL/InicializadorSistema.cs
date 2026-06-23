using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    public class InicializadorSistema
    {
        private readonly UsuarioMPP _usuarioMPP;
        private readonly BitacoraMPP _bitacoraMPP;
        private readonly PermisoMPP _permisoMPP;
        private readonly ClienteMPP _clienteMPP;
        private readonly MesaMPP _mesaMPP;
        private readonly InsumoMPP _insumoMPP;
        private readonly PedidoMPP _pedidoMPP;
        private readonly FacturaMPP _facturaMPP;
        private readonly ProveedorMPP _proveedorMPP;
        private readonly OrdenCompraMPP _ordenCompraMPP;

        public InicializadorSistema()
        {
            _usuarioMPP = new UsuarioMPP();
            _bitacoraMPP = new BitacoraMPP();
            _permisoMPP = new PermisoMPP();
            _clienteMPP = new ClienteMPP();
            _mesaMPP = new MesaMPP();
            _insumoMPP = new InsumoMPP();
            _pedidoMPP = new PedidoMPP();
            _facturaMPP = new FacturaMPP();
            _proveedorMPP = new ProveedorMPP();
            _ordenCompraMPP = new OrdenCompraMPP();
        }

        public void InicializarSistema()
        {
            try
            {
                AsegurarPermisosYRoles();
                AsegurarUsuarios();
                AsegurarDatosPrueba();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema.", ex);
            }
        }

        private void AsegurarPermisosYRoles()
        {
            var permisos = _permisoMPP.ObtenerPermisos();

            foreach (var permisoBase in PermisosSistema.ObtenerPermisosBase())
            {
                if (permisos.Any(p => p.Nombre == permisoBase.Nombre))
                    continue;

                var idDisponible = permisos.Any(p => p.Id == permisoBase.Id) ? 0 : permisoBase.Id;
                var permiso = new PermisoSimple(permisoBase.Nombre) { Id = idDisponible };
                _permisoMPP.GuardarPermiso(permiso);
                permisos.Add(permiso);
            }

            AsegurarRol(PermisosSistema.CrearRolRecepcionista());
            AsegurarRol(PermisosSistema.CrearRolMozo());
            AsegurarRol(PermisosSistema.CrearRolCocinero());
            AsegurarRol(PermisosSistema.CrearRolAdministrador());
        }

        private void AsegurarRol(Rol rolBase)
        {
            var roles = _permisoMPP.ObtenerRoles();
            var rol = roles.FirstOrDefault(r => r.Nombre == rolBase.Nombre);

            if (rol == null)
            {
                _permisoMPP.GuardarRol(rolBase);
                return;
            }

            var cambio = false;
            foreach (var permiso in rolBase.ObtenerPermisos())
            {
                if (permiso is PermisoSimple permisoSimple && !rol.TienePermiso(permisoSimple.Nombre))
                {
                    rol.AgregarPermiso(permisoSimple);
                    cambio = true;
                }
                else if (permiso is Rol rolHijo && !rol.Permisos.OfType<Rol>().Any(r => r.Nombre == rolHijo.Nombre))
                {
                    rol.AgregarPermiso(rolHijo);
                    cambio = true;
                }
            }

            if (cambio)
                _permisoMPP.ActualizarRol(rol);
        }

        private void AsegurarUsuarios()
        {
            var usuarios = _usuarioMPP.ObtenerTodos();

            if (!usuarios.Any(u => string.Equals(u.Nombre, "Usuario1", StringComparison.OrdinalIgnoreCase)))
            {
                var usuarioAdmin = new UsuarioBE(0, "Usuario1", "111-111", "a")
                {
                    Activo = true,
                    ClaveEncriptada = false,
                    Permisos = new List<PermisoComponent> { PermisosSistema.CrearRolAdministrador() }
                };

                _usuarioMPP.Crear(usuarioAdmin);
                usuarios.Add(usuarioAdmin);
                _bitacoraMPP.RegistrarEvento("SISTEMA", "Usuario admin demo creado.", usuarioAdmin.Id);
            }

            foreach (var usuario in usuarios.Where(u => u.Permisos.OfType<Rol>().Any(r => r.Nombre == "Administrador")))
            {
                var cambio = false;
                foreach (var rolAdmin in usuario.Permisos.OfType<Rol>().Where(r => r.Nombre == "Administrador"))
                {
                    foreach (var permiso in PermisosSistema.ObtenerPermisosBase())
                    {
                        if (rolAdmin.TienePermiso(permiso.Nombre))
                            continue;

                        rolAdmin.AgregarPermiso(new PermisoSimple(permiso.Nombre) { Id = permiso.Id });
                        cambio = true;
                    }
                }

                if (cambio)
                    _usuarioMPP.Actualizar(usuario);
            }
        }

        private void AsegurarDatosPrueba()
        {
            var clienteCorporativo = ObtenerOCrearCliente("Cliente Demo Corporativo", "1122-3344", "corporativo@restflow.local", new DateTime(1988, 4, 12));
            var clienteMesa = ObtenerOCrearCliente("Cliente Demo Mesa", "2233-4455", "mesa@restflow.local", new DateTime(1992, 8, 23));
            var clienteDelivery = ObtenerOCrearCliente("Cliente Demo Delivery", "3344-5566", "delivery@restflow.local", new DateTime(1996, 11, 5));

            var mesa1 = ObtenerOCrearMesa(1, 2, "Libre");
            var mesa4 = ObtenerOCrearMesa(4, 4, "Libre");
            var mesa6 = ObtenerOCrearMesa(6, 6, "Reservada");

            var harina = ObtenerOCrearInsumo("Harina 0000", "kg", 950, 6, 10, "Bajo stock");
            var tomate = ObtenerOCrearInsumo("Tomate perita", "kg", 1200, 18, 8, "Disponible");
            var queso = ObtenerOCrearInsumo("Queso muzzarella", "kg", 3400, 5, 6, "Bajo stock");
            var carne = ObtenerOCrearInsumo("Carne vacuna", "kg", 6200, 14, 8, "Disponible");

            var proveedorSecos = ObtenerOCrearProveedor("Proveedor Demo Secos", "5555-1000", "secos@restflow.local");
            var proveedorFrescos = ObtenerOCrearProveedor("Proveedor Demo Frescos", "5555-2000", "frescos@restflow.local");

            AsegurarPedidoDemo("Pendiente", clienteMesa, mesa4, "Milanesa con papas", 2, 6800, 25);
            AsegurarPedidoDemo("Completado", clienteCorporativo, mesa1, "Menu ejecutivo", 3, 8500, 20);
            AsegurarPedidoDemo("En preparacion", clienteDelivery, mesa6, "Pizza muzzarella", 1, 9200, 18);

            AsegurarOrdenCompraDemo(proveedorSecos, OrdenCompraBE.EstadoPendiente, harina, 20, 19000);
            AsegurarOrdenCompraDemo(proveedorFrescos, OrdenCompraBE.EstadoRecibida, tomate, 15, 18000);
            AsegurarOrdenCompraDemo(proveedorFrescos, OrdenCompraBE.EstadoPendiente, queso, 8, 27200);

            AsegurarFacturaDemo(
                "F-DEMO-0001",
                clienteCorporativo,
                25500,
                1500,
                new List<PagoBE> { CrearPago(1, 24000, new BEPagoEfectivo(1, "Efectivo", "Pago en efectivo"), DateTime.Now.AddDays(-2)) });

            AsegurarFacturaDemo(
                "F-DEMO-0002",
                clienteMesa,
                31200,
                0,
                new List<PagoBE> { CrearPago(1, 12000, new BEPagoTransferencia(3, "Transferencia", "Pago por transferencia"), DateTime.Now.AddDays(-1)) });

            AsegurarFacturaDemo(
                "F-DEMO-0003",
                clienteDelivery,
                18400,
                900,
                new List<PagoBE>());
        }

        private ClienteBE ObtenerOCrearCliente(string nombre, string telefono, string email, DateTime nacimiento)
        {
            var existente = _clienteMPP.ObtenerTodos().FirstOrDefault(c => c.Nombre == nombre);
            if (existente != null)
                return existente;

            var cliente = new ClienteBE(0, nombre, telefono, email, nacimiento)
            {
                Historial = new ClienteBE.BEHistorialCliente("Demo", "Cliente generado para pruebas.", 3)
            };

            _clienteMPP.Crear(cliente);
            return cliente;
        }

        private MesaBE ObtenerOCrearMesa(int numero, int capacidad, string estado)
        {
            var existente = _mesaMPP.ObtenerTodos().FirstOrDefault(m => m.NroMesa == numero);
            if (existente != null)
                return existente;

            var mesa = new MesaBE(0, numero, capacidad, estado, null);
            _mesaMPP.Crear(mesa);
            return mesa;
        }

        private InsumoBE ObtenerOCrearInsumo(string nombre, string unidad, float precio, int stock, int minimo, string estado)
        {
            var existente = _insumoMPP.ObtenerTodos().FirstOrDefault(i => i.Nombre == nombre);
            if (existente != null)
                return existente;

            var insumo = new InsumoBE(0, nombre, unidad, precio, stock, minimo, estado);
            _insumoMPP.Crear(insumo);
            return insumo;
        }

        private BEProveedor ObtenerOCrearProveedor(string nombre, string telefono, string email)
        {
            var existente = _proveedorMPP.ObtenerTodos().FirstOrDefault(p => p.Nombre == nombre);
            if (existente != null)
                return existente;

            var proveedor = new BEProveedor(0, nombre, telefono, email);
            _proveedorMPP.Crear(proveedor);
            return proveedor;
        }

        private void AsegurarPedidoDemo(string estado, ClienteBE cliente, MesaBE mesa, string itemNombre, int cantidad, float precio, int minutos)
        {
            var pedidos = _pedidoMPP.ObtenerTodos();
            if (pedidos.Any(p => p.Estado == estado && p.Cliente?.Nombre == cliente.Nombre && p.Mesa?.NroMesa == mesa.NroMesa))
                return;

            var item = new ItemMenuBE(0, itemNombre, "Item demo", "Principal", precio, minutos);
            var detalle = new BEDetallePedido
            {
                Id = 1,
                Cantidad = cantidad,
                Item = item,
                PrecioTotal = precio * cantidad,
                TiempoEstimadoTotal = minutos * cantidad
            };

            var pedido = new PedidoBE
            {
                FechaHora = DateTime.Now.AddHours(-cantidad),
                Estado = estado,
                Cliente = cliente,
                Mesa = mesa,
                Mozo = new BEMozo(3, "Laura", "333-333", "mozo"),
                Detalles = new List<BEDetallePedido> { detalle }
            };

            _pedidoMPP.Crear(pedido);
        }

        private void AsegurarOrdenCompraDemo(BEProveedor proveedor, int estado, InsumoBE insumo, int cantidad, float total)
        {
            var ordenes = _ordenCompraMPP.ObtenerTodos();
            if (ordenes.Any(o => o.Proveedor?.Nombre == proveedor.Nombre && o.Estado == estado && o.Detalles?.Any(d => d.Insumo?.Nombre == insumo.Nombre) == true))
                return;

            var orden = new OrdenCompraBE
            {
                Fecha = DateTime.Now.AddDays(-estado - 1),
                Estado = estado,
                Proveedor = proveedor,
                Administrador = new BEAdministrador(1, "Usuario1", "111-111", "a"),
                Detalles = new List<BEDetalleOrdenCompra>
                {
                    new BEDetalleOrdenCompra
                    {
                        Id = 1,
                        Cantidad = cantidad,
                        PrecioTotal = total,
                        Insumo = insumo
                    }
                }
            };

            _ordenCompraMPP.Crear(orden);
        }

        private void AsegurarFacturaDemo(string numero, ClienteBE cliente, decimal subtotal, decimal descuento, List<PagoBE> pagos)
        {
            if (_facturaMPP.ObtenerTodos().Any(f => f.Numero == numero))
                return;

            var total = subtotal - descuento;
            var factura = new FacturaBE
            {
                Numero = numero,
                Fecha = DateTime.Now.AddDays(-pagos.Count - 1),
                Cliente = cliente,
                Subtotal = subtotal,
                DescuentoAplicado = descuento,
                Total = total,
                Pagos = pagos
            };

            factura.Estado = ObtenerEstadoFactura(factura);
            _facturaMPP.Crear(factura);
        }

        private static PagoBE CrearPago(int id, decimal monto, MetodoPagoBE metodo, DateTime fecha)
        {
            return new PagoBE
            {
                Id = id,
                Monto = monto,
                Fecha = fecha,
                MetodoPago = metodo,
                Comprobante = new PagoBE.BEComprobantePago
                {
                    Id = id,
                    FechaEmision = fecha,
                    Monto = monto,
                    Detalle = "Pago demo"
                }
            };
        }

        private static string ObtenerEstadoFactura(FacturaBE factura)
        {
            if (factura.Pagos == null || factura.Pagos.Count == 0)
                return FacturaBE.EstadoPendiente;

            var pagado = factura.Pagos.Sum(p => p.Monto);
            if (pagado >= factura.Total)
                return FacturaBE.EstadoPagada;

            return FacturaBE.EstadoParcial;
        }
    }
}
