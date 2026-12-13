using System.Drawing;
using MaterialSkin;

namespace UI
{
    /// <summary>
    /// Clase estatica que define colores, fuentes y estilos generales de la aplicacion.
    /// </summary>
    internal static class RestFlowTheme
    {
        public static readonly MaterialSkinManager.Themes Tema = MaterialSkinManager.Themes.LIGHT;

        private static readonly Color ColorPrimario = Color.FromArgb(55, 71, 79);
        public static readonly Color ColorPrimarioOscuro = Color.FromArgb(38, 50, 56);
        private static readonly Color ColorPrimarioClaro = Color.FromArgb(96, 125, 139);

        public static ColorScheme ColorScheme
        {
            get {
                return new ColorScheme(
                    ColorPrimario,
                    ColorPrimarioOscuro,
                    ColorPrimarioClaro,
                    ColorPrimario,
                    TextShade.WHITE
                    );
            }
        }

        public static readonly Color FormBackColor = Color.FromArgb(245, 247, 250);
        public static readonly Color GridSelectionBackColor = Color.FromArgb(214, 237, 240);
        public static readonly Color ColorTexto = Color.FromArgb(33, 33, 33);
        public static readonly Color ColorTextoCarga = Color.FromArgb(120, 120, 120);
        public static readonly Color BackColorInput = Color.White;

        public static readonly Font FontControl = new Font("Roboto", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font FontBoldControl = new Font("Roboto", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font FontTitulo = new Font("Roboto", 22F, FontStyle.Bold, GraphicsUnit.Pixel);
    }
}
