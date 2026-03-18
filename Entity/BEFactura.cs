namespace Entity
{
    public class BEFactura
    {

        public BEFactura() { }
        public BEFactura(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            FechaEmision = DateTime.Parse(pO[1].ToString());
            MontoFinal = float.Parse(pO[2].ToString());
        }
        public BEFactura(int id, DateTime fecha, float monto)
        {
            Id = id;
            FechaEmision = fecha;
            MontoFinal = monto;
        }
        public int Id { get; set; }
        public DateTime FechaEmision { get; set; }
        public float MontoFinal { get; set; }
        public List<BEPago> Pagos { get; set; } = [];

    }
}
