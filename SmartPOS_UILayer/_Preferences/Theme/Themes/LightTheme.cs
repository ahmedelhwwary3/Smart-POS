using System.Drawing;

namespace SmartPOS_UILayer.Preferences.Theme.Themes
{
    public static class LightTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Light",

            #region Background

            WindowBackground = Color.FromArgb(242, 244, 247),

            SurfaceBackground = Color.White,

            SurfaceForeground = Color.FromArgb(28, 30, 33),

            SurfaceHover = Color.FromArgb(247, 249, 252),

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(30, 41, 59),

            SecondaryText = Color.FromArgb(100, 116, 139),

            DisabledText = Color.FromArgb(170, 170, 170),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(37, 99, 235),

            PrimaryHoverColor = Color.FromArgb(37, 99, 235),

            PrimaryPressedColor = Color.FromArgb(29, 78, 216),

            SecondaryColor = Color.FromArgb(108, 117, 125),

            SecondaryHoverColor = Color.FromArgb(90, 98, 104),

            SecondaryPressedColor = Color.FromArgb(73, 80, 87),

            AccentColor = Color.FromArgb(14, 165, 233),

            SuccessColor = Color.FromArgb(22, 163, 74),

            SuccessHoverColor = Color.FromArgb(21, 128, 61),

            SuccessPressedColor = Color.FromArgb(22, 101, 52),

            WarningColor = Color.FromArgb(245, 158, 11),

            WarningHoverColor = Color.FromArgb(217, 119, 6),

            WarningPressedColor = Color.FromArgb(180, 83, 9),

            DangerColor = Color.FromArgb(220, 38, 38),

            DangerHoverColor = Color.FromArgb(185, 28, 28),

            DangerPressedColor = Color.FromArgb(153, 27, 27),

            InfoColor = Color.FromArgb(6, 182, 212),

            InfoHoverColor = Color.FromArgb(8, 145, 178),

            InfoPressedColor = Color.FromArgb(14, 116, 144),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(226, 232, 240),

            BorderHoverColor = Color.FromArgb(180, 190, 204),

            SeparatorColor = Color.FromArgb(203, 213, 225),

            DisabledColor = Color.FromArgb(210, 210, 210),

            #endregion

            #region Inputs

            InputBackground = Color.White,

            InputBorder = Color.FromArgb(156, 163, 175),

            InputHoverBorder = Color.FromArgb(59, 130, 246),

            InputFocusedBorder = Color.FromArgb(59, 130, 246),

            InputText = Color.FromArgb(33, 37, 41),

            PlaceholderText = Color.FromArgb(156, 163, 175),

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(245, 247, 250),

            GridHeaderBackground = Color.FromArgb(235, 240, 246),

            GridHeaderText = Color.FromArgb(33, 37, 41),

            GridRowBackground = Color.White,

            GridAlternateRowBackground = Color.FromArgb(249, 250, 251),

            GridHoverRow = Color.FromArgb(235, 243, 255),

            GridSelectedRow = Color.FromArgb(219, 234, 254),

            GridSelectedText = Color.FromArgb(33, 37, 41),

            GridLines = Color.FromArgb(223, 228, 235),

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

            SidebarBackground = Color.FromArgb(51, 65, 85),

            SidebarText = Color.FromArgb(226, 232, 240),

            SidebarHover = Color.FromArgb(71, 85, 105),

            SidebarHoverText = Color.White,

            SidebarSelected = Color.FromArgb(37, 99, 235),

            SidebarSelectedText = Color.White,

            SidebarIndicator = Color.FromArgb(96, 165, 250),

            #endregion
        };
    }
}