using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Controls
{
    public class ctrlSmartSeperatorPanel:Guna2Panel
    {
        private readonly IThemeManager _themeManager;
        public ctrlSmartSeperatorPanel()
        {
            _themeManager = ServiceManager.ServiceProvider
                .GetRequiredService<IThemeManager>();
            BorderThickness = 0;
            BackColor = _themeManager.CurrentTheme.SeparatorColor;
        }
    }
}
