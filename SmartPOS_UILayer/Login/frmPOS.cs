using SmartPOS_UILayer.CashSessions;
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
    public partial class frmPOS : BaseForm
    {
        private readonly frmLogin _frmLogin;
        public frmPOS(
            frmLogin frmLogin,
            frmOpenNewShift? frmOpenNewShift=null)
        {
            InitializeComponent(); 
            _frmLogin=frmLogin;
            frmOpenNewShift?.Close();
        }
    }
}
