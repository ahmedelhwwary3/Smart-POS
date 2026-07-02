using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.Themes
{
    public static class DarkTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Dark",

            #region Background

            WindowBackground = Color.FromArgb(30, 30, 30),
            SurfaceBackground = Color.FromArgb(45, 45, 48),
            SurfaceForeground = Color.White,

            #endregion

            #region Text

            PrimaryText = Color.White,
            SecondaryText = Color.Gainsboro,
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

            BorderColor = Color.FromArgb(70, 70, 70),
            SeparatorColor = Color.FromArgb(60, 60, 60),
            DisabledColor = Color.FromArgb(90, 90, 90),

            #endregion

            #region Inputs

            InputBackground = Color.FromArgb(55, 55, 55),
            InputBorder = Color.FromArgb(90, 90, 90),
            InputFocusedBorder = Color.FromArgb(33, 150, 243),
            InputText = Color.White,
            PlaceholderText = Color.Silver,

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(45, 45, 48),

            GridHeaderBackground = Color.FromArgb(37, 37, 38),
            GridHeaderText = Color.White,

            GridRowBackground = Color.FromArgb(45, 45, 48),
            GridAlternateRowBackground = Color.FromArgb(50, 50, 53),

            GridSelectedRow = Color.FromArgb(63, 81, 181),
            GridSelectedText = Color.White,

            GridLines = Color.FromArgb(70, 70, 70),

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
