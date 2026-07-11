using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Controls
{
    public class ctrlSmartSidebarButton:Guna2Button
    {
        private readonly Font _normalFont = new("Segoe UI", 10, FontStyle.Regular);
        private readonly Font _boldFont = new("Segoe UI", 10, FontStyle.Bold);
        private readonly IPreferencesManager _preferencesManager;
        public ctrlSmartSidebarButton()
        {
            _preferencesManager = ServiceManager.ServiceProvider
           .GetRequiredService<IPreferencesManager>();

            ButtonMode = ButtonMode.RadioButton;

            Cursor = Cursors.Hand;

            Animated = true;

            TextAlign = HorizontalAlignment.Left;

            ImageAlign = HorizontalAlignment.Left;

            BorderThickness = 0;

            UseTransparentBackground = true;

            Height = 42;
            ImageOffset = new Point(8, 0);
            TextOffset = new Point(24, 0);
            Padding = new Padding(12, 0, 0, 0);
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            this.Font = this.Checked ? _boldFont : _normalFont; 
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!Checked)
                return;

            using var brush = new SolidBrush(_preferencesManager.ThemeManager.CurrentTheme.SidebarIndicator);

            e.Graphics.FillRectangle(
                brush,
                0,
                0,
                4,
                Height);
        }
    }
}
