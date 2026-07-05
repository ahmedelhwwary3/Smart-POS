using System.Drawing;

namespace SmartPOS_UILayer.Preferences.Theme.Themes
{
    public static class LightTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Light",

            #region Background

            WindowBackground = Color.FromArgb(242, 245, 250),
            SurfaceBackground = Color.FromArgb(253, 253, 254),
            SurfaceForeground = Color.Black,
            SurfaceHover = Color.FromArgb(248, 249, 250),

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(33, 37, 41),
            SecondaryText = Color.FromArgb(108, 117, 125),
            DisabledText = Color.FromArgb(170, 170, 170),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(96, 122, 191),   
            PrimaryHoverColor = Color.FromArgb(84, 109, 176),
            PrimaryPressedColor = Color.FromArgb(73, 97, 158),

            SecondaryColor = Color.FromArgb(108, 117, 125),
            SecondaryHoverColor = Color.FromArgb(90, 98, 104),
            SecondaryPressedColor = Color.FromArgb(73, 80, 87),

            AccentColor = Color.FromArgb(32, 201, 151),

            SuccessColor = Color.FromArgb(25, 135, 84),
            SuccessHoverColor = Color.FromArgb(21, 115, 71),
            SuccessPressedColor = Color.FromArgb(20, 108, 67),

            WarningColor = Color.FromArgb(255, 193, 7),
            WarningHoverColor = Color.FromArgb(230, 174, 0),
            WarningPressedColor = Color.FromArgb(214, 158, 0),

            DangerColor = Color.FromArgb(220, 53, 69),
            DangerHoverColor = Color.FromArgb(200, 35, 51),
            DangerPressedColor = Color.FromArgb(187, 33, 48),

            InfoColor = Color.FromArgb(13, 202, 240),
            InfoHoverColor = Color.FromArgb(10, 180, 216),
            InfoPressedColor = Color.FromArgb(8, 165, 198),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(235, 238, 243),
            BorderHoverColor = Color.FromArgb(180, 185, 192),

            SeparatorColor = Color.FromArgb(220, 224, 230),

            DisabledColor = Color.FromArgb(205, 205, 205),

            #endregion

            #region Inputs

            InputBackground = Color.White,

            InputBorder = Color.FromArgb(80, 80, 80),

            InputHoverBorder = Color.FromArgb(13, 110, 253),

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

            GridHoverRow = Color.FromArgb(235, 243, 255),

            GridSelectedRow = Color.FromArgb(210, 230, 255),

            GridSelectedText = Color.FromArgb(33, 37, 41),

            GridLines = Color.FromArgb(220, 223, 228),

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

            SidebarBackground = Color.FromArgb(31, 41, 55), 

            SidebarHover = Color.FromArgb(225, 234, 250),

            SidebarSelected = Color.FromArgb(13, 110, 253),

            SidebarText = Color.FromArgb(40, 40, 40),

            SidebarHoverText = Color.FromArgb(25, 25, 25),

            SidebarIndicator = Color.FromArgb(30, 64, 175),

            SidebarSelectedText = Color.WhiteSmoke
            #endregion
        };
    }
}