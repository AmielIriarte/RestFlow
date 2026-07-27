using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class MesaBLL
    {
        private readonly MesaMPP _mesaMPP;
        private readonly UsuarioMPP _usuarioMPP;

        public MesaBLL()
        {
            _mesaMPP = new MesaMPP();
            _usuarioMPP = new UsuarioMPP();
        }

        public List<MesaBE> ObtenerTodas()
        {
            return _mesaMPP.ObtenerTodos();
        }

        public List<MesaBE> ObtenerDisponibles(int capacidadMinima)
        {
            return _mesaMPP.ObtenerTodos()
                .Where(m => m.Habilitada
                    && string.Equals(m.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase)
                    && m.Capacidad >= capacidadMinima)
                .ToList();
        }

        public MesaBE ObtenerPorId(int mesaId)
        {
            return _mesaMPP.ObtenerPorId(mesaId);
        }

        public void CrearMesa(MesaBE mesa, int usuarioId)
        {
            ValidarMesa(mesa);

            var ultimoNumero = _mesaMPP.ObtenerTodos()
                .Select(m => m.NroMesa)
                .DefaultIfEmpty(0)
                .Max();
            mesa.Id = 0;
            mesa.NroMesa = ultimoNumero + 1;
            mesa.Estado = MesaBE.EstadoLibre;
            mesa.Mozo = null;

            _mesaMPP.Crear(mesa);
        }

        public void ActualizarMesa(MesaBE mesa, int usuarioId)
        {
            ValidarMesa(mesa);

            var actual = _mesaMPP.ObtenerPorId(mesa.Id);
            if (actual == null)
                throw new InvalidOperationException("Mesa no encontrada.");
            if (!mesa.Habilitada
                && !string.Equals(actual.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Solo se puede deshabilitar una mesa libre.");

            mesa.NroMesa = actual.NroMesa;
            mesa.Estado = actual.Estado;
            mesa.Mozo = actual.Mozo;

            _mesaMPP.Actualizar(mesa);
        }

        public void ActualizarEstado(int mesaId, string estado)
        {
            ActualizarEstado(mesaId, estado, 0);
        }

        public void ActualizarEstado(int mesaId, string estado, int usuarioId)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId);
            if (mesa == null) return;
            if (!EsEstadoOperativoValido(estado))
                throw new InvalidOperationException("Estado operativo de mesa invÃ¡lido.");
            if (!mesa.Habilitada && !string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La mesa estÃ¡ deshabilitada.");

            mesa.Estado = estado;
            if (string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                mesa.Mozo = null;
            _mesaMPP.Actualizar(mesa);

        }

        public void AsignarMozo(int mesaId, UsuarioBE mozo, int usuarioId)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId);
            if (mesa == null)
                throw new InvalidOperationException("Mesa no encontrada.");
            if (!mesa.Habilitada)
                throw new InvalidOperationException("La mesa estÃ¡ deshabilitada.");
            if (!string.Equals(mesa.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La mesa no estÃ¡ libre.");

            var mozoReferencia = UsuarioBLL.CrearReferencia(mozo) ?? CrearReferenciaUsuario(usuarioId);
            if (mozoReferencia == null || mozoReferencia.Id <= 0)
                throw new InvalidOperationException("Mozo invÃ¡lido.");

            mesa.Mozo = mozoReferencia;
            mesa.Estado = MesaBE.EstadoOcupada;
            _mesaMPP.Actualizar(mesa);
        }

        private static void ValidarMesa(MesaBE mesa)
        {
            if (mesa == null)
                throw new InvalidOperationException("Mesa invalida.");

            if (mesa.Capacidad <= 0)
                throw new InvalidOperationException("Capacidad invalida.");

            mesa.Comentarios = (mesa.Comentarios ?? string.Empty).Trim();
            if (mesa.Comentarios.Length > 500)
                throw new InvalidOperationException("Los comentarios no pueden superar los 500 caracteres.");
        }

        private static bool EsEstadoOperativoValido(string estado)
        {
            return string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, MesaBE.EstadoOcupada, StringComparison.OrdinalIgnoreCase);
        }

        private UsuarioBE CrearReferenciaUsuario(int usuarioId)
        {
            return UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
        }
    }
}
