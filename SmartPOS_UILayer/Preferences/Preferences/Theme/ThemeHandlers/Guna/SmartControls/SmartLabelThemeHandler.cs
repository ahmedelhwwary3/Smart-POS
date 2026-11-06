using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls.Enums;
using SmartPOS_UILayer.Global.Controls;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.ThemeHandlers.Guna.SmartControls
{
    public class SmartLabelThemeHandler : IControlThemeHandler<ctrlSmartLabel>
    {
        private readonly IThemeManager _themeManager;
        public SmartLabelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(ctrlSmartLabel);
        }

        public void Apply(ctrlSmartLabel label)
        {
            var theme = _themeManager.Current;

            label.BackColor = Color.Transparent;

            // Text Color
            label.ForeColor = !label.Enabled
                ? theme.DisabledText
                : label.SmartStyle switch
                {
                    enSmartLabelStyle.Primary => theme.PrimaryText,
                    enSmartLabelStyle.Secondary => theme.SecondaryText,
                    enSmartLabelStyle.Muted => theme.MutedText,
                    enSmartLabelStyle.Disabled => theme.DisabledText,
                    _ => theme.PrimaryText
                };

            // Font
            label.Font = label.SmartFont switch
            {
                enSmartLabelFont.ScreenTitle => SmartFonts.ScreenTitle,
                enSmartLabelFont.SectionTitle => SmartFonts.SectionTitle,
                enSmartLabelFont.BodyText => SmartFonts.BodyText,
                enSmartLabelFont.Caption => SmartFonts.Caption,
                _ => SmartFonts.BodyText
            };
        }

        public void Apply(Control control)
        {
            Apply((ctrlSmartLabel)control);
        }
    }
}



