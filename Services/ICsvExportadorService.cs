using System.Collections.Generic;

namespace Services
{
    public interface ICsvExportadorService
    {
        void Guardar(string ruta, IEnumerable<string[]> filas);
    }
}
