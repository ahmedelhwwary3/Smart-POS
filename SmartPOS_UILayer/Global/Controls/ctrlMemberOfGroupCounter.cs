using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class ctrlMemberOfGroupCounter : UserControl
    {
        public class MemberNumberChangedEventArgs : EventArgs
        {
            public int MemberNumber { get; set; }
            public MemberNumberChangedEventArgs(int memberNumber)
            {
                MemberNumber = memberNumber;
            }
        }
        public event EventHandler<MemberNumberChangedEventArgs> OnMemberNumberChanged;
        protected IServiceProvider Provider;
        protected IPreferencesManager Preferences;
        protected ILanguageApplier LanguageApplier;
        private string _groupNumberPrefix;
        public ctrlMemberOfGroupCounter()
        {
            InitializeComponent();
            Provider = Program.ServiceProvider;
            if (Provider == null)
                return;

            LanguageApplier = Provider.GetRequiredService<ILanguageApplier>();
            Preferences = Provider.GetRequiredService<IPreferencesManager>();
        }



        protected override void OnLoad(EventArgs e)
        {
            if (Provider == null)
                return;

            base.OnLoad(e);
            SetLanguageKeys();
            Preferences.ApplyAllFromCurrent(this);
        }

        protected void SetLanguageKeys()
        {
            _groupNumberPrefix = LanguageApplier.Get(LanguageKeys.TotalNumber);
        }

        private void nudMemberNumber_ValueChanged(object sender, EventArgs e)
        {
            OnMemberNumberChanged?.Invoke(this,new MemberNumberChangedEventArgs((int)nudMemberNumber.Value));
        }

        public int MemberNumber
        {
            get => (int)nudMemberNumber.Value;
            set { nudMemberNumber.Value = value; }
        }

        public int GroupNumber
        {
            get => Convert.ToInt32(lblGroupNumber.Text);
            set 
            {
                lblGroupNumber.Text = $"{_groupNumberPrefix} {value}";
                nudMemberNumber.Maximum = value;
            }
        }
    }
}
