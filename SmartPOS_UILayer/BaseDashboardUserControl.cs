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

        private void BaseDashboardUserControl_Load(object sender, EventArgs e)
        {
            BackColor = ThemeManager.Current.WindowBackground;
            lblLastUpdated.Text=DateTime.UtcNow.ToString(
                GlobalFormats.DashboardDateTime,LanguageManager.CurrentCulture);
        }

        public string Title
        {
            get => lblTitle.Text;
            set
            { 
                lblTitle.Text = value;
                lblTitle.Tag= value;
            }
        }
         
        public DateTime LastUpdated
        {
            get => Convert.ToDateTime(lblLastUpdated.Text);
            set { lblTitle.Text = value.ToString(
                GlobalFormats.DashboardDateTime, LanguageManager.CurrentCulture); }
        }
    }
}
