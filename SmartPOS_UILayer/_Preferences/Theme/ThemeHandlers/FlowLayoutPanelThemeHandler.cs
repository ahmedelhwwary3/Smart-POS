using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class FlowLayoutPanelThemeHandler : IControlThemeHandler<FlowLayoutPanel>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(FlowLayoutPanel);
        }

        public void Apply(FlowLayoutPanel panel)
        {
            var theme = ThemeManager.Current;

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
