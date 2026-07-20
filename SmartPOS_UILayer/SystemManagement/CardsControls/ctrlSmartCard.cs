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
    public partial class ctrlSmartCard : UserControl
    {
        protected IPreferencesManager Preferences;
        protected IServiceProvider ServiceProvider;
        public ctrlSmartCard()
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
            lblTitle.ForeColor = Preferences.Theme.Current.PrimaryColor;
            lblValue.ForeColor = Preferences.Theme.Current.PrimaryText;

            lblTitle.Font = GlobalFonts.MainTitle;
            lblValue.Font= GlobalFonts.HeaderTitle;
            lblDescription.Font = GlobalFonts.HeaderSubtitle;
            pnlCard.Radius = Preferences.Theme.Current.BorderRadius;
        }

        public string Title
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

        public string Description
        {
            get => lblDescription.Text;
            set
            { 
                lblDescription.Tag = value;
            }
        }


        public Image Icon
        {
            get => pbIcon.Image;
            set
            {
                pbIcon.Image = value; 
            }
        } 


    }
}
