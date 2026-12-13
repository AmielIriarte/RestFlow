namespace BE
{
    public abstract class PersonaBE
    {
        protected PersonaBE() { }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; }
    }
}
