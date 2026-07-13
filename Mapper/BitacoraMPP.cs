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
        // Set de acciones que se pueden registrar en la bitácora
        private static readonly HashSet<string> _acciones = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LOGIN",
            "LOGOUT",
            "BACKUP",
            "RESTORE"
        };

        private readonly XmlManager<BitacoraBE> _repository;

        public BitacoraMPP()
        {
            _repository = new XmlManager<BitacoraBE>();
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
            _repository.GuardarTodos(eventos);
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            return ObtenerEventosPermitidos();
        }

        private List<BitacoraBE> ObtenerEventosPermitidos()
        {
            var eventos = _repository.ObtenerTodos();
            var filtrados = eventos
                .Where(b => EsAccionPermitida(b.Accion))
                .ToList();

            if (filtrados.Count != eventos.Count)
                _repository.GuardarTodos(filtrados);

            return filtrados;
        }

        private static bool EsAccionPermitida(string accion)
        {
            return !string.IsNullOrWhiteSpace(accion) && _acciones.Contains(accion);
        }
    }
}
