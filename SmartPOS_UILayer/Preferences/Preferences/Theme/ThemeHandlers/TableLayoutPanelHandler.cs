using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class TableLayoutPanelHandler : IControlThemeHandler<TableLayoutPanel>
    {
        private readonly IThemeManager _themeManager;
        public TableLayoutPanelHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control is TableLayoutPanel;
        }

        public void Apply(TableLayoutPanel table)
        {
            var theme = _themeManager.Current;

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
