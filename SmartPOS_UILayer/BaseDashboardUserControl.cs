using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Language;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer
{
    public partial class BaseDashboardUserControl : UserControl
    {
        private readonly IPreferencesManager _preferencesManager;
        public BaseDashboardUserControl()
        {
            InitializeComponent();
            _preferencesManager = ServiceManager.ServiceProvider
                .GetRequiredService<IPreferencesManager>();
        }
         
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = _preferencesManager.Theme.Current.WindowBackground;
            lblLastUpdatedValue.Text = DateTime.UtcNow.ToString(
                GlobalFormats.DashboardDateTime, _preferencesManager.Language.Current);
            lblLastUpdatedValue.ForeColor = _preferencesManager.Theme.Current.SecondaryText;
            lblSubtitle.ForeColor = _preferencesManager.Theme.Current.SecondaryText;
            lblLastUpdatedText.ForeColor = _preferencesManager.Theme.Current.PrimaryText;
            pnlSeperator.FillColor = _preferencesManager.Theme.Current.SeparatorColor;
            pnlHeader.Margin = new Padding(0);
            pnlHeader.BorderRadius = 0;
            pnlHeader.BorderThickness = 0;
            pnlHeader.Padding = new Padding(0); 
            pnlHeader.BackColor= _preferencesManager.Theme.Current.SurfaceBackground;
        }

        public string Title
        {
            get => lblTitle.Text;
            set
            { 
                lblTitle.Text = GlobalMethods.GetSeperatedString(value);
                lblTitle.Tag= value;
            }
        }

        public string Subitle
        {
            get => lblSubtitle.Text;
            set
            {
                lblSubtitle.Text = GlobalMethods.GetSeperatedString(value);
                lblSubtitle.Tag = value;
            }
        }

        public DateTime LastUpdated
        {
            get => Convert.ToDateTime(lblLastUpdatedValue.Text);
            set { lblTitle.Text = value.ToString(
                GlobalFormats.DashboardDateTime, _preferencesManager.Language.Current); }
        }
    }
}
