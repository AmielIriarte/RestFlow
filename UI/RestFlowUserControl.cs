using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace UI
{
    /// <summary>
    /// Clase base comun para los UserControl de la aplicacion.
    /// Aplica estilos, ayuda con permisos y conserva utilidades compartidas de grillas.
    /// </summary>
    public class RestFlowUserControl : UserControl
    {
        private static readonly ConditionalWeakTable<DataGridView, EstadoOrdenGrilla> OrdenesGrilla =
            new ConditionalWeakTable<DataGridView, EstadoOrdenGrilla>();

        public static void ConfigurarForm(MaterialForm form)
        {   // Configuro el formulario con MaterialSkin
            var skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(form);
            skinManager.Theme = RestFlowTheme.Tema;
            skinManager.ColorScheme = RestFlowTheme.ColorScheme;
            form.ShowIcon = false;

            AplicarEstilosFormulario(form);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Aplico estilos a los controles del UserControl cada vez que se carga
            AplicarEstilos(this.Controls);
        }

        protected override Point ScrollToControl(Control activeControl)
        {
            // Mantengo la posición para evitar el autoscroll al tocar un control
            return DisplayRectangle.Location;
        }

        public static void AplicarEstilosFormulario(MaterialForm form)
        {
            form.BackColor = RestFlowTheme.FormBackColor;
            AplicarEstilos(form.Controls);
        }

        public static void MsgError(string titulo, string msj)
        {   // Método en común para mostrar un mensaje de error
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void MsgInfo(string titulo, string msj)
        {   // Método en común para mostrar un mensaje de información
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MsgAlerta(string titulo, string msj)
        {   // Método en común para mostrar un mensaje de alerta
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Aplica estilos a los controles de un formulario, según el tipo de control y sus tags
        /// </summary>
        /// <param name="controles"></param>
        private static void AplicarEstilos(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                control.Font = ConfigurarFuente(control);

                switch (control)
                {
                    case DataGridView dgv:
                        ConfigurarGrilla(dgv);
                        break;
                    case MaterialButton button:
                        // Configuro el tipo y densidad de los botones
                        button.Density = RestFlowTheme.ButtonDensity;
                        break;
                    case MaterialComboBox combo:
                        // Configuro el tamaño de los combos
                        combo.UseTallSize = false;
                        break;
                    case TextBoxBase textBox:
                        ConfigurarTextBox(textBox);
                        break;
                    case TreeView treeView:
                        treeView.ForeColor = RestFlowTheme.ColorTexto;
                        break;
                    case NumericUpDown numeric:
                        ConfigurarNumeric(numeric);
                        break;
                    case DateTimePicker datePicker:
                        ConfigurarDateTime(datePicker);
                        break;
                }

                if (control.HasChildren)
                    AplicarEstilos(control.Controls);
            }
        }

        private static bool EsTituloPrincipal(Control control)
        {
            var nombre = control.Name ?? string.Empty;
            return nombre.IndexOf("Titulo", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Configura la fuente de un control según su tag o nombre, usando las fuentes definidas en el sistema
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        private static Font ConfigurarFuente(Control control)
        {
            if (TieneTag(control, "WelcomeName"))
            {
                return RestFlowTheme.NameFontBienvenida;
            }

            if (TieneTag(control, "WelcomeText"))
            {
                return RestFlowTheme.TextFontBienvenida;
            }

            if (EsTituloPrincipal(control))
            {
                return RestFlowTheme.FontTitulo;
            }

            return RestFlowTheme.FontControl;
        }

        private static bool TieneTag(Control control, string valor)
        {   // Evalúa si el control tiene un tag con el valor especificado, ignorando mayúsculas y minúsculas
            return string.Equals(control.Tag as string, valor, StringComparison.OrdinalIgnoreCase);
        }

        // Configuro los controles para que tengan el mismo estilo
        private static void ConfigurarTextBox(TextBoxBase textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = RestFlowTheme.BackColorInput;
            textBox.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarNumeric(NumericUpDown numeric)
        {
            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = RestFlowTheme.BackColorInput;
            numeric.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarDateTime(DateTimePicker datePicker)
        {
            datePicker.BackColor = RestFlowTheme.BackColorInput;
            datePicker.ForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarTitleBackColor = RestFlowTheme.BackColorDGVHeader;
            datePicker.CalendarTitleForeColor = Color.White;
        }

        internal static void ConfigurarGrilla(DataGridView dgv)
        {
            // Configuro eventos para mantener el orden de las columnas al cambiar el DataSource
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
            dgv.ColumnHeaderMouseClick -= Dgv_ColumnHeaderMouseClick;
            dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Solo una selección
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            // Permitir scroll horizontal y vertical
            dgv.ScrollBars = ScrollBars.Both;
            // No mostrar encabezado de fila
            dgv.RowHeadersVisible = false;
            // No permitir redimensionar filas, pero sí columnas
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = true;
            // Configuro el estilo de los encabezados
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.LightGray;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RestFlowTheme.BackColorDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = RestFlowTheme.BackColorDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = RestFlowTheme.FontDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersHeight = 30;
            // Configuro el estilo de las filas
            dgv.Font = RestFlowTheme.FontControl;
            dgv.DefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.RowsDefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.AlternatingRowsDefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.DefaultCellStyle.ForeColor = RestFlowTheme.ColorTexto;
            dgv.DefaultCellStyle.SelectionBackColor = RestFlowTheme.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = RestFlowTheme.ColorTexto;
            dgv.GridColor = Color.LightGray;
            // Configuro el modo de edición para que no se pueda editar directamente en la grilla
            dgv.EditMode = DataGridViewEditMode.EditProgrammatically;

            // Configuro las columnas para que tengan un ancho mínimo
            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.MinimumWidth = 60;
                columna.Resizable = DataGridViewTriState.True;
                columna.SortMode = columna is DataGridViewButtonColumn || columna is DataGridViewImageColumn
                    ? DataGridViewColumnSortMode.NotSortable
                    : DataGridViewColumnSortMode.Programmatic;
                columna.HeaderCell.Style.BackColor = RestFlowTheme.BackColorDGVHeader;
                columna.HeaderCell.Style.ForeColor = Color.White;
                columna.HeaderCell.Style.SelectionBackColor = RestFlowTheme.BackColorDGVHeader;
                columna.HeaderCell.Style.SelectionForeColor = Color.White;
                columna.HeaderCell.Style.Font = RestFlowTheme.FontDGVHeader;
                columna.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            }
            // Ajusto el ancho de las columnas al contenido
            AjustarColumnasAlContenido(dgv);
        }

        private static void AjustarColumnasAlContenido(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0)
            {
                return;
            }
            // Ajusto el ancho de las columnas al contenido, pero no menor al ancho mínimo
            dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            // Reaplico el ancho mínimo y la capacidad de redimensionar
            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.Width = Math.Max(columna.MinimumWidth, columna.Width);
                columna.Resizable = DataGridViewTriState.True;
            }
        }

        private static void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {   // Cuando se completa el binding de datos, reaplico la configuración de la grilla para mantener el orden de las columnas
            if (sender is DataGridView dgv)
            {
                ConfigurarGrilla(dgv);
            }
        }

        /// <summary>
        /// Maneja el evento de click en el encabezado de columna para ordenar la grilla, alternando entre ascendente y descendente.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void Dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {   // Evalúo que el sender sea un DGV y que el índice de columna sea válido
            if (sender is not DataGridView dgv || e.ColumnIndex < 0 || e.ColumnIndex >= dgv.Columns.Count)
            {
                return;
            }

            // Si la columna no es ordenable, no hago nada
            var columna = dgv.Columns[e.ColumnIndex];
            if (columna.SortMode == DataGridViewColumnSortMode.NotSortable)
            {
                return;
            }

            // Obtengo el estado de orden actual de la grilla y determino la dirección de ordenamiento
            var estado = OrdenesGrilla.GetOrCreateValue(dgv);
            var claveColumna = ObtenerClaveColumna(columna);

            // Si la columna es la misma que la última ordenada, alterno la dirección de ordenamiento
            ListSortDirection direccion;
            if (estado.ClaveColumna == claveColumna && 
                estado.Direccion == ListSortDirection.Ascending)
            {
                direccion = ListSortDirection.Descending;
            } else
            {
                direccion = ListSortDirection.Ascending;
            }

            OrdenarGrilla(dgv, columna, direccion);
            estado.ClaveColumna = claveColumna;
            estado.Direccion = direccion;
        }

        /// <summary>
        /// Reaplica el orden de la grilla según el estado guardado en OrdenesGrilla, si existe
        /// </summary>
        /// <param name="dgv"></param>
        internal static void ReaplicarOrden(DataGridView dgv)
        {
            if (!OrdenesGrilla.TryGetValue(dgv, out var estado)
                || string.IsNullOrWhiteSpace(estado.ClaveColumna))
                return;

            var columna = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(
                c => ObtenerClaveColumna(c) == estado.ClaveColumna);
            if (columna != null)
            {
                OrdenarGrilla(dgv, columna, estado.Direccion);
            }
        }

        /// <summary>
        /// Ordeno la grilla por la columna especificada y en la dirección definida, manteniendo el ancho de las columnas
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="columna"></param>
        /// <param name="direccion"></param>
        private static void OrdenarGrilla(DataGridView dgv, DataGridViewColumn columna, ListSortDirection direccion)
        {
            var anchos = dgv.Columns.Cast<DataGridViewColumn>().Select(c => c.Width).ToArray();

            // Si la grilla no tiene DataSource, uso el método Sort de DataGridView
            if (dgv.DataSource == null)
            {
                dgv.Sort(columna, direccion);
            }
            else
            {   // Si la grilla tiene DataSource, ordeno la lista de objetos y la vuelvo a asignar al DataSource
                var bindingSource = dgv.DataSource as BindingSource;
                IEnumerable origen;
                if (bindingSource != null)
                {
                    origen = bindingSource.List;
                } else
                {
                    origen = dgv.DataSource as IEnumerable;
                }

                if (origen == null) return;

                var elementos = origen.Cast<object>().ToList();
                if (elementos.Count > 0)
                {   // Obtengo la propiedad de la columna por su DataPropertyName
                    var propiedad = TypeDescriptor.GetProperties(elementos[0]).Find(
                        columna.DataPropertyName, true);
                    if (propiedad == null) return;

                    // Ordeno la lista de elementos por la propiedad y la dirección
                    elementos.Sort((izquierda, derecha) =>
                    {
                        var valorIzquierdo = propiedad.GetValue(izquierda);
                        var valorDerecho = propiedad.GetValue(derecha);
                        if (direccion == ListSortDirection.Ascending)
                            return CompararValores(valorIzquierdo, valorDerecho);
                        else
                            return CompararValores(valorDerecho, valorIzquierdo);
                    });

                    // Creo una lista tipada del tipo de los elementos y la asigno al DataSource
                    var listaOrdenada = CrearListaTipada(elementos[0].GetType(), elementos);
                    if (bindingSource != null)
                        bindingSource.DataSource = listaOrdenada;
                    else
                        dgv.DataSource = listaOrdenada;
                }
            }

            // Reaplico el ancho de las columnas para que no se modifique al ordenar
            for (var indice = 0; indice < dgv.Columns.Count && indice < anchos.Length; indice++)
            {
                dgv.Columns[indice].Width = anchos[indice];
            }
            // Actualizo el indicador de orden en el encabezado de la columna
            foreach (DataGridViewColumn otraColumna in dgv.Columns)
            {
                otraColumna.HeaderCell.SortGlyphDirection = SortOrder.None;

            }

            // Busco la columna actual por su clave y le aplico el indicador de orden
            var claveColumna = ObtenerClaveColumna(columna);
            var columnaActual = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(
                c => ObtenerClaveColumna(c) == claveColumna);

            // Si la columna actual no es nula, aplico el indicador de orden
            if (columnaActual != null)
            {
                if (direccion == ListSortDirection.Ascending)
                {
                    columnaActual.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                }
                else
                {
                    columnaActual.HeaderCell.SortGlyphDirection = SortOrder.Descending;
                }
            }
        }

        /// <summary>
        /// Obtiene una clave única para la columna, basada en su índice, nombre y DataPropertyName.
        /// Esto para poder identificarla aunque se cambie el orden de las columnas en el DGV.
        /// </summary>
        /// <param name="columna"></param>
        /// <returns></returns>
        private static string ObtenerClaveColumna(DataGridViewColumn columna)
        {
            return $"{columna.Index}|{columna.Name}|{columna.DataPropertyName}";
        }

        /// <summary>
        /// Crea una lista tipada del tipo especificado a partir de una colección de elementos, usando reflexión
        /// </summary>
        /// <param name="tipoElemento"></param>
        /// <param name="elementos"></param>
        /// <returns></returns>
        private static IList CrearListaTipada(Type tipoElemento, IEnumerable<object> elementos)
        {
            var lista = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipoElemento));
            foreach (var elemento in elementos)
            {
                lista.Add(elemento);
            }
            return lista;
        }

        /// <summary>
        /// Compara dos valores de manera segura, manejando nulls y tipos incompatibles
        /// </summary>
        /// <param name="izquierda"></param>
        /// <param name="derecha"></param>
        /// <returns></returns>
        private static int CompararValores(object izquierda, object derecha)
        {
            if (ReferenceEquals(izquierda, derecha)) return 0;
            if (izquierda == null) return -1;
            if (derecha == null) return 1;
            if (izquierda is string textoIzquierda && derecha is string textoDerecha)
            {
                return string.Compare(textoIzquierda, textoDerecha, StringComparison.CurrentCultureIgnoreCase);
            }
            if (izquierda is IComparable comparable)
            {
                try
                {
                    return comparable.CompareTo(derecha);
                }
                catch (ArgumentException)
                {
                    // Cuando las implementaciones de comparación no son compatibles, se comparan como texto
                }
            }

            return string.Compare(
                izquierda.ToString(),
                derecha.ToString(),
                StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Clase que sirve para guardar el estado de ordenamiento de una grilla.
        /// Incluye la clave de la columna y la dirección de ordenamiento.
        /// </summary>
        private sealed class EstadoOrdenGrilla
        {
            public string ClaveColumna { get; set; }
            public ListSortDirection Direccion { get; set; } = ListSortDirection.Ascending;
        }
    }
}
