using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class FlowLayoutPanelThemeHandler : IControlThemeHandler<FlowLayoutPanel>
    {
        private readonly IThemeManager _themeManager;
        public FlowLayoutPanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(FlowLayoutPanel);
        }

        public void Apply(FlowLayoutPanel panel)
        {
            var theme = _themeManager.Current;

            panel.SuspendLayout();

            panel.BackColor = theme.WindowBackground;

            panel.Margin = Padding.Empty;
            panel.Padding = Padding.Empty;  

            panel.ResumeLayout();
        }

        public void Apply(Control control)
        {
            Apply((FlowLayoutPanel)control);
        }
    }
}


