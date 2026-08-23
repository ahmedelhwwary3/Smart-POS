using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class BaseFormThemeHandler : IControlThemeHandler<frmBase>
    {
        private readonly IThemeManager _themeManager;
        public BaseFormThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control is frmBase;
        }

        public void Apply(frmBase form)
        {
            var theme = _themeManager.Current; 
            form.BackColor = theme.SurfaceBackground;
            form.ForeColor = theme.PrimaryText;  
        }

        public void Apply(Control control)
        {
            Apply((frmBase)control);
        }
    }
}



