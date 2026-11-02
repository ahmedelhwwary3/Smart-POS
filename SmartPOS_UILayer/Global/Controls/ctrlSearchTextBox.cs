using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference;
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

namespace SmartPOS_UILayer.Global.Controls
{
    public partial class ctrlSearchTextBox : UserControl
    {
        public event EventHandler OnTextChanged;
        protected IServiceProvider Provider;
        protected IPreferencesManager Preferences;
        protected ILanguageApplier LanguageApplier;
        public ctrlSearchTextBox()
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
            Preferences.ApplyThemeFromCurrent(this);
            pbClear.Visible = false;
        }

        private void pbClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            pbClear.Visible = false;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            pbClear.Visible = txtSearch.Text.Length > 0;
            OnTextChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool IsEmpty
        {
            get=>txtSearch.Text.Length == 0;
        }

        public string PlaceHolderTag
        { 
            set
            {
                txtSearch.PlaceholderText = LanguageApplier.Get(value);
            }
            get => txtSearch.PlaceholderText;
        }

        public string Text
        {
            get => txtSearch.Text;
            set=> txtSearch.Text = value;
        }
    }
}
