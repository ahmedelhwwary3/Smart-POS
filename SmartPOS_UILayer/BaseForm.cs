
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer
{
    public partial class BaseForm : Form  
    {
        protected IPreferencesManager Preferences;
        protected ILanguageApplier LanguageApplier;
        protected Dictionary<string, Control> ValidationControls;
        protected IServiceProvider ServiceProvider;

        public BaseForm()
        {
            InitializeComponent();
            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider
                .GetRequiredService<IPreferencesManager>();

            LanguageApplier = ServiceProvider
                .GetRequiredService<ILanguageApplier>();
        }
        protected override void OnLoad(EventArgs e)
        { 
            base.OnLoad(e);  
            Preferences?.ApplyAllFromCurrent(this);
        } 
           
        protected virtual void SetLanguageKeys()
        {

        }

        protected string GetApplicationVersion()
        {
           return Program.Configuration.GetSection("Application").GetSection("Version").Value
                ??throw new Exception("Application Version is not configured"); 
        }


        protected string GetApplicationName()
        {
            return Program.Configuration.GetSection("Application").GetSection("Name").Value
                 ?? throw new Exception("Application Name is not configured");
        }
         
        protected void Exit()
        {
            if (MessageBox.Show(
                 LanguageApplier.Get(LanguageKeys.ExitAppText),
                 LanguageApplier.Get(LanguageKeys.Exit),
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}
