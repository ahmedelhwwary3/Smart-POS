namespace SmartPOS_UILayer.Users
{
    partial class frmChangePassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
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
            lblConfirmPassword = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblCurrentPassword = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            lblNewPassword = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            txtCurrentPassword = new SmartPOS_UILayer.Controls.ctrlPasswordTextBox();
            txtNewPassword = new SmartPOS_UILayer.Controls.ctrlPasswordTextBox();
            txtConfirmPassword = new SmartPOS_UILayer.Controls.ctrlPasswordTextBox();
            lblTitle = new SmartPOS_UILayer.Controls.ctrlSmartLabel();
            guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            btnSave = new Guna.UI2.WinForms.Guna2Button();
            btnClose = new Guna.UI2.WinForms.Guna2Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(38, 486);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(104, 15);
            lblConfirmPassword.TabIndex = 30;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // lblCurrentPassword
            // 
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.Location = new Point(38, 348);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.Size = new Size(100, 15);
            lblCurrentPassword.TabIndex = 29;
            lblCurrentPassword.Text = "Current Password";
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Location = new Point(38, 417);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(84, 15);
            lblNewPassword.TabIndex = 32;
            lblNewPassword.Text = "New Password";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BackColor = Color.Transparent;
            txtCurrentPassword.IsPassword = true;
            txtCurrentPassword.Location = new Point(38, 366);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(276, 40);
            txtCurrentPassword.TabIndex = 33;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.Transparent;
            txtNewPassword.IsPassword = true;
            txtNewPassword.Location = new Point(38, 435);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(276, 40);
            txtNewPassword.TabIndex = 34;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.Transparent;
            txtConfirmPassword.IsPassword = true;
            txtConfirmPassword.Location = new Point(38, 504);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(276, 40);
            txtConfirmPassword.TabIndex = 35;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(71, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(101, 15);
            lblTitle.SmartFont = SmartPOS_UILayer.Controls.Enums.enSmartLabelFont.ScreenTitle;
            lblTitle.TabIndex = 36;
            lblTitle.Text = "Change Password";
            // 
            // guna2PictureBox1
            // 
            guna2PictureBox1.CustomizableEdges = customizableEdges1;
            guna2PictureBox1.Image = Resources.Images.change_password;
            guna2PictureBox1.ImageRotate = 0F;
            guna2PictureBox1.Location = new Point(46, 73);
            guna2PictureBox1.Name = "guna2PictureBox1";
            guna2PictureBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2PictureBox1.Size = new Size(260, 261);
            guna2PictureBox1.TabIndex = 37;
            guna2PictureBox1.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.CustomizableEdges = customizableEdges3;
            btnSave.DisabledState.BorderColor = Color.DarkGray;
            btnSave.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSave.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSave.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSave.Font = new Font("Segoe UI", 9F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(34, 582);
            btnSave.Name = "btnSave";
            btnSave.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSave.Size = new Size(130, 52);
            btnSave.TabIndex = 38;
            btnSave.Tag = "";
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.CustomizableEdges = customizableEdges5;
            btnClose.DisabledState.BorderColor = Color.DarkGray;
            btnClose.DisabledState.CustomBorderColor = Color.DarkGray;
            btnClose.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnClose.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(184, 582);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnClose.Size = new Size(130, 52);
            btnClose.TabIndex = 39;
            btnClose.Tag = "";
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmChangePassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(351, 664);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(guna2PictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(txtCurrentPassword);
            Controls.Add(lblNewPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(lblCurrentPassword);
            Name = "frmChangePassword";
            Text = "frmChangePassword";
            Load += frmChangePassword_Load;
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.ctrlSmartLabel lblConfirmPassword;
        private Controls.ctrlSmartLabel lblCurrentPassword;
        private Controls.ctrlSmartLabel lblNewPassword;
        private Controls.ctrlPasswordTextBox txtCurrentPassword;
        private Controls.ctrlPasswordTextBox txtNewPassword;
        private Controls.ctrlPasswordTextBox txtConfirmPassword;
        private Controls.ctrlSmartLabel lblTitle;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private ErrorProvider errorProvider1;
    }
}