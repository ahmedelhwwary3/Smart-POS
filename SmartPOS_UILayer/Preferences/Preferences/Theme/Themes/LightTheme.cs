using System.Drawing;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.Themes
{
    public static class LightTheme
    {
        public static readonly ThemeStyle Instance = new()
        {
            Name = "Light",

            #region Background

            WindowBackground = Color.FromArgb(248, 250, 252),

            SurfaceBackground = Color.White,
        
            SurfaceHover = Color.FromArgb(246, 248, 251),

            SurfaceForeground = Color.FromArgb(31, 41, 55),

            #endregion

            #region Text

            PrimaryText = Color.FromArgb(33, 37, 41),     // أسود تقريبًا
            SecondaryText = Color.FromArgb(73, 80, 87),     // أغمق من الحالي
            MutedText = Color.FromArgb(108, 117, 125),  // رمادي متوسط
            DisabledText = Color.FromArgb(180, 180, 180),  // رمادي فاتح

            #endregion

            #region Palette

            PrimaryColor = Color.FromArgb(37, 99, 235),

            PrimaryHoverColor = Color.FromArgb(29, 78, 216),

            PrimaryPressedColor = Color.FromArgb(30, 64, 175),

            SecondaryColor = Color.FromArgb(100, 116, 139),

            SecondaryHoverColor = Color.FromArgb(71, 85, 105),

            SecondaryPressedColor = Color.FromArgb(51, 65, 85),

            AccentColor = Color.FromArgb(14, 165, 233),

            SuccessColor = Color.FromArgb(34, 197, 94),

            SuccessHoverColor = Color.FromArgb(22, 163, 74),

            SuccessPressedColor = Color.FromArgb(21, 128, 61),

            WarningColor = Color.FromArgb(245, 158, 11),

            WarningHoverColor = Color.FromArgb(217, 119, 6),

            WarningPressedColor = Color.FromArgb(180, 83, 9),

            DangerColor = Color.FromArgb(239, 68, 68),

            DangerHoverColor = Color.FromArgb(220, 38, 38),

            DangerPressedColor = Color.FromArgb(185, 28, 28),

            InfoColor = Color.FromArgb(6, 182, 212),

            InfoHoverColor = Color.FromArgb(8, 145, 178),

            InfoPressedColor = Color.FromArgb(14, 116, 144),

            #endregion

            #region Borders

            BorderColor = Color.FromArgb(200, 206, 214),

            BorderHoverColor = Color.FromArgb(145, 155, 170),

            SeparatorColor = Color.FromArgb(210, 216, 224),

            DisabledColor = Color.FromArgb(180, 185, 192),

            #endregion

            #region Inputs

            InputBackground = Color.White,

            InputBorder = Color.FromArgb(180, 190, 204),

            InputHoverBorder = Color.FromArgb(37, 99, 235),

            InputFocusedBorder = Color.FromArgb(37, 99, 235),

            InputText = Color.FromArgb(31, 41, 55),

            PlaceholderText = Color.FromArgb(156, 163, 175),

            #endregion

            #region DataGridView

            GridBackground = Color.FromArgb(241, 245, 249),

            GridHeaderBackground = Color.FromArgb(231, 236, 243),

            GridHeaderText = Color.FromArgb(31, 41, 55),

            GridRowBackground = Color.White,

            GridAlternateRowBackground = Color.FromArgb(248, 250, 252),

            GridHoverRow = Color.FromArgb(235, 243, 255),

            GridSelectedRow = Color.FromArgb(219, 234, 254),

            GridSelectedText = Color.FromArgb(31, 41, 55), 

            GridRowText = Color.FromArgb(30, 41, 59),

            GridLines = Color.FromArgb(203, 213, 225),

            GridBorder = Color.FromArgb(170, 183, 200),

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

            SidebarText = Color.FromArgb(241, 245, 249),

            SidebarHover = Color.FromArgb(71, 90, 115),

            SidebarHoverText = Color.White,

            SidebarSelected = Color.FromArgb(37, 99, 235),

            SidebarSelectedText = Color.White,

            SidebarIndicator = Color.FromArgb(96, 165, 250),

            #endregion
        };
    }
}