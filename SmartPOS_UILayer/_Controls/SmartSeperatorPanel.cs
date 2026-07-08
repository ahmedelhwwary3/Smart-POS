using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer._Controls
{
    public class SmartSeperatorPanel:Guna2Panel
    {
        public SmartSeperatorPanel()
        {
            BorderThickness = 0;
            BackColor = ThemeManager.Current.SeparatorColor;
        }
    }
}
