using RepositoryLayer.Repositories.Invoices.Enums;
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

namespace SmartPOS_UILayer.SystemManagement.ContentControls
{
    public partial class ctrlSmartAlertPanel : UserControl
    {
        private enDashboardAlertType? _alertType;
        public ctrlSmartAlertPanel()
        {
            InitializeComponent();
        }

        public string AlertMessage
        {
            get => lblAlert.Text; 
            set
            {
                lblAlert.Text = GlobalMethods.GetSeperatedString(value);
                lblAlert.Tag = value;
            }
        }

        public bool ShowAlertIcon
        {
            get => pbAlert.Visible;
            set => pbAlert.Visible = value;
        }

        public enDashboardAlertType? AlertType
        {
            get => _alertType;
            set => _alertType = value;
        }

    }
}
