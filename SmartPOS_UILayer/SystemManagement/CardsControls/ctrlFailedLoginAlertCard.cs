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
    public partial class ctrlFailedLoginAlertCard : UserControl
    { 
        private int _userId;
        private bool _isEmptyCard;
        private int _attemptsCount;
        public ctrlFailedLoginAlertCard()
        {
            InitializeComponent();
        }

        public int AttemptsCount
        {
            get => _attemptsCount;
            set
            {
                _attemptsCount = value;
                lblAttemptsCount.Text = value.ToString();
            }
        }

        public string FailedAttemptsText
        {
            get => lblAttempts.Text;
            set
            {
                lblAttempts.Tag = value;
            }
        }

        public string UserName
        {
            get => lblUserName.Text;
            set
            {
                lblUserName.Text = value;
            }
        }

        public int UserId
        {
            get => _userId;
            set
            {
                _userId = value;
            }
        }
         
        public bool EmptyCard
        {
            get => _isEmptyCard;
            set
            {
                lblNoAlerts.Visible = value;
                _isEmptyCard = value;
                 
                pbIcon.Visible = !_isEmptyCard;
                lblAttempts.Visible = !_isEmptyCard;
                lblAttemptsCount.Visible = !_isEmptyCard;
                lblUserName.Visible = !_isEmptyCard;
            }
        }

        public enDashboardAlertType AlertType { get => enDashboardAlertType.FailedLogin; }
    }
}
