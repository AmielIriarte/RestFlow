using System.Drawing;
using MaterialSkin;
using MaterialSkin.Controls;

namespace UI
{
    /// <summary>
    /// Clase estática que define los colores, fuentes y estilos generales de la aplicación. 
    /// Centraliza la configuración visual para mantener una apariencia consistente en todas las formas y controles.
    /// </summary>
    internal static class RestFlowTheme
    {
        public static readonly MaterialSkinManager.Themes Theme = MaterialSkinManager.Themes.LIGHT;

        public static ColorScheme ColorScheme => new ColorScheme(
            Primary.BlueGrey800,
            Primary.BlueGrey900,
            Primary.BlueGrey500,
            Accent.Teal200,
            TextShade.WHITE
        );

        public static readonly Color FormBackColor = Color.FromArgb(245, 247, 250);
        public static readonly Color SurfaceColor = Color.White;
        public static readonly Color GridHeaderBackColor = Color.FromArgb(38, 50, 56);
        public static readonly Color GridSelectionBackColor = Color.FromArgb(214, 237, 240);
        public static readonly Color TextColor = Color.FromArgb(33, 33, 33);
        public static readonly Color MutedTextColor = Color.FromArgb(96, 125, 139);
        public static readonly Color InputBackColor = Color.White;

        //public static readonly Font BaseFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font GridHeaderFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        //public static readonly Font TitleFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        public static readonly MaterialButton.MaterialButtonType PrimaryButtonType = MaterialButton.MaterialButtonType.Contained;
        //public static readonly MaterialButton.MaterialButtonType SecondaryButtonType = MaterialButton.MaterialButtonType.Outlined;
        public static readonly MaterialButton.MaterialButtonDensity ButtonDensity = MaterialButton.MaterialButtonDensity.Default;
    }
}
