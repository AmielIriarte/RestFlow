using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    // Defino una interfaz que obliga a la clase que la implemente a tener un Id para poder ser identificada en la base de datos
    public interface IIdentificable
    {
        int Id { get; set; }
    }
}
