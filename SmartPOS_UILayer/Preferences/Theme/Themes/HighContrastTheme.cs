using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.Themes
{
    public static class HighContrastTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "High Contrast",

            #region Background

            WindowBackground = Color.Black,
            SurfaceBackground = Color.Black,
            SurfaceForeground = Color.White,

            #endregion

            #region Text

            PrimaryText = Color.White,
            SecondaryText = Color.Yellow,
            DisabledText = Color.Gray,

            #endregion

            #region Palette

            PrimaryColor = Color.Yellow,
            SecondaryColor = Color.White,
            AccentColor = Color.Cyan,

            SuccessColor = Color.Lime,
            WarningColor = Color.Orange,
            DangerColor = Color.Red,
            InfoColor = Color.DeepSkyBlue,

            #endregion

            #region Borders

            BorderColor = Color.White,
            SeparatorColor = Color.White,
            DisabledColor = Color.Gray,

            #endregion

            #region Inputs

            InputBackground = Color.Black,
            InputBorder = Color.White,
            InputFocusedBorder = Color.Yellow,
            InputText = Color.White,
            PlaceholderText = Color.Silver,

            #endregion

            #region DataGridView

            GridBackground = Color.Black,

            GridHeaderBackground = Color.Black,
            GridHeaderText = Color.Yellow,

            GridRowBackground = Color.Black,
            GridAlternateRowBackground = Color.FromArgb(20, 20, 20),

            GridSelectedRow = Color.Yellow,
            GridSelectedText = Color.Black,

            GridLines = Color.White,

            #endregion

            #region Fonts

            FontFamily = "Segoe UI",

            DefaultFontSize = 10,

            HeaderFontSize = 14,

            SmallFontSize = 9,

            DefaultFontStyle = FontStyle.Regular,

            HeaderFontStyle = FontStyle.Bold,

            #endregion

            #region Style

            BorderRadius = 0,

            BorderThickness = 2

            #endregion
        };
    }
}
