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

            WindowBackground = Color.FromArgb(32, 34, 37),
            SurfaceBackground = Color.FromArgb(43, 45, 49),
            SurfaceForeground = Color.White,

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(245, 245, 245),
            SecondaryText = Color.FromArgb(215, 215, 215) ,  
            DisabledText = Color.FromArgb(130, 130, 130),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(88, 101, 242),
            SecondaryColor = Color.FromArgb(114, 137, 218),
            AccentColor = Color.FromArgb(0, 168, 107),

            SuccessColor = Color.FromArgb(46, 204, 113),
            WarningColor = Color.FromArgb(241, 196, 15),
            DangerColor = Color.FromArgb(231, 76, 60),
            InfoColor = Color.FromArgb(52, 152, 219),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(72, 75, 80),
            SeparatorColor = Color.FromArgb(58, 60, 65),
            DisabledColor = Color.FromArgb(90, 90, 90),

            #endregion

            #region Inputs

            InputBackground = Color.FromArgb(54, 57, 63),
            InputBorder = Color.FromArgb(82, 85, 92),
            InputFocusedBorder = Color.FromArgb(88, 101, 242),
            InputText = Color.FromArgb(240, 240, 240),
            PlaceholderText = Color.FromArgb(150, 150, 150),

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(43, 45, 49),

            GridHeaderBackground = Color.FromArgb(37, 39, 43),
            GridHeaderText = Color.FromArgb(240, 240, 240),

            GridRowBackground = Color.FromArgb(43, 45, 49),
            GridAlternateRowBackground = Color.FromArgb(48, 50, 55),

            GridSelectedRow = Color.FromArgb(70, 90, 180),
            GridSelectedText = Color.White,

            GridLines = Color.FromArgb(72, 75, 80),

            #endregion 

            #region Style

            BorderRadius = 8,

            BorderThickness = 1

            #endregion
        };
    }
}
