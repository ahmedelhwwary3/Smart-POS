using SmartPOS_UILayer._Controls;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers;

public class SmartSidebarFlowLayoutPanelThemeHandler
    : IControlThemeHandler<SmartSidebarFlowLayoutPanel>
{
    public bool CanHandle(Control control)
    {
        return control.GetType() == typeof(SmartSidebarFlowLayoutPanel);
    }

    public void Apply(SmartSidebarFlowLayoutPanel panel)
    {
        var theme = ThemeManager.Current;

        panel.SuspendLayout();

        panel.BackColor = theme.SidebarBackground;

        panel.Margin = Padding.Empty;
        panel.Padding = Padding.Empty;

        panel.ResumeLayout();
    }

    public void Apply(Control control)
    {
        Apply((SmartSidebarFlowLayoutPanel)control);
    }
}
