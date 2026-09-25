using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.Themes
{
    public class ThemeStyle
    {
        #region General

        public required string Name { get; init; }

        #endregion

        #region Background

        public required Color WindowBackground { get; init; }

        public required Color SurfaceBackground { get; init; }

        public required Color SurfaceForeground { get; init; }

        public required Color SurfaceHover { get; init; }

        #endregion

        #region Text

        public required Color PrimaryText { get; init; }

        public required Color SecondaryText { get; init; }

        public required Color DisabledText { get; init; }

        public required Color MutedText { get; init; }

        #endregion

        #region Palette

        public required Color PrimaryColor { get; init; }
        public required Color PrimaryHoverColor { get; init; }
        public required Color PrimaryPressedColor { get; init; }

        public required Color SecondaryColor { get; init; }
        public required Color SecondaryHoverColor { get; init; }
        public required Color SecondaryPressedColor { get; init; }

        public required Color AccentColor { get; init; }

        public required Color SuccessColor { get; init; }
        public required Color SuccessHoverColor { get; init; }
        public required Color SuccessPressedColor { get; init; }

        public required Color WarningColor { get; init; }
        public required Color WarningHoverColor { get; init; }
        public required Color WarningPressedColor { get; init; }

        public required Color DangerColor { get; init; }
        public required Color DangerHoverColor { get; init; }
        public required Color DangerPressedColor { get; init; }

        public required Color InfoColor { get; init; }
        public required Color InfoHoverColor { get; init; }
        public required Color InfoPressedColor { get; init; }

        #endregion

        #region Borders

        public required Color BorderColor { get; init; }

        public required Color BorderHoverColor { get; init; }

        public required Color SeparatorColor { get; init; }

        public required Color DisabledColor { get; init; }

        #endregion

        #region Inputs

        public required Color InputBackground { get; init; }

        public required Color InputBorder { get; init; }

        public required Color InputHoverBorder { get; init; }

        public required Color InputFocusedBorder { get; init; }

        public required Color InputText { get; init; }

        public required Color PlaceholderText { get; init; }

        #endregion

        #region DataGridView

        public required Color GridBackground { get; init; }

        public required Color GridHeaderBackground { get; init; }

        public required Color GridHeaderText { get; init; }

        public required Color GridRowBackground { get; init; }

        public required Color GridAlternateRowBackground { get; init; }

        public required Color GridHoverRow { get; init; }

        public required Color GridSelectedRow { get; init; }

        public required Color GridSelectedText { get; init; }

        public required Color GridLines { get; init; }

        public required Color GridRowText { get; init; }

        public required Color GridBorder { get; init; } 

        #endregion

        #region Style

        public required int BorderRadius { get; init; }

        public required int BorderThickness { get; init; }

        public required Font Font { get; init; }

        public required Padding ControlPadding { get; init; }

        public required Padding ControlMargin { get; init; }

        public required Point TextOffset { get; init; }

        public required Point IconOffset { get; init; }

        public required bool Animated { get; init; }

        #endregion

        #region Sidebar

        public required Color SidebarBackground { get; init; }

        public required Color SidebarText { get; init; }

        public required Color SidebarHover { get; init; }

        public required Color SidebarHoverText { get; init; }

        public required Color SidebarSelected { get; init; }

        public required Color SidebarSelectedText { get; init; }

        public required Color SidebarIndicator { get; init; }
        #endregion

    }
}
