using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.ThemeHandlers
{
    public class LinkLabelThemeHandler:IControlThemeHandler<LinkLabel>
    {
        private IThemeManager _themeManager;
        public LinkLabelThemeHandler(IThemeManager themeManager)
        {
            _themeManager=themeManager;
        }

        public void Apply(LinkLabel link)
        {
            var theme = _themeManager.Current;

            link.Font = SmartFonts.Caption;

            link.LinkColor = theme.SecondaryText;
            link.ActiveLinkColor = theme.PrimaryColor;       
            link.VisitedLinkColor = theme.SecondaryText;    
            link.DisabledLinkColor = theme.DisabledText;

            link.LinkBehavior = LinkBehavior.HoverUnderline;
        }

        public void Apply(Control control)
        {
            Apply((LinkLabel)control);
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(LinkLabel);
        }
    }
}
