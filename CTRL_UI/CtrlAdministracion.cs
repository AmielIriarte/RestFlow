using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlAdministracion
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly ProveedorBLL _proveedorBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly FacturaBLL _facturaBLL;
        private readonly PedidoBLL _pedidoBLL;
        private readonly OrdenCompraBLL _ordenCompraBLL;

        public CtrlAdministracion()
        {
            _usuarioBLL = new UsuarioBLL();
            _clienteBLL = new ClienteBLL();
            _proveedorBLL = new ProveedorBLL();
            _insumoBLL = new InsumoBLL();
            _facturaBLL = new FacturaBLL();
            _pedidoBLL = new PedidoBLL();
            _ordenCompraBLL = new OrdenCompraBLL();
        }

        public AdministracionResumenDTO ObtenerResumen(UsuarioBE usuario)
        {
            var permisos = usuario?.ObtenerTodosPermisosSimples() ?? new System.Collections.Generic.List<string>();

            return new AdministracionResumenDTO
            {
                Usuario = usuario?.Nombre ?? "N/A",
                Telefono = usuario?.Telefono ?? "N/A",
                Permisos = string.Join(", ", permisos.OrderBy(p => p)),
                Usuarios = _usuarioBLL.ObtenerTodos().Count,
                Clientes = _clienteBLL.ObtenerTodos().Count,
                Proveedores = _proveedorBLL.ObtenerTodos().Count,
                Insumos = _insumoBLL.ObtenerTodos().Count,
                Facturas = _facturaBLL.ObtenerTodas().Count,
                Pedidos = _pedidoBLL.ObtenerTodos().Count,
                OrdenesCompra = _ordenCompraBLL.ObtenerTodos().Count
            };
        }
    }

    public class AdministracionResumenDTO
    {
        public string Usuario { get; set; }
        public string Telefono { get; set; }
        public string Permisos { get; set; }
        public int Usuarios { get; set; }
        public int Clientes { get; set; }
        public int Proveedores { get; set; }
        public int Insumos { get; set; }
        public int Facturas { get; set; }
        public int Pedidos { get; set; }
        public int OrdenesCompra { get; set; }
    }
}
