using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlBitacora
    {
        private readonly BitacoraBLL _bitacoraBLL;

        public CtrlBitacora()
        {
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            // Devuelvo los eventos de la bitácora ordenados por fecha de más reciente a más antiguo
            return _bitacoraBLL.ObtenerTodos().OrderByDescending(b => b.FechaHora).ToList();
        }

        public List<string> ObtenerAcciones()
        {
            // Obtengo las acciones distintas de la bitácora (en orden alfabético)
            return ObtenerTodos()
                .Select(b => b.Accion)
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct()
                .OrderBy(a => a)
                .ToList();
        }

        /// <summary>
        /// Filtra los eventos de la bitácora según los parámetros especificados.
        /// </summary>
        /// <param name="accion"></param>
        /// <param name="usuarioId"></param>
        /// <param name="desde"></param>
        /// <param name="hasta"></param>
        /// <returns></returns>
        public List<BitacoraBE> Filtrar(string accion, string usuarioId, DateTime desde, DateTime hasta)
        {
            var hastaFinDia = hasta.Date.AddDays(1).AddTicks(-1);

            return _bitacoraBLL.ObtenerTodos().Where(
                b => (b.FechaHora >= desde.Date && b.FechaHora <= hastaFinDia)
                && (string.IsNullOrWhiteSpace(accion) || accion == "Todas" || b.Accion == accion)
                && (string.IsNullOrWhiteSpace(usuarioId) || b.UsuarioId == usuarioId.Trim()))
                .OrderByDescending(b => b.FechaHora)
                .ToList();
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

            CsvExportador.Guardar(ruta, filas);
        }
    }
}
