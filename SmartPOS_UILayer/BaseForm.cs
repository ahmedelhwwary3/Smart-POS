
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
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
            Preferences?.Apply(this);
        }
        
    }
}
