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
        public static readonly MaterialSkinManager.Themes Theme = MaterialSkinManager.Themes.LIGHT;

        public static readonly Color PrimaryColor = Color.FromArgb(55, 71, 79);
        public static readonly Color PrimaryDarkColor = Color.FromArgb(38, 50, 56);
        public static readonly Color PrimaryLightColor = Color.FromArgb(96, 125, 139);

        public static ColorScheme ColorScheme
        {
            get
            {
                return new ColorScheme(
                    PrimaryColor,
                    PrimaryDarkColor,
                    PrimaryLightColor,
                    PrimaryColor,
                    TextShade.WHITE);
            }
        }

        public static readonly Color FormBackColor = Color.FromArgb(245, 247, 250);
        public static readonly Color GridHeaderBackColor = PrimaryDarkColor;
        public static readonly Color GridSelectionBackColor = Color.FromArgb(214, 237, 240);
        public static readonly Color TextColor = Color.FromArgb(33, 33, 33);
        public static readonly Color MutedTextColor = Color.FromArgb(96, 125, 139);
        public static readonly Color InputBackColor = Color.White;
        public static readonly Color AccentTextColor = Color.FromArgb(0, 121, 107);

        public static readonly Font ControlFont = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font ControlFontBold = new Font("Roboto", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font TitleFont = new Font("Roboto", 22F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font WelcomeTextFont = new Font("Roboto", 26F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font WelcomeNameFont = new Font("Roboto", 28F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font GridHeaderFont = ControlFontBold;
        public const int InputHeight = 24;

        public static readonly MaterialButton.MaterialButtonType PrimaryButtonType = MaterialButton.MaterialButtonType.Contained;
        public static readonly MaterialButton.MaterialButtonDensity ButtonDensity = MaterialButton.MaterialButtonDensity.Default;
    }
}
