using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.CashSessions.Results;
using ServiceLayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.POS;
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
    public partial class frmOpenCashSession : frmBase
    {
        public event EventHandler OnLogout;
        private readonly frmLogin _frmLogin;
        private readonly frmLauncher _frmLauncher;
        private ICashSessionService _cashSessionService;
        public frmOpenCashSession(frmLogin frmLogin=null,frmLauncher frmLauncher=null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _frmLauncher= frmLauncher;
            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>(); 
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty);
            Session.User = null;
            if (_frmLauncher != null)
            {
                _frmLauncher.Show(); 
            }
            else
            {
                _frmLogin.Show(); 
            }
            this.Close(); 
        }

        protected override async void OnLoad(EventArgs e)
        {  
            decimal? openningCash = await _cashSessionService
                .GetLastCashSessionOpenningBalanceAsync();
            numOpenningBalance.Value = openningCash ?? 0m;
            SetLanguageKeys();
            base.OnLoad(e);
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.OpenCashShiftForm;
            lblOpenningBalance.Tag = LanguageKeys.OpenningBalance;
            lblTitle.Tag = LanguageKeys.OpenCashShift;
            btnLogout.Tag = LanguageKeys.Logout;
            btnOpenShift.Tag = LanguageKeys.OpenShift;
        }

        private async void btnOpenShift_Click(object sender, EventArgs e)
        {
            var request = new OpenCashSessionRequest
            {
                OpeningCash = numOpenningBalance.Value,
                UserId = Session.User.Id
            };
            var result = await _cashSessionService.OpenNewShiftAsync(request);
            HandleOpenNewShiftCases(result);
        }

        private void HandleOpenNewShiftCases(OpenNewShiftResult result)
        {
            switch (result.Status)
            {
                case enOpenCashSessionStatus.NegativeCashBalance:
                    {
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.NegativeCashBalanceText),
                            LanguageApplier.Get(LanguageKeys.NegativeCashBalanceTitle),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        break;
                    }

                case enOpenCashSessionStatus.OpenShiftExists:
                    {
                        MessageBox.Show(
                          LanguageApplier.Get(LanguageKeys.OpenShiftExistsText),
                          LanguageApplier.Get(LanguageKeys.OpenShiftExistsTitle),
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error);
                        break;
                    }

                default: // Succeeded
                    {
                        Session.Cash = result.Cash;
                        frmPOS frm = new frmPOS(_frmLogin);
                        this.Hide();
                        frm.ShowDialog();
                        this.Close();
                        break;
                    }
            }
        } 
    }
}
