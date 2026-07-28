using BE;
using Mapper;
using System.Collections.Generic;
using System.Linq;
using Services;

namespace BLL
{
    /// <summary>
    /// Logica de negocio para la bitacora.
    /// </summary>
    public class BitacoraBLL
    {
        private readonly BitacoraMPP _bitacoraMPP;
        private readonly ICsvExportadorService _csvExportador;

        public BitacoraBLL()
        {
            _bitacoraMPP = new BitacoraMPP();
            _csvExportador = new CsvExportadorService();
        }

        public void RegistrarLogin(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGIN", $"Usuario '{nombreUsuario}' inició sesión", usuarioId);
        }

        public void RegistrarLogout(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGOUT", $"Usuario '{nombreUsuario}' cerró sesión", usuarioId);
        }

        public void RegistrarBackup(int usuarioId, string ruta)
        {
            _bitacoraMPP.RegistrarEvento("BACKUP", $"Backup realizado en: {ruta}", usuarioId);
        }

        public void RegistrarRestore(int usuarioId, string rutaBackup)
        {
            _bitacoraMPP.RegistrarEvento("RESTORE", $"Restore ejecutado desde: {rutaBackup}", usuarioId);
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            return _bitacoraMPP.ObtenerTodos();
        }

        public void ExportarCsv(string ruta, IEnumerable<BitacoraBE> eventos)
        {
            var filas = new List<string[]>
            {
                new[] { "Id", "Fecha", "Accion", "Id Usuario", "Detalle" }
            };

            filas.AddRange(eventos.Select(b => new[]
            {
                b.Id.ToString(),
                b.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                b.Accion,
                b.UsuarioId,
                b.Detalle
            }));

            _csvExportador.Guardar(ruta, filas);
        }
    }
}
