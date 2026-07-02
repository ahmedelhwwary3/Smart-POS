using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme
{
    public class ThemeApplier:IPreferenceApplier
    {
        private static ThemeStyle Theme => ThemeManager.Current;

        private readonly List<IGenericControlThemeHandler> _handlers = new()
        {
            new FormThemeHandler(),
            new LabelThemeHandler(),
            new ButtonThemeHandler(),
            new TextBoxThemeHandler(),
            new CheckBoxThemeHandler(),
            new RadioButtonThemeHandler(),
            new GroupBoxThemeHandler(),
            new PanelThemeHandler(),
            new DataGridViewThemeHandler()
        };

        public void Apply(Control control)
        {
            foreach (var handler in _handlers)
            {
                if (handler.CanHandle(control))
                {
                    handler.Apply(control);
                    return;
                }
            }
        } 
    }
}
