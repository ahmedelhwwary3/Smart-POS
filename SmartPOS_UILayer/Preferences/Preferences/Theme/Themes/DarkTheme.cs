using System.Drawing;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.Themes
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
            SurfaceHover = Color.FromArgb(50, 53, 58),

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(245, 245, 245),
            SecondaryText = Color.FromArgb(210, 210, 210),
            MutedText = Color.FromArgb(165, 165, 165),
            DisabledText = Color.FromArgb(110, 110, 110),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(88, 101, 242),
            PrimaryHoverColor = Color.FromArgb(108, 120, 255),
            PrimaryPressedColor = Color.FromArgb(72, 84, 210),

            SecondaryColor = Color.FromArgb(114, 137, 218),
            SecondaryHoverColor = Color.FromArgb(132, 155, 235),
            SecondaryPressedColor = Color.FromArgb(95, 118, 198),

            AccentColor = Color.FromArgb(0, 168, 107),

            SuccessColor = Color.FromArgb(46, 204, 113),
            SuccessHoverColor = Color.FromArgb(38, 185, 102),
            SuccessPressedColor = Color.FromArgb(31, 155, 86),

            WarningColor = Color.FromArgb(241, 196, 15),
            WarningHoverColor = Color.FromArgb(225, 180, 12),
            WarningPressedColor = Color.FromArgb(205, 160, 10),

            DangerColor = Color.FromArgb(231, 76, 60),
            DangerHoverColor = Color.FromArgb(215, 65, 50),
            DangerPressedColor = Color.FromArgb(190, 52, 40),

            InfoColor = Color.FromArgb(52, 152, 219),
            InfoHoverColor = Color.FromArgb(65, 165, 235),
            InfoPressedColor = Color.FromArgb(45, 140, 205),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(72, 75, 80),

            BorderHoverColor = Color.FromArgb(95, 98, 104),

            SeparatorColor = Color.FromArgb(55, 55, 55),

            DisabledColor = Color.FromArgb(90, 90, 90),

            #endregion

            #region Inputs

            InputBackground = Color.FromArgb(54, 57, 63),

            InputBorder = Color.FromArgb(82, 85, 92),

            InputHoverBorder = Color.FromArgb(108, 120, 255),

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

            GridHoverRow = Color.FromArgb(56, 59, 65),

            GridSelectedRow = Color.FromArgb(70, 90, 180),

            GridSelectedText = Color.White, 

            GridRowText = Color.FromArgb(235, 235, 235),

            GridLines = Color.FromArgb(65, 68, 74),

            GridBorder = Color.FromArgb(75, 79, 87),

            #endregion

            #region Style

            BorderRadius = 8,

            BorderThickness = 1,

            Font = new Font("Segoe UI", 10F),

            ControlPadding = new Padding(8),

            ControlMargin = new Padding(3),

            TextOffset = new Point(5, 0),

            IconOffset = new Point(5, 0),

            Animated = true,

            #endregion

            #region Sidebar

            SidebarBackground = Color.FromArgb(17, 24, 39), 

            SidebarHover = Color.FromArgb(31, 41, 55),

            SidebarSelected = Color.FromArgb(88, 101, 242),

            SidebarText = Color.Gainsboro,

            SidebarHoverText = Color.White,

            SidebarSelectedText = Color.White,

            SidebarIndicator = Color.FromArgb(96, 165, 250),

            #endregion
        };
    }
}