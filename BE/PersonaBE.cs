using Services;

namespace BE
{
    public abstract class PersonaBE : IIdentificable
    {
        protected PersonaBE() { }
        protected PersonaBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Nombre = pO[1].ToString();
            Telefono = pO[2].ToString();
        }
        protected PersonaBE(int pId, string pNombre, string pTelefono)
        {
            Id = pId;
            Nombre = pNombre;
            Telefono = pTelefono;
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
    }

}
