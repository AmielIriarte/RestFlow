using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    /// <summary>
    /// Persistencia XML de bitacora.
    /// </summary>
    public class BitacoraMPP
    {
        private static readonly HashSet<string> AccionesPermitidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LOGIN",
            "LOGOUT",
            "BACKUP",
            "RESTORE"
        };

        private readonly XmlRepository<BitacoraBE> _repository;

        public BitacoraMPP()
        {
            _repository = new XmlRepository<BitacoraBE>();
        }

        public void RegistrarEvento(string accion, string detalle, int usuarioId)
        {
            if (!EsAccionPermitida(accion))
                return;

            var eventos = ObtenerEventosPermitidos();
            var evento = new BitacoraBE
            {
                Id = eventos.Count == 0 ? 1 : eventos.Max(b => b.Id) + 1,
                FechaHora = DateTime.Now,
                Accion = accion,
                Detalle = detalle,
                UsuarioId = usuarioId.ToString()
            };

            eventos.Add(evento);
            _repository.SaveAll(eventos);
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            return ObtenerEventosPermitidos();
        }

        public List<BitacoraBE> ObtenerPorAccion(string accion)
        {
            if (!EsAccionPermitida(accion))
                return new List<BitacoraBE>();

            return ObtenerEventosPermitidos()
                .Where(b => string.Equals(b.Accion, accion, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<BitacoraBE> ObtenerPorUsuario(int usuarioId)
        {
            return ObtenerEventosPermitidos()
                .Where(b => b.UsuarioId == usuarioId.ToString())
                .ToList();
        }

        public List<BitacoraBE> ObtenerPorFechas(DateTime desde, DateTime hasta)
        {
            return ObtenerEventosPermitidos()
                .Where(b => b.FechaHora >= desde && b.FechaHora <= hasta)
                .OrderByDescending(b => b.FechaHora)
                .ToList();
        }

        public void LimpiarEventosAntiguos(int diasAntiguedad)
        {
            var fecha = DateTime.Now.AddDays(-diasAntiguedad);
            var eventosVigentes = ObtenerEventosPermitidos()
                .Where(b => b.FechaHora >= fecha)
                .ToList();

            _repository.SaveAll(eventosVigentes);
        }

        private List<BitacoraBE> ObtenerEventosPermitidos()
        {
            var eventos = _repository.GetAll();
            var filtrados = eventos
                .Where(b => EsAccionPermitida(b.Accion))
                .ToList();

            if (filtrados.Count != eventos.Count)
                _repository.SaveAll(filtrados);

            return filtrados;
        }

        private static bool EsAccionPermitida(string accion)
        {
            return !string.IsNullOrWhiteSpace(accion) && AccionesPermitidas.Contains(accion);
        }
    }
}
