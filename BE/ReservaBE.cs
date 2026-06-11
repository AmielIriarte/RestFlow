using System;
using Services;

namespace BE
{
    public class ReservaBE : IIdentificable
    {
        public ReservaBE() { }
        //public ReservaBE(object[] pO) // TODO : Eliminar constructores
        //{
        //    Id = int.Parse(pO[0].ToString());
        //    FechaHora = DateTime.Parse(pO[1].ToString());
        //    CantidadPersonas = int.Parse(pO[2].ToString());
        //    Estado = pO[3].ToString();
        //    Observaciones = pO[4]?.ToString();
        //}
        //public ReservaBE(int pId, DateTime pFecha, int pCant, string pEstado, string pObs, ClienteBE pCli, MesaBE pMesa, BERecepcionista pRec)
        //{
        //    Id = pId;
        //    FechaHora = pFecha;
        //    CantidadPersonas = pCant;
        //    Estado = pEstado;
        //    Observaciones = pObs;
        //    Cliente = pCli;
        //    Mesa = pMesa;
        //    Recepcionista = pRec;
        //}

        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int CantidadPersonas { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }

        public ClienteBE Cliente { get; set; }
        public MesaBE Mesa { get; set; }
        public BERecepcionista Recepcionista { get; set; }
    }
}
