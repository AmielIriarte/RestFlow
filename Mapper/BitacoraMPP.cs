using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    /// <summary>
    /// Mapper para persistencia de Bitácora en XML.
    /// Gestiona el registro de eventos del sistema.
    /// </summary>
    public class BitacoraMPP
    {
        private readonly XmlRepository<BitacoraBE> _repository;

        public BitacoraMPP()
        {
            _repository = new XmlRepository<BitacoraBE>();
        }

        /// <summary>
        /// Registra un evento en la bitácora.
        /// </summary>
        public void RegistrarEvento(string accion, string detalle, int usuarioId)
        {
            var evento = new BitacoraBE
            {
                Id = ObtenerUltimoId() + 1,
                FechaHora = DateTime.Now,
                Accion = accion,
                Detalle = detalle,
                UsuarioId = usuarioId.ToString()
            };

            _repository.Add(evento);
        }

        /// <summary>
        /// Obtiene todos los eventos de la bitácora.
        /// </summary>
        public List<BitacoraBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Obtiene eventos filtrando por acción.
        /// </summary>
        public List<BitacoraBE> ObtenerPorAccion(string accion)
        {
            return _repository.GetAll().Where(b => b.Accion == accion).ToList();
        }

        /// <summary>
        /// Obtiene eventos de un usuario específico.
        /// </summary>
        public List<BitacoraBE> ObtenerPorUsuario(int usuarioId)
        {
            return _repository.GetAll().Where(b => b.UsuarioId == usuarioId.ToString()).ToList();
        }

        /// <summary>
        /// Obtiene eventos en un rango de fechas.
        /// </summary>
        public List<BitacoraBE> ObtenerPorFechas(DateTime desde, DateTime hasta)
        {
            return _repository.GetAll()
                .Where(b => b.FechaHora >= desde && b.FechaHora <= hasta)
                .OrderByDescending(b => b.FechaHora)
                .ToList();
        }

        /// <summary>
        /// Obtiene el Último ID registrado en bitácora.
        /// </summary>
        private int ObtenerUltimoId()
        {
            var eventos = _repository.GetAll();
            return eventos.Count == 0 ? 0 : eventos.Max(b => b.Id);
        }

        /// <summary>
        /// Limpia eventos antiguos (opcional para mantenimiento).
        /// </summary>
        public void LimpiarEventosAntiguos(int diasAntiguedad)
        {
            var fecha = DateTime.Now.AddDays(-diasAntiguedad);
            var eventosAEliminar = _repository.GetAll().Where(b => b.FechaHora < fecha).ToList();

            foreach (var evento in eventosAEliminar)
            {
                _repository.Delete(evento.Id);
            }
        }
    }
}
