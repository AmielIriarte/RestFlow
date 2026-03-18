namespace Entity
{
    public abstract class BEMetodoPago
    {
        protected BEMetodoPago() { }
        protected BEMetodoPago(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Nombre = pO[1].ToString();
            Descripcion = pO[2].ToString();
        }
        protected BEMetodoPago(int pId, string pNombre, string pDescripcion)
        {
            Id = pId;
            Nombre = pNombre;
            Descripcion = pDescripcion;
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<BEPago> Pagos { get; set; } = [];
    }

    public class BEPagoEfectivo : BEMetodoPago
    {
        public BEPagoEfectivo() { }
        public BEPagoEfectivo(object[] pO) : base(pO) { }
        public BEPagoEfectivo(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class BEPagoTarjeta : BEMetodoPago
    {
        public BEPagoTarjeta() { }
        public BEPagoTarjeta(object[] pO) : base(pO) { }
        public BEPagoTarjeta(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }

    public class BEPagoTransferencia : BEMetodoPago
    {
        public BEPagoTransferencia() { }
        public BEPagoTransferencia(object[] pO) : base(pO) { }
        public BEPagoTransferencia(int pId, string pNombre, string pDescripcion) : base(pId, pNombre, pDescripcion) { }
    }
}
