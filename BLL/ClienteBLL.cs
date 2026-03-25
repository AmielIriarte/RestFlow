using Entity;
using Services;

namespace BLL
{
    public class ClienteBLL : XmlManager<BECliente>
    {
        private void Validaciones(BECliente cliente)
        {
            // Validaciones sobre el cliente
            if (cliente == null) { throw new Exception(""); }
            if (cliente == null) { throw new Exception(""); }
            if (cliente == null) { throw new Exception(""); }
            if (cliente == null) { throw new Exception(""); }
            if (cliente == null) { throw new Exception(""); }
        }

        public void Alta(BECliente cliente)
        {

            //this.GuardarXml();
        }
    }
}
