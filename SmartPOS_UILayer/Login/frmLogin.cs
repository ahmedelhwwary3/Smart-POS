using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLogin : BaseForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text= GetApplicationName();
        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            MinimumSize = new Size(379, 554);
            Size = new Size(379, 554);
        }
    }
}
