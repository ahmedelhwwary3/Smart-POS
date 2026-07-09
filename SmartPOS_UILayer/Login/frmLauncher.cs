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
            _frmLogin=frm;
        }
    }
}
