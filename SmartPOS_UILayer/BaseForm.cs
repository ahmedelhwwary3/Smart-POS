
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
        protected PreferenceManager? Preferences;
        protected Dictionary<string, Control> ValidationControls;

        public BaseForm()
        { 
            InitializeComponent();
            Preferences = ServiceManager.ServiceProvider?
                .GetRequiredService<PreferenceManager>(); 
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);  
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
         
        protected void Exit()
        {
            if (MessageBox.Show(
                 "Are you sure you want to exit SmartPOS?",
                 "Exit",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}
