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
        private static readonly List<string> _acciones = new List<string>()
        {
            "LOGIN",
            "LOGOUT",
            "BACKUP",
            "RESTORE"
        };

        private readonly IXmlRepoService<BitacoraBE> _repo;

        public BitacoraMPP()
        {
            _repo = new XmlRepoService<BitacoraBE>();
        }

        public void RegistrarEvento(string accion, string detalle, int usuarioId)
        {
            if (EsAccionPermitida(accion))
            {
                List<BitacoraBE> eventos = ObtenerEventosPermitidos();
                BitacoraBE evento = new BitacoraBE
                {
                    Id = eventos.Count == 0 ? 1 : eventos.Max(b => b.Id) + 1,
                    FechaHora = DateTime.Now,
                    Accion = accion,
                    Detalle = detalle,
                    UsuarioId = usuarioId.ToString()
                };

                eventos.Add(evento);
                _repo.GuardarTodos(eventos);
            }
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            return ObtenerEventosPermitidos();
        }

        private List<BitacoraBE> ObtenerEventosPermitidos()
        {
            List<BitacoraBE> eventos = _repo.ObtenerTodos();
            List<BitacoraBE> filtrados = eventos.Where(b => EsAccionPermitida(b.Accion)).ToList();

            if (filtrados.Count != eventos.Count)
            {
                _repo.GuardarTodos(filtrados);
            }

            return filtrados;
        }

        private static bool EsAccionPermitida(string accion)
        {
            return !string.IsNullOrWhiteSpace(accion) && _acciones.Contains(accion, StringComparer.OrdinalIgnoreCase);
        }
    }
}
