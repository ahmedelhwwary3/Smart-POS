using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.Themes
{
    public static class LightTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Light",

            #region Background

            WindowBackground = Color.White,
            SurfaceBackground = Color.WhiteSmoke,
            SurfaceForeground = Color.Black,

            #endregion

            #region Text

            PrimaryText = Color.Black,
            SecondaryText = Color.DimGray,
            DisabledText = Color.Gray,

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(33, 150, 243),     // Blue
            SecondaryColor = Color.FromArgb(96, 125, 139),   // Blue Grey
            AccentColor = Color.FromArgb(0, 188, 212),       // Cyan

            SuccessColor = Color.FromArgb(76, 175, 80),
            WarningColor = Color.FromArgb(255, 152, 0),
            DangerColor = Color.FromArgb(244, 67, 54),
            InfoColor = Color.FromArgb(3, 169, 244),

            #endregion

            #region Borders

            BorderColor = Color.Gainsboro,
            SeparatorColor = Color.LightGray,
            DisabledColor = Color.Silver,

            #endregion

            #region Inputs

            InputBackground = Color.White,
            InputBorder = Color.Silver,
            InputFocusedBorder = Color.FromArgb(33, 150, 243),
            InputText = Color.Black,
            PlaceholderText = Color.Gray,

            #endregion

            #region DataGridView

            GridBackground = Color.White,
            GridHeaderBackground = Color.FromArgb(245, 245, 245),
            GridHeaderText = Color.Black,

            GridRowBackground = Color.White,
            GridAlternateRowBackground = Color.FromArgb(250, 250, 250),

            GridSelectedRow = Color.FromArgb(225, 240, 255),
            GridSelectedText = Color.Black,

            GridLines = Color.Gainsboro,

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

            BorderRadius = 8,

            BorderThickness = 1

            #endregion
        };
    }
}
