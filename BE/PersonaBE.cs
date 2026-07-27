namespace BE
{
    public abstract class PersonaBE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        protected PersonaBE() { }

        protected PersonaBE(int pId, string pNombre, string pTelefono)
        {
            Id = pId;
            Nombre = pNombre;
            Telefono = pTelefono;
        }
    }
}
