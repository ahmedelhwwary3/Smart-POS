
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences; 
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer
{
    public partial class BaseForm : Form
    {
        protected IPreferencesManager? PreferencesManager;
        protected Dictionary<string, Control> ValidationControls;

        public BaseForm()
        { 
            InitializeComponent();
            PreferencesManager = ServiceManager.ServiceProvider?
                .GetRequiredService<IPreferencesManager>(); 
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);  
            PreferencesManager?.ApplyAll(this);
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
