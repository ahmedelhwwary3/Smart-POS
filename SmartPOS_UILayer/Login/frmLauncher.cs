using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLauncher : Form
    {
        private readonly frmLogin _frmLogin;
        public frmLauncher(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lblWelcomeUser.Font = GlobalFonts.HeaderTitle;
            lblRole.Font = GlobalFonts.HeaderSubtitle;
            lblWelcomeUser.ForeColor = GlobalColors.UserName;
            lblRole.ForeColor = GlobalColors.UserRole;
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard frm = new frmDashboard();
            frm.ShowDialog();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            frmPOS frm = new frmPOS();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                 "Are you sure you want to exit SmartPOS?",
                 "Exit",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
