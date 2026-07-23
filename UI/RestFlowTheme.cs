using System.Drawing;
using MaterialSkin;
using MaterialSkin.Controls;

namespace UI
{
    /// <summary>
    /// Clase estatica que define colores, fuentes y estilos generales de la aplicacion.
    /// </summary>
    internal static class RestFlowTheme
    {
        public static readonly MaterialSkinManager.Themes Tema = MaterialSkinManager.Themes.LIGHT;

        public static readonly Color ColorPrimario = Color.FromArgb(55, 71, 79);
        public static readonly Color ColorPrimarioOscuro = Color.FromArgb(38, 50, 56);
        public static readonly Color ColorPrimarioClaro = Color.FromArgb(96, 125, 139);

        public static ColorScheme ColorScheme
        {
            get
            {
                return new ColorScheme(
                    ColorPrimario,
                    ColorPrimarioOscuro,
                    ColorPrimarioClaro,
                    ColorPrimario,
                    TextShade.WHITE);
            }
        }

        public static readonly Color FormBackColor = Color.FromArgb(245, 247, 250);
        public static readonly Color BackColorDGVHeader = ColorPrimarioOscuro;
        public static readonly Color GridSelectionBackColor = Color.FromArgb(214, 237, 240);
        public static readonly Color ColorTexto = Color.FromArgb(33, 33, 33);
        public static readonly Color MutedTextColor = Color.FromArgb(96, 125, 139);
        public static readonly Color BackColorInput = Color.White;
        public static readonly Color TextColorRemarcado = Color.FromArgb(0, 121, 107);

        public static readonly Font FontControl = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font FontBoldControl = new Font("Roboto", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font FontTitulo = new Font("Roboto", 22F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font TextFontBienvenida = new Font("Roboto", 26F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font NameFontBienvenida = new Font("Roboto", 28F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font FontDGVHeader = FontBoldControl;
        public const int InputHeight = 24;

        public static readonly MaterialButton.MaterialButtonType ButtonTypePrimario = MaterialButton.MaterialButtonType.Contained;
        public static readonly MaterialButton.MaterialButtonDensity ButtonDensity = MaterialButton.MaterialButtonDensity.Default;
    }
}
