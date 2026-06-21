using BLL;

namespace CTRL_UI
{
    public class CtrlSistema
    {
        private readonly InicializadorSistema _inicializadorSistema;

        public CtrlSistema()
        {
            _inicializadorSistema = new InicializadorSistema();
        }

        public void InicializarSistema()
        {
            _inicializadorSistema.InicializarSistema();
        }
    }
}
