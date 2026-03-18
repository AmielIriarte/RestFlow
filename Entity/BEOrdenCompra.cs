namespace Entity
{
    public class BEOrdenCompra
    {
        public BEOrdenCompra() { }
        public BEOrdenCompra(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Fecha = DateTime.Parse(pO[1].ToString());
            Estado = int.Parse(pO[2].ToString());
        }
        public BEOrdenCompra(int pId, DateTime pFecha, int pEstado, BEAdministrador pAdmin, BEProveedor pProv)
        {
            Id = pId;
            Fecha = pFecha;
            Estado = pEstado;
            Administrador = pAdmin;
            Proveedor = pProv;
        }
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int Estado { get; set; }

        public BEAdministrador Administrador { get; set; }
        public BEProveedor Proveedor { get; set; }
        public List<BEDetalleOrdenCompra> Detalles { get; set; } = [];
    }

    public class BEDetalleOrdenCompra
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public float PrecioTotal { get; set; }
        public BEOrdenCompra OrdenCompra { get; set; }
        public BEInsumo Insumo { get; set; }

        public BEDetalleOrdenCompra() { }
        public BEDetalleOrdenCompra(object[] o)
        {
            Id = int.Parse(o[0].ToString());
            Cantidad = int.Parse(o[1].ToString());
            PrecioTotal = float.Parse(o[2].ToString());
        }
        public BEDetalleOrdenCompra(int id, int cant, float precio, BEOrdenCompra pOrden, BEInsumo insumo)
        {
            Id = id;
            Cantidad = cant; PrecioTotal = precio; OrdenCompra = pOrden; Insumo = insumo;
        }
    }
}
