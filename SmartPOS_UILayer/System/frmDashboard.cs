using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
using SmartPOS_UILayer._Global;
using SmartPOS_UILayer.Global;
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

namespace SmartPOS_UILayer.NewFolder
{
    public partial class frmDashboard : BaseForm
    {
        private readonly Font _normalFont = new("Segoe UI", 10, FontStyle.Regular);
        private readonly Font _boldFont = new("Segoe UI", 10, FontStyle.Bold);

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
        }

        private void frmDashboard_Shown(object sender, EventArgs e)
        {
            btnNotifications.FillColor = Color.Transparent;
            btnSearch.FillColor = Color.Transparent;
            lblUserRole.ForeColor = GlobalColors.UserRole;
            lblUserName.ForeColor = GlobalColors.UserName;
        }

        private void btnDashboard_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is not Guna.UI2.WinForms.Guna2Button btn)
                return;

            btn.Font = btn.Checked? _boldFont : _normalFont;
        }
    }
}
