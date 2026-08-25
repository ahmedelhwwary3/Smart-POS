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
            this.FormClosed += btnLogout_Click;
            _frmLogin = frmLogin;
            _frmLauncher= frmLauncher;
            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>(); 
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty);
             
            if (_frmLauncher != null)
            {
                _frmLauncher.Show(); 
            }
            else
            {
                Session.User = null;
                _frmLogin.Show();
            } 
            this.Close();
        }

        protected override async void OnLoad(EventArgs e)
        {  
            var openningCash = await _cashSessionService
                .GetCashSessionOpenningDataAsync(); 
            numOpenningBalance.Value = openningCash?.OpeningCash ?? 0m;
            numOpenningBalance.Maximum= openningCash?.MaxCashSessionOpeningBalance ?? 100_000M;
            SetLanguageKeys();
            base.OnLoad(e);
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.OpenCashShiftForm;
            lblOpenningBalance.Tag = LanguageKeys.OpenningBalance;
            lblTitle.Tag = LanguageKeys.OpenCashShift;
            btnLogout.Tag = LanguageKeys.Close;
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
                            LanguageApplier.Get(LanguageKeys.NegativeCashBalanceCaption),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        break;
                    }

                case enOpenCashSessionStatus.OpenShiftExists:
                    {
                        MessageBox.Show(
                          LanguageApplier.Get(LanguageKeys.OpenShiftExistsText),
                          LanguageApplier.Get(LanguageKeys.OpenShiftExistsCaption),
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error);
                        break;
                    }

                default: // Succeeded
                    {
                        Session.Cash = result.Cash;
                        frmPOS frm = new frmPOS(_frmLogin,_frmLauncher);
                        this.Hide();
                        frm.ShowDialog();
                        this.Close();
                        break;
                    }
            }
        } 
    }
}
