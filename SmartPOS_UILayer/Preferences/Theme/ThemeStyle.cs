using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme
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

        #endregion

        #region Text

        public required Color PrimaryText { get; init; }

        public required Color SecondaryText { get; init; }

        public required Color DisabledText { get; init; }

        #endregion

        #region Palette

        public required Color PrimaryColor { get; init; }

        public required Color SecondaryColor { get; init; }

        public required Color AccentColor { get; init; }

        public required Color SuccessColor { get; init; }

        public required Color WarningColor { get; init; }

        public required Color DangerColor { get; init; }

        public required Color InfoColor { get; init; }

        #endregion

        #region Borders

        public required Color BorderColor { get; init; }

        public required Color SeparatorColor { get; init; }

        public required Color DisabledColor { get; init; }

        #endregion

        #region Inputs

        public required Color InputBackground { get; init; }

        public required Color InputBorder { get; init; }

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

        public required Color GridSelectedRow { get; init; }

        public required Color GridSelectedText { get; init; }

        public required Color GridLines { get; init; }

        #endregion

        #region Fonts

        public required string FontFamily { get; init; }

        public required float DefaultFontSize { get; init; }

        public required float HeaderFontSize { get; init; }

        public required float SmallFontSize { get; init; }

        public required FontStyle DefaultFontStyle { get; init; }

        public required FontStyle HeaderFontStyle { get; init; }

        #endregion

        #region Style

        public required int BorderRadius { get; init; }

        public required int BorderThickness { get; init; }

        #endregion
    }
}
