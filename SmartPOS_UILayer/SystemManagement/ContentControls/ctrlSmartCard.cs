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

namespace SmartPOS_UILayer.SystemManagement.ContentControls
{
    public partial class ctrlSmartCard : UserControl
    {
        private readonly IPreferencesManager _preferencesManager;
        private readonly IServiceProvider ServiceProvider;
        public ctrlSmartCard()
        {
            InitializeComponent();
            if (ServiceProvider == null)
                return;

            _preferencesManager = ServiceProvider
                .GetRequiredService<IPreferencesManager>();

            lblDescription.BackColor = pnlCard.FillColor;
            lblTitle.BackColor = pnlCard.FillColor;
            lblValue.BackColor = pnlCard.FillColor;
            pnlCard.Radius = _preferencesManager.Theme.Current.BorderRadius;
        }

        public string Title
        {
            get => lblTitle.Text;
            set
            {
                lblTitle.Text =
                GlobalMethods.GetSeperatedString(value);
                lblTitle.Tag = value;
            }
        }

        public string Value
        {
            get => lblValue.Text;
            set
            {
                lblValue.Text =
                    GlobalMethods.GetSeperatedString(value);
                lblValue.Tag = value;
            }
        }

        public string Description
        {
            get => lblDescription.Text;
            set
            {
                lblDescription.Text =
                    GlobalMethods.GetSeperatedString(value);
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
