using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BE;
using Services;

namespace BLL
{
    /// <summary>
    /// Capa de logica de negocio para gestion de backups.
    /// Coordina la creacion, restauracion y limpieza de respaldos del sistema.
    /// </summary>
    public class BackupBLL
    {
        private readonly string _repoDir;
        private readonly string _backupDir;
        private BitacoraBLL _bitacoraMPP = new BitacoraBLL();

        public BackupBLL()
        {
            _repoDir = DirectoryManager.ObtenerDirRepositorio();
            _backupDir = DirectoryManager.ObtenerDirBackup();

            // Creo el directorio si no existe
            if (!Directory.Exists(_backupDir))
                Directory.CreateDirectory(_backupDir);
        }

        /// <summary>
        /// Crea un nuevo backup de los archivos XML del sistema.
        /// </summary>
        public BackupBE CrearBackup(UsuarioBE usuario, string descripcion = "")
        {
            try
            {
                // Creo el directorio de backup
                var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var nombreCarpetaBackup = $"backup_{fechaActual}";
                var rutaBackup = Path.Combine(_backupDir, nombreCarpetaBackup);
                Directory.CreateDirectory(rutaBackup);

                // Obtengo todos los archivos XML del repositorio
                var archivosXml = Directory.GetFiles(_repoDir, "*.xml");
                if (archivosXml.Length == 0)
                    throw new Exception("No se encontraron archivos XML en el respositorio para respaldar");

                // Copio cada archivo XML al directorio de backup
                foreach (var xmlFile in archivosXml)
                {
                    var nombreArchivo = Path.GetFileName(xmlFile);
                    var rutaDestino = Path.Combine(rutaBackup, nombreArchivo);
                    File.Copy(xmlFile, rutaDestino, true);
                }

                // Creo un archivo de informacion del backup
                CrearArchivoInfoBackup(rutaBackup, descripcion, archivosXml);
                // Registro el Backup en la bitacora
                _bitacoraMPP.RegistrarBackup(usuario.Id, rutaBackup);

                return new BackupBE
                {
                    Id = nombreCarpetaBackup,
                    Nombre = nombreCarpetaBackup,
                    FechaCreacion = DateTime.Now,
                    Descripcion = descripcion ?? string.Empty,
                    CantidadArchivos = archivosXml.Length,
                    TamanioTotal = archivosXml.Sum(f => new FileInfo(f).Length)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el backup: {ex.Message}", ex);
            }
        }

        private static void CrearArchivoInfoBackup(string rutaBackup, string descripcion, string[] archivosXml)
        {
            string nombreArchivo = Path.Combine(rutaBackup, "backup_info.txt");
            string contenido = $"Backup creado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                              $"Descripcion: {descripcion}\n" +
                              $"Archivos respaldados: {archivosXml.Length}\n" +
                              "Archivos:\n";

            // Armo el contenido con la lista de archivos respaldados
            foreach (string archivo in archivosXml)
            {
                var info = new FileInfo(archivo);
                contenido += $" - {Path.GetFileName(archivo)} ({info.Length} bytes)\n";
            }

            File.WriteAllText(nombreArchivo, contenido);
        }

        public List<BackupBE> ObtenerBackups()
        {
            try
            {
                var backups = new List<BackupBE>();

                if (!Directory.Exists(_backupDir))
                    return backups;

                // Recorro cada carpeta de backup y obtengo la info de cada uno
                foreach (string carpetaBackup in Directory.GetDirectories(_backupDir).OrderByDescending(x => x))
                {
                    try
                    {
                        // Obtengo la informacion de la carpeta de backup
                        string nombreCarpeta = Path.GetFileName(carpetaBackup);
                        var infoCarpeta = new DirectoryInfo(carpetaBackup);
                        var archivosXml = Directory.GetFiles(carpetaBackup, "*.xml");
                        var tamanioTotal = archivosXml.Sum(f => new FileInfo(f).Length);
                        // Leo el archivo de informacion del backup si existe
                        string infoArchivos = Path.Combine(carpetaBackup, "backup_info.txt");
                        var infoContenido = File.Exists(infoArchivos) ? File.ReadAllText(infoArchivos) : string.Empty;

                        backups.Add(new BackupBE
                        {
                            Id = nombreCarpeta,
                            Nombre = nombreCarpeta,
                            FechaCreacion = infoCarpeta.CreationTime,
                            Descripcion = ExtraerDescripcion(infoContenido),
                            CantidadArchivos = archivosXml.Length,
                            TamanioTotal = tamanioTotal
                        });
                    }
                    catch (Exception)
                    { // Continuo con el siguiente backup en caso de error
                        continue;
                    }
                }

                return backups;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener backups: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Restauro un backup especifico
        /// </summary>
        ///  <param name="nombreBackup"></param>
        ///  <exception cref="Exception"></exception>
        public void RestaurarBackup(UsuarioBE usuario, string nombreBackup)
        {
            try
            {
                // Obtengo el directorio del backup a restaurar y valido que exista y tenga archivos XML
                string rutaBackup = Path.Combine(_backupDir, nombreBackup);

                if (!Directory.Exists(rutaBackup))
                    throw new Exception($"El backup '{nombreBackup}' no existe en el repositorio.");

                // Valido que el backup contenga archivos XML
                var archivosBackup = Directory.GetFiles(rutaBackup, "*.xml");
                if (archivosBackup.Length == 0)
                    throw new Exception("El backup no contiene archivos XML para restaurar.");

                foreach (var archivoBackup in archivosBackup)
                {
                    var nombreArchivo = Path.GetFileName(archivoBackup);
                    var archivoDestino = Path.Combine(_repoDir, nombreArchivo);
                    File.Copy(archivoBackup, archivoDestino, true);
                }

                // Registro la restauracion en la bitacora
                _bitacoraMPP.RegistrarRestore(usuario.Id, rutaBackup);

                // Inicializo el sistema para que cargue los datos restaurados
                new InicializadorSistemaBLL().InicializarSistema();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al restaurar el backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Restaura los datos de prueba del sistema desde la carpeta sample_data.
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void RestaurarDatosDePrueba(UsuarioBE usuario)
        {
            // Obtengo la ruta de la carpeta sample_data
            var dirSampleData = DirectoryManager.ObtenerDirDatosEjemplo();

            AsegurarDatosDePruebaDisponibles(dirSampleData);

            Directory.CreateDirectory(_repoDir);

            // Creo un backup automatico antes de restaurar los datos de prueba si hay archivos XML en el repositorio
            try
            {
                if (Directory.GetFiles(_repoDir, "*.xml").Length > 0)
                {
                    CrearBackup(usuario, "Backup automatico antes de restaurar datos de prueba");
                }
                    
            }
            catch (Exception)
            {
                // Si no se puede respaldar, la restauracion de sample_data continua igual
            }

            // Copio los archivos XML de sample_data al repositorio
            foreach (var archivo in Directory.GetFiles(dirSampleData, "*.xml"))
            {
                var destino = Path.Combine(_repoDir, Path.GetFileName(archivo));
                File.Copy(archivo, destino, true);
            }
            // Registro el Restore de datos de prueba en la bitacora
            _bitacoraMPP.RegistrarRestore(usuario.Id, dirSampleData);

            new InicializadorSistemaBLL().InicializarSistema();
        }

        /// <summary>
        /// Asegura que los datos de prueba estén disponibles en la carpeta sample_data
        /// </summary>
        /// <param name="dirSampleData"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void AsegurarDatosDePruebaDisponibles(string dirSampleData)
        {
            try
            {
                new GeneradorDatosPruebaBLL().AsegurarDatosDisponibles(dirSampleData);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo generar la carpeta sample_data con los datos de prueba.", ex);
            }
        }

        /// <summary>
        /// Elimina un backup especifico del sistema.
        /// </summary>
        /// <param name="nombreBackup"></param>
        /// <exception cref="Exception"></exception>
        public void EliminarBackup(string nombreBackup)
        {
            try
            {
                string rutaBackup = Path.Combine(_backupDir, nombreBackup);

                if (!Directory.Exists(rutaBackup))
                {
                    throw new Exception($"El backup '{nombreBackup}' no existe");
                }

                Directory.Delete(rutaBackup, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Extrae la descripcion del backup desde el contenido del archivo de info
        /// </summary>
        /// <param name="contenido"></param>
        /// <returns></returns>
        private static string ExtraerDescripcion(string contenido)
        {
            if (contenido == null) return string.Empty;

            string[] separador = new string[] { "\n" };
            foreach (var linea in (contenido).Split(separador, StringSplitOptions.None))
            {
                if (linea.StartsWith("Descripcion:", StringComparison.OrdinalIgnoreCase))
                    return linea.Replace("Descripcion:", string.Empty).Trim();
            }

            return string.Empty;
        }

    }
}
