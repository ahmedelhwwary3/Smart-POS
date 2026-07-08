using SmartPOS_UILayer._Global;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Language;
using SmartPOS_UILayer.Preferences.Theme;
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
        public BaseDashboardUserControl()
        {
            InitializeComponent();
        }
         
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = ThemeManager.Current.WindowBackground;
            lblLastUpdatedValue.Text = DateTime.UtcNow.ToString(
                GlobalFormats.DashboardDateTime, LanguageManager.CurrentCulture);
            lblLastUpdatedValue.ForeColor = ThemeManager.Current.SecondaryText;
            lblSubtitle.ForeColor = ThemeManager.Current.SecondaryText;
            lblLastUpdatedText.ForeColor = ThemeManager.Current.PrimaryText;
            pnlSeperator.FillColor = ThemeManager.Current.SeparatorColor;
            pnlHeader.Margin = new Padding(0);
            pnlHeader.BorderRadius = 0;
            pnlHeader.BorderThickness = 0;
            pnlHeader.Padding = new Padding(0); 
            pnlHeader.BackColor= ThemeManager.Current.SurfaceBackground;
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
                GlobalFormats.DashboardDateTime, LanguageManager.CurrentCulture); }
        }
    }
}
