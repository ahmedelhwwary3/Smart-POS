using FluentValidation.Resources;
using SmartPOS_UILayer.Global.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Controls
{
    public partial class ctrlPasswordTextBox : UserControl
    {

        private char _passwordChar = '*';
        private bool _isPassword = true;
        [Browsable(true)]
        [Category("Appearance")]
        [Description("Change password visibility and change icon.")]
        [DefaultValue(false)]
        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;

                txtPassword.PasswordChar = _isPassword ?
                    _passwordChar : '\0';
                pbVisibility.Image = _isPassword ?
                    Resources.Icons.eye_show : Resources.Icons.eye_hide;
            }
        }

        public override string Text { get => txtPassword.Text; set => txtPassword.Text = value; }

        public void Clear() { txtPassword.Clear(); }
         

        public ctrlPasswordTextBox()
        {
            InitializeComponent();
        } 

        private void pbIcon_Click(object sender, EventArgs e)
        {
            IsPassword = !IsPassword;
        }
    }
}
