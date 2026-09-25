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
            control.DefaultCellStyle.ForeColor = theme.GridRowText;

            control.AlternatingRowsDefaultCellStyle.BackColor =
                theme.GridAlternateRowBackground;

            control.DefaultCellStyle.SelectionBackColor =
                theme.GridSelectedRow;

            control.DefaultCellStyle.SelectionForeColor =
                theme.GridSelectedText;

            control.ColumnHeadersDefaultCellStyle.BackColor =
                theme.GridHeaderBackground;

            control.ColumnHeadersDefaultCellStyle.ForeColor =
                theme.GridHeaderText;

            control.RowHeadersVisible = false;
            control.AllowUserToAddRows = false;
            control.AllowUserToResizeRows = false; 
            control.ColumnHeadersHeight = 40;
            control.RowTemplate.Height = 32;
            control.MultiSelect = false;

            control.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            control.EnableHeadersVisualStyles = false; 
            control.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            control.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            control.BorderStyle = BorderStyle.FixedSingle;
            control.GridColor = theme.GridLines; 

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2DataGridView)control);
        }
    }
}



