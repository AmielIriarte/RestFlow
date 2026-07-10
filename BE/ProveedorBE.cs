using System.Collections.Generic;

namespace BE
{
    public class ProveedorBE : PersonaBE
    {
        public ProveedorBE() { }

        public ProveedorBE(int id, string nombre, string telefono, string email)
            : base(id, nombre, telefono)
        {
            Email = email;
        }

        public string Email { get; set; }
        public List<OrdenCompraBE> OrdenesCompra { get; set; } = [];
    }
}
