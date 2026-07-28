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

namespace SmartPOS_UILayer.Users
{
    public partial class frmChangePassword : Form
    {
        private readonly frmLogin _frmLogin;
        public frmChangePassword(frmLogin frmLogin=null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }
    }
}
