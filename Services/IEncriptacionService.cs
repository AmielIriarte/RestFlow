namespace Services
{
    public interface IEncriptacionService
    {
        public string Encriptar(string texto);
        public string Desencriptar(string textoEncriptado);
        public bool TieneFormatoTripleDes(string textoEncriptado);
    }
}
