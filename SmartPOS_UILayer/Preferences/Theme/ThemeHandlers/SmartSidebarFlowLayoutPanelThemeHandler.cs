using SmartPOS_UILayer.Controls;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers;

public class SmartSidebarFlowLayoutPanelThemeHandler
    : IControlThemeHandler<ctrlSmartSidebarFlowLayoutPanel>
{
    public bool CanHandle(Control control)
    {
        return control.GetType() == typeof(ctrlSmartSidebarFlowLayoutPanel);
    }

    public void Apply(ctrlSmartSidebarFlowLayoutPanel panel)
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
        Apply((ctrlSmartSidebarFlowLayoutPanel)control);
    }
}
