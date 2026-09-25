using SmartPOS_UILayer.Global.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Global.Forms
{
    public partial class dlgBase : frmBase
    { 
        public dlgBase()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void SetLanguageKeys()
        {
             
        }
    }
}
