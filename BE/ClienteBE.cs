using System;
using System.Xml.Serialization;

namespace BE
{
    public class ClienteBE : PersonaBE
    {
        public ClienteBE() { }

        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public HistorialClienteBE Historial { get; set; } = new HistorialClienteBE();

        public class HistorialClienteBE
        {
            public HistorialClienteBE() { }

            public string Preferencias { get; set; }
            public string Comentarios { get; set; }
            public int FrecuenciaVisitas { get; set; }
            public int ReservasRegistradas { get; set; }
            public int ReservasCanceladas { get; set; }
            public int PedidosRealizados { get; set; }
            public int FacturasEmitidas { get; set; }
            public string MesaFavorita { get; set; }
            public string PlatoMasConsumido { get; set; }
            public DateTime? UltimaVisita { get; set; }
        }

        [XmlIgnore]
        public string NombreEmail
        { 
            get
            {
                return $"{Nombre} | ({Email})";
            } 
        } 
    }
}
