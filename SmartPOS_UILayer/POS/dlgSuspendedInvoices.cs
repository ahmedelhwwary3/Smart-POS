 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class dlgSuspendedInvoices : dlgBase
    {
        public dlgSuspendedInvoices()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.SuspendendInvoices;
        }


    }
}
