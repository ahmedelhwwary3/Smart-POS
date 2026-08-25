using Guna;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Helpers;
using SmartPOS_UILayer.Preferences;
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

namespace SmartPOS_UILayer.Dashboard
{
    public partial class ctrlDashboardKPICard : UserControl
    {
        protected IPreferencesManager Preferences;
        protected IServiceProvider ServiceProvider;
        public ctrlDashboardKPICard()
        {
            InitializeComponent(); 

            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider
                .GetRequiredService<IPreferencesManager>(); 
        }

        protected override void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;

            lblValue.Tag = LanguageKeys.NotAvailable;
            lblChangePercentage.Tag= LanguageKeys.ChangePercentage;
            lblChangePercentage.BackColor = pnlCard.FillColor;
            lblTitle.BackColor = pnlCard.FillColor;
            lblChangePercentage.BackColor = pnlCard.FillColor;

            lblChangePercentage.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblValue.ForeColor = Preferences.Theme.Current.PrimaryText;

            lblTitle.Font = SmartFonts.SectionTitle;
            lblValue.Font = SmartFonts.ScreenTitle;
            lblChangePercentage.Font = SmartFonts.BodyText;
            base.OnLoad(e);
            Preferences.ApplyAllFromCurrent(this); 
        }

        public string TitleTag
        {
            get => lblTitle.Text;
            set
            { 
                lblTitle.Tag = value;
            }
        }

        public string ValueTag
        {
            get => lblValue.Text;
            set
            {
                lblValue.Tag = value;
            }
        }

        public string ValueText
        {
            get => lblValue.Text;
            set
            {
                lblValue.Text = value;
            }
        }

        public decimal ChangePercentage
        {
            get => StringHelper.GetChangePercentage(lblChangePercentage.Text.Trim());
            set
            {
                lblChangePercentage.Text = $"{(int)value*100} %";
            }
        }


        public Image Icon
        {
            get => pbIcon.BackgroundImage;
            set
            {
                pbIcon.Image = value; 
            }
        }  

    }
}
