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
        {   // Devuelve todas las mesas habilitadas y libres con capacidad mayor o igual a la capacidad mínima dada
            return _mesaMPP.ObtenerTodos().Where(
                m => m.Habilitada && string.Equals(
                    m.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase) 
                && m.Capacidad >= capacidadMinima).ToList();
        }

        public MesaBE ObtenerPorId(int mesaId)
        {
            return _mesaMPP.ObtenerPorId(mesaId);
        }

        /// <summary>
        /// Crea una nueva mesa en el sistema. Asigna un número único de mesa y setea su estado como "Libre".
        /// La mesa se crea sin mozo asignado.
        /// </summary>
        /// <param name="mesa"></param>
        /// <param name="usuarioId"></param>
        public void CrearMesa(MesaBE mesa, int usuarioId)
        {
            ValidarMesa(mesa);

            var ultimoNumero = _mesaMPP.ObtenerTodos().Select(
                m => m.NroMesa).DefaultIfEmpty(0).Max();
            mesa.Id = 0;
            mesa.NroMesa = ultimoNumero + 1;
            mesa.Estado = MesaBE.EstadoLibre;
            mesa.Mozo = null;

            _mesaMPP.Crear(mesa);
        }

        /// <summary>
        /// Actualiza los datos de una mesa existente. Solo se pueden actualizar la capacidad, comentarios y habilitación
        /// </summary>
        /// <param name="mesa"></param>
        /// <param name="usuarioId"></param>
        /// <exception cref="InvalidOperationException"></exception>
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

        /// <summary>
        /// Actualiza el estado operativo de una mesa. Solo se permiten los estados "Libre" y "Ocupada"
        /// </summary>
        /// <param name="mesaId"></param>
        /// <param name="estado"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void ActualizarEstado(MesaBE mesaId, string estado)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId.Id);
            if (mesa == null) return;

            // Si el estado es inválido, o si está deshabilitada y se quería cambiar a un estado que no sea "Libre", lanza excepción
            if (!ValidarEstado(estado))
            {
                throw new InvalidOperationException("Estado operativo de mesa inválido.");
            }
            if (!mesa.Habilitada && !string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("La mesa está deshabilitada.");
            }

            mesa.Estado = estado;
            if (string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
            {
                mesa.Mozo = null;
            }
            _mesaMPP.Actualizar(mesa);

        }

        public void AsignarMozo(int mesaId, UsuarioBE mozo, int usuarioId)
        {
            var mesa = _mesaMPP.ObtenerPorId(mesaId);
            if (mesa == null)
                throw new InvalidOperationException("Mesa no encontrada.");
            if (!mesa.Habilitada)
                throw new InvalidOperationException("La mesa está deshabilitada.");
            if (!string.Equals(mesa.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La mesa no está libre.");

            // Si el mozo no tiene Id, se intenta crear una referencia a partir del usuarioId dado
            var mozoReferenciado = UsuarioBLL.CrearReferencia(mozo);
            if (mozoReferenciado == null)
            {
                mozoReferenciado = UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
            }
            // Validar Id del mozo
            if (mozoReferenciado == null || mozoReferenciado.Id <= 0)
                throw new InvalidOperationException("Mozo inválido.");

            // Asigno el mozo y cambio el estado de la mesa a "Ocupada"
            mesa.Mozo = mozoReferenciado;
            mesa.Estado = MesaBE.EstadoOcupada;
            _mesaMPP.Actualizar(mesa);
        }

        /// <summary>
        /// Valida los datos de una mesa
        /// </summary>
        /// <param name="mesa"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void ValidarMesa(MesaBE mesa)
        {
            if (mesa == null)
                throw new InvalidOperationException("Mesa invalida.");

            if (mesa.Capacidad <= 0)
                throw new InvalidOperationException("Capacidad invalida.");

            mesa.Comentarios = (mesa.Comentarios ?? string.Empty).Trim();
            if (mesa.Comentarios.Length > 250)
                throw new InvalidOperationException("Los comentarios no pueden superar los 250 caracteres.");
        }

        private static bool ValidarEstado(string estado)
        {   // Valida que el estado de la mesa sea "Libre" u "Ocupada"
            return string.Equals(estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, MesaBE.EstadoOcupada, StringComparison.OrdinalIgnoreCase);
        }
    }
}
