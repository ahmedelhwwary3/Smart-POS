using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class frmPOS : frmBase
    {
        public event EventHandler OnLogout;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        public frmPOS(
            frmLogin frmLogin=null, frmLauncher frmLauncher = null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _frmLauncher = frmLauncher;
            FormClosed += btnLogout_Click;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty); 
            if (_frmLauncher != null)
            {
                _frmLauncher.Show();
            }
            else
            {
                Session.User = null;
                _frmLogin.Show();
            } 
            this.Close();
        }
    }
}
