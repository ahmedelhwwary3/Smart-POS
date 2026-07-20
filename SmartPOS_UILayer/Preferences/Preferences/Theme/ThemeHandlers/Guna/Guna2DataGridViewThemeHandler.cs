using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2DataGridViewThemeHandler : IControlThemeHandler<Guna2DataGridView>
    {
        private readonly IThemeManager _themeManager;
        public Guna2DataGridViewThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2DataGridView);
        }

        public void Apply(Guna2DataGridView control)
        {
            var theme = _themeManager.Current;

            control.BackgroundColor = theme.GridBackground;
            control.GridColor = theme.GridLines;

            control.DefaultCellStyle.BackColor = theme.GridRowBackground;
            control.DefaultCellStyle.ForeColor = theme.PrimaryText;

            control.AlternatingRowsDefaultCellStyle.BackColor = theme.GridAlternateRowBackground;

            control.DefaultCellStyle.SelectionBackColor = theme.GridSelectedRow;
            control.DefaultCellStyle.SelectionForeColor = theme.GridSelectedText;

            control.ColumnHeadersDefaultCellStyle.BackColor = theme.GridHeaderBackground;
            control.ColumnHeadersDefaultCellStyle.ForeColor = theme.GridHeaderText;

            control.EnableHeadersVisualStyles = false;
             
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2DataGridView)control);
        }
    }
}



