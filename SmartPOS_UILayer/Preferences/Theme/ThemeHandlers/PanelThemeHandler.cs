using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class PanelThemeHandler : IControlThemeHandler<Panel>
    {
        public bool CanHandle(Control control)
        {
            return control is Panel;
        }

        public void Apply(Panel panel)
        {
            var theme = ThemeManager.Current;

            panel.BackColor = theme.SurfaceBackground;
        }

        public void Apply(Control control)
        {
            Apply((Panel)control);
        }
    }
}
