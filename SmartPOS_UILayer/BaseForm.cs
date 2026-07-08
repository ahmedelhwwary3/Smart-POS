
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Theme;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer
{
    public partial class BaseForm : Form
    {
        protected PreferenceManager? Preferences =>
            ServiceManager.ServiceProvider?.GetService<PreferenceManager>();

        public BaseForm()
        { 
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            MinimumSize = new Size(1366, 768); 
            StartPosition =FormStartPosition.CenterScreen;

            Preferences?.Apply(this);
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

    }
}
