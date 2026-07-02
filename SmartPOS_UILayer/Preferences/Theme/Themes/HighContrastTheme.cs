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
            SurfaceBackground = Color.FromArgb(18, 18, 18),
            SurfaceForeground = Color.White,

            #endregion

            #region Text

            PrimaryText = Color.White,
            SecondaryText = Color.FromArgb(225, 225, 225),
            DisabledText = Color.FromArgb(150, 150, 150),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(255, 215, 0),      // Gold
            SecondaryColor = Color.White,
            AccentColor = Color.Cyan,

            SuccessColor = Color.Lime,
            WarningColor = Color.Yellow,
            DangerColor = Color.Red,
            InfoColor = Color.Cyan,

            #endregion

            #region Borders

            BorderColor = Color.White,
            SeparatorColor = Color.White,
            DisabledColor = Color.FromArgb(90, 90, 90),

            #endregion

            #region Inputs

            InputBackground = Color.Black,
            InputBorder = Color.Yellow,
            InputFocusedBorder = Color.Cyan,
            InputText = Color.White,
            PlaceholderText = Color.Silver,

            #endregion

            #region DataGridView

            GridBackground = Color.Black,

            GridHeaderBackground = Color.FromArgb(30, 30, 30),
            GridHeaderText = Color.Yellow,

            GridRowBackground = Color.Black,
            GridAlternateRowBackground = Color.FromArgb(20, 20, 20),

            GridSelectedRow = Color.Yellow,
            GridSelectedText = Color.Black,

            GridLines = Color.White,

            #endregion
              
            #region Style

            BorderRadius = 2,

            BorderThickness = 2

            #endregion
        };
    }
}
