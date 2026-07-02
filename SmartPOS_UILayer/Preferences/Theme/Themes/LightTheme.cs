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

            WindowBackground = Color.FromArgb(245, 246, 248),
            SurfaceBackground = Color.White,
            SurfaceForeground = Color.Black,

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(33, 37, 41),
            SecondaryText = Color.FromArgb(108, 117, 125),
            DisabledText = Color.FromArgb(170, 170, 170),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(13, 110, 253),
            SecondaryColor = Color.FromArgb(108, 117, 125),
            AccentColor = Color.FromArgb(32, 201, 151),

            SuccessColor = Color.FromArgb(25, 135, 84),
            WarningColor = Color.FromArgb(255, 193, 7),
            DangerColor = Color.FromArgb(220, 53, 69),
            InfoColor = Color.FromArgb(13, 202, 240),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(220, 223, 228),
            SeparatorColor = Color.FromArgb(230, 233, 236),
            DisabledColor = Color.FromArgb(205, 205, 205),

            #endregion

            #region Inputs

            InputBackground = Color.White,
            InputBorder = Color.FromArgb(205, 210, 215),
            InputFocusedBorder = Color.FromArgb(13, 110, 253),
            InputText = Color.FromArgb(33, 37, 41),
            PlaceholderText = Color.FromArgb(145, 145, 145),

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(245, 246, 248),

            GridHeaderBackground = Color.FromArgb(236, 238, 241),
            GridHeaderText = Color.FromArgb(33, 37, 41),

            GridRowBackground = Color.White,
            GridAlternateRowBackground = Color.FromArgb(248, 249, 250),

            GridSelectedRow = Color.FromArgb(210, 230, 255),
            GridSelectedText = Color.FromArgb(33, 37, 41),

            GridLines = Color.FromArgb(220, 223, 228),

            #endregion 

            #region Style

            BorderRadius = 8,

            BorderThickness = 1

            #endregion
        };
    }
}
