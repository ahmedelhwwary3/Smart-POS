using System.Drawing;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.Themes
{
    public static class MidnightTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Midnight",

            #region Background

            WindowBackground = Color.FromArgb(229, 236, 246),

            SurfaceBackground = Color.FromArgb(27, 42, 65),

            SurfaceForeground = Color.White,

            SurfaceHover = Color.FromArgb(35, 54, 82),

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(248, 250, 252),
            SecondaryText = Color.FromArgb(205, 215, 225),
            MutedText = Color.FromArgb(160, 170, 185),
            DisabledText = Color.FromArgb(110, 125, 145),

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(0, 180, 216),

            PrimaryHoverColor = Color.FromArgb(0, 198, 255),

            PrimaryPressedColor = Color.FromArgb(0, 150, 190),

            SecondaryColor = Color.FromArgb(100, 116, 139),

            SecondaryHoverColor = Color.FromArgb(120, 136, 159),

            SecondaryPressedColor = Color.FromArgb(75, 85, 99),

            AccentColor = Color.FromArgb(56, 189, 248),

            SuccessColor = Color.FromArgb(34, 197, 94),

            SuccessHoverColor = Color.FromArgb(22, 163, 74),

            SuccessPressedColor = Color.FromArgb(21, 128, 61),

            WarningColor = Color.FromArgb(245, 158, 11),

            WarningHoverColor = Color.FromArgb(217, 119, 6),

            WarningPressedColor = Color.FromArgb(180, 83, 9),

            DangerColor = Color.FromArgb(239, 68, 68),

            DangerHoverColor = Color.FromArgb(220, 38, 38),

            DangerPressedColor = Color.FromArgb(185, 28, 28),

            InfoColor = Color.FromArgb(14, 165, 233),

            InfoHoverColor = Color.FromArgb(2, 132, 199),

            InfoPressedColor = Color.FromArgb(3, 105, 161),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(59, 76, 104),

            BorderHoverColor = Color.FromArgb(96, 165, 250),

            SeparatorColor = Color.FromArgb(71, 85, 105),

            DisabledColor = Color.FromArgb(90, 104, 126),

            #endregion

            #region Inputs

            InputBackground = Color.FromArgb(37, 54, 82),

            InputBorder = Color.FromArgb(96, 165, 250),

            InputHoverBorder = Color.FromArgb(56, 189, 248),

            InputFocusedBorder = Color.FromArgb(14, 165, 233),

            InputText = Color.White,

            PlaceholderText = Color.FromArgb(180, 190, 205),

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(229, 236, 246),

            GridHeaderBackground = Color.FromArgb(27, 42, 65),

            GridHeaderText = Color.White,

            GridRowBackground = Color.White,

            GridAlternateRowBackground = Color.FromArgb(241, 245, 249),

            GridHoverRow = Color.FromArgb(219, 234, 254),

            GridSelectedRow = Color.FromArgb(191, 219, 254),

            GridSelectedText = Color.FromArgb(15, 23, 42),

            GridRowText = Color.FromArgb(30, 41, 59),

            GridLines = Color.FromArgb(55, 65, 81),

            GridBorder = Color.FromArgb(71, 85, 105),

            #endregion

            #region Style

            BorderRadius = 8,

            BorderThickness = 1,

            Font = new Font("Segoe UI", 10F, FontStyle.Bold),

            ControlPadding = new Padding(8),

            ControlMargin = new Padding(3),

            TextOffset = new Point(5, 0),

            IconOffset = new Point(5, 0),

            Animated = true,

            #endregion

            #region Sidebar

            SidebarBackground = Color.FromArgb(15, 23, 42),

            SidebarText = Color.White,

            SidebarHover = Color.FromArgb(30, 41, 59),

            SidebarHoverText = Color.White,

            SidebarSelected = Color.FromArgb(0, 180, 216),

            SidebarSelectedText = Color.White,

            SidebarIndicator = Color.FromArgb(56, 189, 248),

            #endregion
        };
    }
}