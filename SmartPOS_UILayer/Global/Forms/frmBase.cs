
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier; 

namespace SmartPOS_UILayer.Global.Forms
{
    public partial class frmBase : Form  
    {
        protected IPreferencesManager Preferences;
        protected ILanguageApplier LanguageApplier;
        protected Dictionary<string, Control> ValidationControls;
        protected IServiceProvider ServiceProvider;

        public frmBase()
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

        protected virtual void SetUserData() { }

        protected virtual void CustomizeFormControls()
        {

        }

        protected virtual void SetFormValues()
        {

        }

        protected void SetPanelsToDafaultBorder(List<Guna2Panel> panels)
        {
            foreach (var pnl in panels)
            {
                pnl.BorderRadius = 0;
                pnl.BorderThickness = 0;
            }
        }

        protected void SetGuna2PanelsToDafaultBorder(Control control=null)
        {
            if (control == null)
                control = this;

            if (control.GetType() == typeof(Guna2Panel))
            {
                var pnl = control as Guna2Panel;
                pnl.BorderRadius = 0;
                pnl.BorderThickness = 0;
            }

            foreach (Control ctrl in control.Controls)
            {
                SetGuna2PanelsToDafaultBorder(ctrl);
            }
        }

        protected string GetApplicationVersion()
        {
           return Program.Configuration.GetSection("Application").GetSection("Version").Value
                ??throw new Exception("Application Version is not configured"); 
        }

        protected string GetDeveloperWhatsApp()
        {
            return Program.Configuration.GetSection("Developer").GetSection("WhatsApp").Value
                 ?? throw new Exception("Developer  WhatsApp is not configured");
        }

        protected string GetDeveloperEmail()
        {
            return Program.Configuration.GetSection("Developer").GetSection("Email").Value
                 ?? throw new Exception("Developer Email is not configured");
        }

        protected string GetDeveloperName()
        {
            return Program.Configuration.GetSection("Developer").GetSection("Name").Value
                 ?? throw new Exception("Developer Name is not configured");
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
