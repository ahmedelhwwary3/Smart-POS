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

namespace SmartPOS_UILayer.SystemMangement
{
    public partial class ctrlDashboard : BaseDashboardUserControl
    {
        public ctrlDashboard()
        {
            InitializeComponent();
        }

        private void ctrlDashboard_Load(object sender, EventArgs e)
        { 
            Title = "Dashboard";
            Subitle = "SystemOverview";
        } 
    }
}
