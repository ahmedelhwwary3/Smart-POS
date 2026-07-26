using SmartPOS_UILayer.Global;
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

namespace SmartPOS_UILayer.CashSessions
{
    public partial class frmOpenNewShift : BaseForm
    {
        public event EventHandler OnLogout;
        private frmLogin _frmLogin;
        public frmOpenNewShift(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this,EventArgs.Empty);
            Session.User = null;
            _frmLogin.Show();
            this.Close();
        }
    }
}
