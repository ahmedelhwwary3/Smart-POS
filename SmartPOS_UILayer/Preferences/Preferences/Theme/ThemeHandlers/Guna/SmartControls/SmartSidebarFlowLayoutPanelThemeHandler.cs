using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

public class SmartSidebarFlowLayoutPanelThemeHandler
    : IControlThemeHandler<ctrlSmartSidebarFlowLayoutPanel>
{
    private readonly IThemeManager _themeManager;
    public SmartSidebarFlowLayoutPanelThemeHandler(IThemeManager themeManager)
    {
        _themeManager = themeManager;
    }
    public bool CanHandle(Control control)
    {
        return control.GetType() == typeof(ctrlSmartSidebarFlowLayoutPanel);
    }

    public void Apply(ctrlSmartSidebarFlowLayoutPanel panel)
    {
        var theme = _themeManager.Current;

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


