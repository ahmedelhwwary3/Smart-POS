using Guna;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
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

namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    public partial class ctrlKPICard : UserControl
    {
        protected IPreferencesManager Preferences;
        protected IServiceProvider ServiceProvider;
        public ctrlKPICard()
        {
            InitializeComponent(); 

            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider
                .GetRequiredService<IPreferencesManager>();

            lblDescription.BackColor = pnlCard.FillColor;
            lblTitle.BackColor = pnlCard.FillColor;
            lblDescription.BackColor = pnlCard.FillColor;

            lblDescription.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblValue.ForeColor = Preferences.Theme.Current.PrimaryText;

            lblTitle.Font = SmartFonts.SectionTitle;
            lblValue.Font= SmartFonts.ScreenTitle;
            lblDescription.Font = SmartFonts.BodyText;
            pnlCard.Radius = Preferences.Theme.Current.BorderRadius;
        }

        public string TitleTag
        {
            get => lblTitle.Text;
            set
            { 
                lblTitle.Tag = value;
            }
        }

        public string Value
        {
            get => lblValue.Text;
            set
            { 
                lblValue.Tag = value;
            }
        }

        public string DescriptionTag
        {
            get => lblDescription.Text;
            set
            { 
                lblDescription.Tag = value;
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
