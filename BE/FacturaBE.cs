using System;
using System.Collections.Generic;
using Services;

namespace BE
{
    public class FacturaBE : IIdentificable
    {

        public FacturaBE() { }
        public FacturaBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            FechaEmision = DateTime.Parse(pO[1].ToString());
            MontoFinal = float.Parse(pO[2].ToString());
        }
        public FacturaBE(int id, DateTime fecha, float monto)
        {
            Id = id;
            FechaEmision = fecha;
            MontoFinal = monto;
        }
        public int Id { get; set; }
        public DateTime FechaEmision { get; set; }
        public float MontoFinal { get; set; }
        public List<PagoBE> Pagos { get; set; } = [];

    }
}
