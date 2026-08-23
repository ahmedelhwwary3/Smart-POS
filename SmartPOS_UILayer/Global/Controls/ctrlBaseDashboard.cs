using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global; 
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Global.Controls
{
    public partial class ctrlBaseDashboard : UserControl
    {
        protected IPreferencesManager Preferences;
        protected IServiceProvider ServiceProvider; 
        protected ILanguageApplier LanguageApplier;
        public ctrlBaseDashboard()
        {
            InitializeComponent();
            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider.GetRequiredService<IPreferencesManager>();
            LanguageApplier = ServiceProvider.GetRequiredService<ILanguageApplier>();
        }

        protected virtual void SetLanguageKeys() { }

        protected override void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;
            
            base.OnLoad(e);
            Preferences.ApplyAllFromCurrent(this); 
            BackColor = Preferences?.Theme?.Current?.WindowBackground??Color.White;
            lblLastUpdatedValue.Text = DateTime.UtcNow.ToString(
                GlobalFormats.DashboardDateTime, Preferences?.Language?.Current??CultureInfo.CurrentCulture);
            lblLastUpdatedValue.ForeColor = Preferences?.Theme?.Current?.SecondaryText??Color.White;
            lblSubtitle.ForeColor = Preferences?.Theme?.Current?.SecondaryText??Color.Red;
            lblLastUpdatedText.ForeColor = Preferences?.Theme?.Current?.PrimaryText??Color.White;
            pnlSeperator.FillColor = Preferences?.Theme?.Current?.SeparatorColor ?? Color.White;

            pnlSeperator.Margin = new Padding(0);
            pnlSeperator.BorderRadius = 0;
            pnlSeperator.BorderThickness = 0;
            pnlSeperator.Padding = new Padding(0);
            pnlSeperator.BackColor = Preferences?.Theme?.Current?.SurfaceBackground ?? Color.White;
            pnlHeader.Margin = new Padding(0);
            pnlHeader.BorderRadius = 0;
            pnlHeader.BorderThickness = 0;
            pnlHeader.Padding = new Padding(0); 
            pnlHeader.BackColor= Preferences?.Theme?.Current?.SurfaceBackground ??Color.White;
        }

        public string TitleTag
        {
            get => lblTitle.Text;
            set
            {  
                lblTitle.Tag= value;
            }
        }

        public string SubitleTag
        {
            get => lblSubtitle.Text;
            set
            { 
                lblSubtitle.Tag = value;
            }
        }

        public DateTime LastUpdated
        {
            get => Convert.ToDateTime(lblLastUpdatedValue.Text);
            set { lblTitle.Text = value.ToString(
                GlobalFormats.DashboardDateTime, Preferences?.Language?.Current??CultureInfo.CurrentCulture); }
        }
    }
}
