using System.Drawing;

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

            SurfaceHover = Color.FromArgb(30, 30, 30),

            #endregion

            #region Text

            PrimaryText = Color.White,

            SecondaryText = Color.FromArgb(225, 225, 225),

            DisabledText = Color.FromArgb(150, 150, 150),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(255, 215, 0),

            PrimaryHoverColor = Color.FromArgb(255, 230, 40),

            PrimaryPressedColor = Color.FromArgb(220, 180, 0),

            SecondaryColor = Color.White,

            SecondaryHoverColor = Color.FromArgb(235, 235, 235),

            SecondaryPressedColor = Color.FromArgb(200, 200, 200),

            AccentColor = Color.Cyan,

            SuccessColor = Color.Lime,

            SuccessHoverColor = Color.FromArgb(80, 255, 80),

            SuccessPressedColor = Color.FromArgb(0, 210, 0),

            WarningColor = Color.Yellow,

            WarningHoverColor = Color.FromArgb(255, 240, 0),

            WarningPressedColor = Color.FromArgb(230, 210, 0),

            DangerColor = Color.Red,

            DangerHoverColor = Color.FromArgb(255, 80, 80),

            DangerPressedColor = Color.FromArgb(220, 0, 0),

            InfoColor = Color.Cyan,

            InfoHoverColor = Color.FromArgb(80, 255, 255),

            InfoPressedColor = Color.FromArgb(0, 200, 200),

            #endregion

            #region Borders

            BorderColor = Color.White,

            BorderHoverColor = Color.Yellow,

            SeparatorColor = Color.White,

            DisabledColor = Color.FromArgb(90, 90, 90),

            #endregion

            #region Inputs

            InputBackground = Color.Black,

            InputBorder = Color.Yellow,

            InputHoverBorder = Color.Cyan,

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

            GridHoverRow = Color.FromArgb(40, 40, 40),

            GridSelectedRow = Color.Yellow,

            GridSelectedText = Color.Black,

            GridLines = Color.White,

            #endregion

            #region Style

            BorderRadius = 2,

            BorderThickness = 2,

            Font = new Font("Segoe UI", 10F, FontStyle.Bold),

            ControlPadding = new Padding(8),

            ControlMargin = new Padding(3),

            TextOffset = new Point(5, 0),

            IconOffset = new Point(5, 0),

            Animated = false,

            #endregion

            #region Sidebar

            SidebarBackground = Color.Black,

            SidebarText = Color.White,

            SidebarHover = Color.FromArgb(35, 35, 35),

            SidebarHoverText = Color.White,

            SidebarSelected = Color.Yellow,
             
            SidebarSelectedText = Color.Black,

            SidebarIndicator = Color.White,

            #endregion
        };
    }
}