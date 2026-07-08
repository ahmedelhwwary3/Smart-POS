using SmartPOS_UILayer._Preferences.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Guna;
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

        private readonly List<IGenericControlThemeHandler> _handlers = new()
        {
            new FormThemeHandler(),
            new LabelThemeHandler(),
            new TableLayoutPanelHandler(),
            new FlowLayoutPanelThemeHandler(),
            new PanelThemeHandler(),
             
            new SmartSidebarFlowLayoutPanelThemeHandler(),
            new Guna2CheckBoxThemeHandler(),
            new Guna2SidebarButtonThemeHandler(),
            new Guna2PrimaryButtonThemeHandler(),
            new Guna2CircleButtonThemeHandler(),
            new Guna2ComboBoxThemeHandler(),
            new Guna2CustomGradientPanelThemeHandler(),
            new Guna2DataGridViewThemeHandler(),
            new Guna2DateTimePickerThemeHandler(),
            new Guna2GradientButtonThemeHandler(),
            new Guna2GradientCircleButtonThemeHandler(),
            new Guna2GradientPanelThemeHandler(),
            new Guna2GroupBoxThemeHandler(),
            new Guna2HScrollBarThemeHandler(),
            new Guna2HtmlLabelThemeHandler(),
            new Guna2ImageButtonThemeHandler(),
            new Guna2ImageCheckBoxThemeHandler(),
            new Guna2ImageRadioButtonThemeHandler(),
            new Guna2NumericUpDownThemeHandler(),
            new Guna2PanelThemeHandler(),
            new Guna2PictureBoxThemeHandler(),
            new Guna2ProgressBarThemeHandler(),
            new Guna2RadioButtonThemeHandler(),
            new Guna2SeparatorThemeHandler(),
            new Guna2TabControlThemeHandler(),
            new Guna2TabPageThemeHandler(),
            new Guna2TextBoxThemeHandler(),
            new Guna2TileButtonThemeHandler(),
            new Guna2ToggleSwitchThemeHandler(),
            new Guna2TrackBarThemeHandler(),
            new Guna2VScrollBarThemeHandler(),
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
