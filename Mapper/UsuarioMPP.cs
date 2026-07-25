using System;
using System.Collections.Generic;
using System.IO;
using BE;
using Services;

namespace Mapper
{
    public class UsuarioMPP
    {
        private readonly XmlManager<UsuarioBE> _repo = new XmlManager<UsuarioBE>();

        public List<UsuarioBE> ObtenerTodos() => _repo.ObtenerTodos();

        public void Crear(UsuarioBE usuario) => _repo.Alta(usuario);

        public void Actualizar(UsuarioBE usuario) => _repo.Modificacion(usuario);

        // Al principio se usaba la baja lógica, pero luego se cambió a la desactivación de los usuarios
        //public void Eliminar(int id) => _repo.Baja(id);

        public UsuarioBE ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public List<UsuarioBE> ObtenerUsuariosSemilla()
        {
            var archivo = Path.Combine(DirectoryManager.getRootDirectory(), "seed_data", "UsuarioBE.xml");
            return _repo.ObtenerDesdeArchivo(archivo);
        }

    }
}
