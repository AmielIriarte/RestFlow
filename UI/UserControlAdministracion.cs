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
            if (EnModoDisenio)
                return;

            _usuario = SesionUsuario.UsuarioActual;
            _controlador = new CtrlAdministracion();
            CargarResumen();
        }

        private readonly UsuarioBE _usuario;
        private readonly CtrlAdministracion _controlador;

        private void CargarResumen()
        {
            try
            {
                var resumen = _controlador.ObtenerResumen(_usuario);

                lblUsuario.Text = $"Usuario: {resumen.Usuario}";
                lblTelefono.Text = $"Telefono: {resumen.Telefono}";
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
                btnGestionarUsuarios.Visible = CtrlUsuarios.PuedeGestionarUsuarios(_usuario);
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar administracion", ex.Message);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarResumen();
        }

        private void BtnGestionarUsuarios_Click(object sender, EventArgs e)
        {
            try
            {
                using (var formUsuarios = new FormUsuarios())
                {
                    formUsuarios.ShowDialog(FindForm());
                }

                CargarResumen();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }
    }
}
