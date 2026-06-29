using System;
using System.Collections.Generic;

namespace BE
{
    public class ClienteBE : PersonaBE
    {
        public ClienteBE() { }

        public ClienteBE(object[] pO) : base(pO)
        {
            Email = pO[3].ToString();
            FechaNacimiento = DateTime.Parse(pO[4].ToString());
        }

        public ClienteBE(int pId, string pNombre, string pTelefono, string pEmail, DateTime pFechaNacimiento) : base(pId, pNombre, pTelefono)
        {
            Email = pEmail;
            FechaNacimiento = pFechaNacimiento;
        }

        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public HistorialClienteBE Historial { get; set; }
        public List<ReservaBE> Reservas { get; set; } = [];
        public List<PedidoBE> Pedidos { get; set; } = [];
        public List<FacturaBE> Facturas { get; set; } = [];

        public class HistorialClienteBE
        {
            public HistorialClienteBE() { }
            public HistorialClienteBE(object[] pO)
            {
                Preferencias = pO[0].ToString();
                Comentarios = pO[1].ToString();
                FrecuenciaVisitas = int.Parse(pO[2].ToString());
            }

            public HistorialClienteBE(string pPreferencias, string pComentarios, int pFrecuenciaVisitas)
            {
                Preferencias = pPreferencias;
                Comentarios = pComentarios;
                FrecuenciaVisitas = pFrecuenciaVisitas;
            }

            public string Preferencias { get; set; }
            public string Comentarios { get; set; }
            public int FrecuenciaVisitas { get; set; }
        }
    }
}
