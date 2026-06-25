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
        private readonly BitacoraBLL _bitacoraBLL;

        public MesaBLL()
        {
            _mesaMPP = new MesaMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public List<MesaBE> ObtenerTodas()
        {
            return _mesaMPP.ObtenerTodos();
        }

        public List<MesaBE> ObtenerDisponibles(int capacidadMinima)
        {
            return _mesaMPP.ObtenerTodos()
                .Where(m => m.Estado != MesaBE.EstadoOcupada && m.Estado != MesaBE.EstadoReservada && m.Capacidad >= capacidadMinima)
                .ToList();
        }

        public MesaBE ObtenerPorId(int mesaId)
        {
            return _mesaMPP.ObtenerPorId(mesaId);
        }

        public void CrearMesa(MesaBE mesa, int usuarioId)
        {
            ValidarMesa(mesa);

            if (ExisteNumeroMesa(mesa.NroMesa, mesa.Id))
                throw new InvalidOperationException("Ya existe una mesa con ese numero.");

            if (string.IsNullOrWhiteSpace(mesa.Estado))
                mesa.Estado = MesaBE.EstadoLibre;

            _mesaMPP.Crear(mesa);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Mesa", $"Mesa {mesa.NroMesa} creada");
        }

        public void ActualizarMesa(MesaBE mesa, int usuarioId)
        {
            ValidarMesa(mesa);

            if (ExisteNumeroMesa(mesa.NroMesa, mesa.Id))
                throw new InvalidOperationException("Ya existe una mesa con ese numero.");

            _mesaMPP.Actualizar(mesa);
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Mesa", $"Mesa {mesa.NroMesa} actualizada");
        }

        public void ActualizarEstado(int mesaId, string estado)
        {
            ActualizarEstado(mesaId, estado, 0);
        }

        public void ActualizarEstado(int mesaId, string estado, int usuarioId)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId);
            if (mesa == null) return;

            mesa.Estado = estado;
            _mesaMPP.Actualizar(mesa);

            if (usuarioId > 0)
                _bitacoraBLL.RegistrarModificacion(usuarioId, "Mesa", $"Mesa {mesa.NroMesa} cambio a {estado}");
        }

        private static void ValidarMesa(MesaBE mesa)
        {
            if (mesa == null)
                throw new InvalidOperationException("Mesa invalida.");

            if (mesa.NroMesa <= 0)
                throw new InvalidOperationException("Numero de mesa invalido.");

            if (mesa.Capacidad <= 0)
                throw new InvalidOperationException("Capacidad invalida.");
        }

        private bool ExisteNumeroMesa(int nroMesa, int idActual)
        {
            return _mesaMPP.ObtenerTodos()
                .Any(m => m.NroMesa == nroMesa && m.Id != idActual);
        }
    }
}
