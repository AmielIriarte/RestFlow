namespace Entity
{
    public class BECliente : BEPersona
    {
        public BECliente() { }

        public BECliente(object[] pO) : base(pO)
        {
            Email = pO[3].ToString();
            FechaNacimiento = DateTime.Parse(pO[4].ToString());
        }

        public BECliente(int pId, string pNombre, string pTelefono, string pEmail, DateTime pFechaNacimiento) : base(pId, pNombre, pTelefono)
        {
            Email = pEmail;
            FechaNacimiento = pFechaNacimiento;
        }

        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public BEHistorialCliente Historial { get; set; }
        public List<BEReserva> Reservas { get; set; } = [];
        public List<BEPedido> Pedidos { get; set; } = [];
        public List<BEFactura> Facturas { get; set; } = [];

        public class BEHistorialCliente
        {
            public BEHistorialCliente() { }
            public BEHistorialCliente(object[] pO)
            {
                Preferencias = pO[0].ToString();
                Comentarios = pO[1].ToString();
                FrecuenciaVisitas = int.Parse(pO[2].ToString());
            }

            public BEHistorialCliente(string pPreferencias, string pComentarios, int pFrecuenciaVisitas)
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
