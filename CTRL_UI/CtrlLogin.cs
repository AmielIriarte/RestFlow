using BE;
using Mapper;
using Services;

namespace CTRL_UI
{
    //public class CtrlLogin
    //{
    //    public CtrlLogin()
    //    {
    //        Usuarios = UsuarioMPP<UsuarioBE>();
    //    }
    //    private List<UsuarioBE>? Usuarios { get; set; }

    //    public bool ValidarLogin(string usuario, string clave)
    //    {   // Valida que el usuario y la clave sean correctas
    //        if (Usuarios == null) throw new Exception("No existen usuarios cargados.");

    //        bool validacion = Usuarios.Any(x => (x.Nombre == usuario) & (x.Clave == clave));
    //        return validacion;
    //    }
    //}

    public class CtrlLogin
    {
        private readonly UsuarioMPP _mapper = new();

        public UsuarioBE? ValidarLogin(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                return null;
            }

            return _mapper.BuscarPorNombreYClave(usuario.Trim(), clave.Trim());
        }
    }
}
