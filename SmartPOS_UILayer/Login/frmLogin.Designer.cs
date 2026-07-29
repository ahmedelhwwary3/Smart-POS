namespace SmartPOS_UILayer.Login
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtUserName = new Guna.UI2.WinForms.Guna2TextBox();
            btnExit = new Guna.UI2.WinForms.Guna2Button();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            errorProvider1 = new ErrorProvider(components);
            lblTitle = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblSubTitle = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblUserName = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblPassword = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblVersion = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            txtPassword = new SmartPOS_UILayer.Controls.ctrlPasswordTextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtUserName
            // 
            txtUserName.BorderRadius = 12;
            txtUserName.CustomizableEdges = customizableEdges1;
            txtUserName.DefaultText = "";
            txtUserName.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtUserName.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtUserName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtUserName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtUserName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtUserName.Font = new Font("Segoe UI", 9F);
            txtUserName.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtUserName.Location = new Point(36, 198);
            txtUserName.MaxLength = 50;
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "";
            txtUserName.SelectedText = "";
            txtUserName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtUserName.Size = new Size(276, 40);
            txtUserName.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.CustomizableEdges = customizableEdges3;
            btnExit.DisabledState.BorderColor = Color.DarkGray;
            btnExit.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExit.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExit.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExit.Font = new Font("Segoe UI", 9F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(186, 377);
            btnExit.Name = "btnExit";
            btnExit.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnExit.Size = new Size(130, 52);
            btnExit.TabIndex = 4;
            btnExit.Tag = "";
            btnExit.Text = "Exit";
            btnExit.Click += btnExit_Click;
            // 
            // btnLogin
            // 
            btnLogin.CustomizableEdges = customizableEdges5;
            btnLogin.DisabledState.BorderColor = Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogin.Font = new Font("Segoe UI", 9F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(36, 377);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnLogin.Size = new Size(130, 52);
            btnLogin.TabIndex = 3;
            btnLogin.Tag = "";
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(75, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(101, 15);
            lblTitle.SmartFont = SmartPOS_UILayer.Controls.Enums.enSmartLabelFont.ScreenTitle;
            lblTitle.TabIndex = 22;
            lblTitle.Text = "Smart Secure POS";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Location = new Point(107, 93);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(148, 15);
            lblSubTitle.SmartFont = SmartPOS_UILayer.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblSubTitle.SmartStyle = SmartPOS_UILayer.Controls.Enums.enSmartLabelStyle.Secondary;
            lblSubTitle.TabIndex = 23;
            lblSubTitle.Text = "Secure Retail Management";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(36, 180);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(63, 15);
            lblUserName.TabIndex = 24;
            lblUserName.Text = "User name";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(36, 249);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 25;
            lblPassword.Text = "Password";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(157, 473);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(38, 15);
            lblVersion.SmartFont = SmartPOS_UILayer.Controls.Enums.enSmartLabelFont.Caption;
            lblVersion.SmartStyle = SmartPOS_UILayer.Controls.Enums.enSmartLabelStyle.Muted;
            lblVersion.TabIndex = 26;
            lblVersion.Text = "V1.0.0";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.Transparent;
            txtPassword.IsPassword = true;
            txtPassword.Location = new Point(36, 267);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(276, 40);
            txtPassword.TabIndex = 1;
            // 
            // frmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnExit;
            ClientSize = new Size(351, 515);
            Controls.Add(txtPassword);
            Controls.Add(lblVersion);
            Controls.Add(lblPassword);
            Controls.Add(lblSubTitle);
            Controls.Add(lblTitle);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
            Controls.Add(txtUserName);
            Controls.Add(lblUserName);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            Tag = "";
            Text = "";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtUserName;  
        private Guna.UI2.WinForms.Guna2Button btnExit;
        private Guna.UI2.WinForms.Guna2Button btnLogin; 
        private ErrorProvider errorProvider1;
        private Controls.ctrlSmartLabel lblSubTitle;
        private Controls.ctrlSmartLabel lblTitle;
        private Controls.ctrlSmartLabel lblPassword;
        private Controls.ctrlSmartLabel lblUserName;
        private Controls.ctrlSmartLabel lblVersion;
        private Controls.ctrlPasswordTextBox txtPassword;
    }
}
