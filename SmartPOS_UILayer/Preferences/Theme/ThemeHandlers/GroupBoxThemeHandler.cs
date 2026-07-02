using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class GroupBoxThemeHandler : IControlThemeHandler<GroupBox>
    {
        public bool CanHandle(Control control)
        {
            return control is GroupBox;
        }

        public void Apply(GroupBox groupBox)
        {
            var theme = ThemeManager.Current;

            groupBox.BackColor = Color.Transparent;
            groupBox.ForeColor = theme.PrimaryText;
             
        }

        public void Apply(Control control)
        {
            Apply((GroupBox)control);
        }
    }
}
