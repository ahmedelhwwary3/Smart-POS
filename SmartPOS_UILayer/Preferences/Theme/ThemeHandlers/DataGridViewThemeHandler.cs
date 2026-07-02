using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class DataGridViewThemeHandler : IControlThemeHandler<DataGridView>
    {
        public bool CanHandle(Control control)
        {
            return control is DataGridView;
        }

        public void Apply(DataGridView grid)
        {
            var theme = ThemeManager.Current;

            grid.BackgroundColor = theme.GridBackground;
            grid.GridColor = theme.GridLines;

            grid.DefaultCellStyle.BackColor = theme.GridRowBackground;
            grid.DefaultCellStyle.ForeColor = theme.PrimaryText;

            grid.AlternatingRowsDefaultCellStyle.BackColor = theme.GridAlternateRowBackground;

            grid.DefaultCellStyle.SelectionBackColor = theme.GridSelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = theme.GridSelectedText;

            grid.ColumnHeadersDefaultCellStyle.BackColor = theme.GridHeaderBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = theme.GridHeaderText;

            grid.EnableHeadersVisualStyles = false;
             
        }

        public void Apply(Control control)
        {
            Apply((DataGridView)control);
        }
    }
}
