using System.Collections.Generic;

namespace BE
{
    public class ProveedorBE : PersonaBE
    {
        public ProveedorBE() { }

        public string Email { get; set; }
        public List<OrdenCompraBE> OrdenesCompra { get; set; } = new List<OrdenCompraBE>();
    }
}
