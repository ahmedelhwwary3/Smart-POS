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

namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    public partial class ctrlLicenseAlertCard : UserControl
    {
        private bool _isExpired;
        private DateTime _expirationDate;
        private int _daysRemaining;
        public ctrlLicenseAlertCard()
        {
            InitializeComponent();
        }

        public bool IsExpired
        {
            get => _isExpired; 
            set
            { 
                _isExpired= value;
                lblIsExpired.Text = value.ToString();
            } 
        }

        public string IsExpiredText
        {
            get => lblIsExpiredText.Text;
            set
            {
                lblIsExpiredText.Tag = value;
            }
        }

        public int DaysRemaining
        {
            get => _daysRemaining;
            set
            {
                _daysRemaining= value;
                lblDaysRemaining.Text=value.ToString();
            } 
        }

        public string DaysRemainingText
        {
            get => lblDaysRemainingText.Text;
            set
            {
                lblDaysRemainingText.Tag = value;
            }
        }

        public DateTime ExpirationDate
        {
            get => _expirationDate;
            set
            {
                _expirationDate = value;
                lblExpirationDate.Text =
                    value.ToString(GlobalFormats.DashboardDateTime);
            }
        }

        public string ExpirationDateText
        {
            get => lblExpirationDateText.Text;
            set
            {
                lblExpirationDateText.Tag=value;
            }
        }

        public enDashboardAlertType AlertType { get => enDashboardAlertType.LicenseExpiring; }
    }
}
