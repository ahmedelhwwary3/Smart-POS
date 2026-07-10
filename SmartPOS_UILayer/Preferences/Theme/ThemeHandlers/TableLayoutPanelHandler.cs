using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class TableLayoutPanelHandler : IControlThemeHandler<TableLayoutPanel>
    {
        public bool CanHandle(Control control)
        {
            return control is TableLayoutPanel;
        }

        public void Apply(TableLayoutPanel table)
        {
            var theme = ThemeManager.Current;

            table.BackColor = theme.WindowBackground;
            
            table.Margin = Padding.Empty;
            table.Padding = Padding.Empty;

            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
        }

        public void Apply(Control control)
        {
            Apply((TableLayoutPanel)control);
        }
    }
}
