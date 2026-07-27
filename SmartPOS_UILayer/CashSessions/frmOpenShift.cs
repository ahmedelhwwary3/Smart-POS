using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ServiceLayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using System.Windows.Forms;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.CashSessions.Results;

namespace SmartPOS_UILayer.CashSessions
{
    public partial class frmOpenNewShift : BaseForm
    {
        public event EventHandler OnLogout;
        private frmLogin _frmLogin;
        private ICashSessionService _cashSessionService;
        public frmOpenNewShift(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;

            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>();

            _cashSessionService = ServiceProvider
             .GetRequiredService<ICashSessionService>();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty);
            Session.User = null;
            _frmLogin.Show();
            this.Close();
        }

        protected override async void OnLoad(EventArgs e)
        {
            SetLanguageKeys();
            base.OnLoad(e);

            decimal? openningCash = await _cashSessionService
                .GetLastCashSessionOpenningBalanceAsync();
            numOpenningBalance.Value = openningCash ?? 0m;
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.OpenCashShiftForm;
            lblOpenningBalance.Tag = LanguageKeys.OpenningBalance;
            lblTitle.Tag = LanguageKeys.OpenCashShift;
            btnLogout.Tag = LanguageKeys.Login;
            btnOpenShift.Tag = LanguageKeys.OpenShift;
        }

        private async void btnOpenShift_Click(object sender, EventArgs e)
        {
            var dto = new OpenNewShiftDTO
            {
                OpeningCash = numOpenningBalance.Value,
                UserId = Session.User.Id
            };
            var result = await _cashSessionService.OpenNewShiftAsync(dto);
            HandleOpenNewShiftCases(result);
        }

        private void HandleOpenNewShiftCases(OpenNewShiftResult result)
        {
            switch (result.Status)
            {
                case enOpenNewShiftStatus.NegativeCashBalance:
                    {
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.NegativeCashBalanceText),
                            LanguageApplier.Get(LanguageKeys.NegativeCashBalanceTitle),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        break;
                    }

                case enOpenNewShiftStatus.OpenShiftExists:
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
                        frmPOS frm = new frmPOS(_frmLogin,this);
                        frm.ShowDialog();
                        break;
                    }
            }
        } 
    }
}
