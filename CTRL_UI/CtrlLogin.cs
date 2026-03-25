using Entity;
using Services;

namespace CTRL_UI
{
    public class CtrlLogin : XmlManager<BEUsuario>
    {
        public CtrlLogin()
        {
            Usuarios = LeerXmlLista();
        }
        private List<BEUsuario>? Usuarios { get; set; }
        public bool ValidarLogin(string usuario, string clave)
        {   // Valida que el usuario y la clave sean correctas
            if (Usuarios == null) throw new Exception("No existen usuarios cargados.");

            bool validacion = Usuarios.Any(x => (x.Nombre == usuario) & (x.Clave == clave));
            return validacion;
        }
    }
}
