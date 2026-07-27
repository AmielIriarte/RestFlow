using BLL;

namespace CTRL_UI
{
    public class CtrlSistema
    {
        private readonly InicializadorSistemaBLL _inicializadorSistema;

        public CtrlSistema()
        {
            _inicializadorSistema = new InicializadorSistemaBLL();
        }

        public void InicializarSistema()
        {
            _inicializadorSistema.InicializarSistema();
        }
    }
}
