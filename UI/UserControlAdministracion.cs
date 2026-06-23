using System;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlAdministracion : RestFlowUserControl
    {
        public UserControlAdministracion()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;
        private readonly CtrlAdministracion _controlador;

        public UserControlAdministracion(UsuarioBE usuario)
        {
            _usuario = usuario;
            _controlador = new CtrlAdministracion();

            InitializeComponent();
            CargarResumen();
        }

        private void CargarResumen()
        {
            try
            {
                var resumen = _controlador.ObtenerResumen(_usuario);

                lblUsuario.Text = $"Usuario: {resumen.Usuario}";
                lblTelefono.Text = $"Teléfono: {resumen.Telefono}";
                txtPermisos.Text = string.IsNullOrWhiteSpace(resumen.Permisos)
                    ? "Sin permisos asignados"
                    : resumen.Permisos;

                lblUsuarios.Text = $"Usuarios: {resumen.Usuarios}";
                lblClientes.Text = $"Clientes: {resumen.Clientes}";
                lblProveedores.Text = $"Proveedores: {resumen.Proveedores}";
                lblInsumos.Text = $"Insumos: {resumen.Insumos}";
                lblFacturas.Text = $"Facturas: {resumen.Facturas}";
                lblPedidos.Text = $"Pedidos: {resumen.Pedidos}";
                lblOrdenes.Text = $"Órdenes de compra: {resumen.OrdenesCompra}";
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar administración", ex.Message);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e) => CargarResumen();
    }
}
