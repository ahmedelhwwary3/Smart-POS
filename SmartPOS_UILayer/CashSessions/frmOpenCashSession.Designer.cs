using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.Global.Controls.Enums;

namespace SmartPOS_UILayer.CashSessions
{
    partial class frmOpenCashSession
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btnLogout = new Guna.UI2.WinForms.Guna2Button();
            numOpenningBalance = new Guna.UI2.WinForms.Guna2NumericUpDown();
            btnOpenShift = new Guna.UI2.WinForms.Guna2Button();
            pbImage = new Guna.UI2.WinForms.Guna2PictureBox();
            lblTitle = new ctrlSmartLabel();
            lblOpenningBalance = new ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)numOpenningBalance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.CustomizableEdges = customizableEdges1;
            btnLogout.DisabledState.BorderColor = Color.DarkGray;
            btnLogout.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogout.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogout.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(191, 508);
            btnLogout.Name = "btnLogout";
            btnLogout.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLogout.Size = new Size(130, 52);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // numOpenningBalance
            // 
            numOpenningBalance.BackColor = Color.Transparent;
            numOpenningBalance.CustomizableEdges = customizableEdges3;
            numOpenningBalance.Font = new Font("Segoe UI", 9F);
            numOpenningBalance.Location = new Point(42, 392);
            numOpenningBalance.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numOpenningBalance.Name = "numOpenningBalance";
            numOpenningBalance.ShadowDecoration.CustomizableEdges = customizableEdges4;
            numOpenningBalance.Size = new Size(279, 41);
            numOpenningBalance.TabIndex = 20;
            // 
            // btnOpenShift
            // 
            btnOpenShift.CustomizableEdges = customizableEdges5;
            btnOpenShift.DisabledState.BorderColor = Color.DarkGray;
            btnOpenShift.DisabledState.CustomBorderColor = Color.DarkGray;
            btnOpenShift.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnOpenShift.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnOpenShift.Font = new Font("Segoe UI", 9F);
            btnOpenShift.ForeColor = Color.White;
            btnOpenShift.Location = new Point(42, 508);
            btnOpenShift.Name = "btnOpenShift";
            btnOpenShift.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnOpenShift.Size = new Size(130, 52);
            btnOpenShift.TabIndex = 21;
            btnOpenShift.Text = "Open Shift";
            btnOpenShift.Click += btnOpenShift_Click;
            // 
            // pbImage
            // 
            pbImage.BackColor = Color.Transparent;
            pbImage.CustomizableEdges = customizableEdges7;
            pbImage.Image = Resources.Images.openning_cash256;
            pbImage.ImageRotate = 0F;
            pbImage.Location = new Point(42, 72);
            pbImage.Name = "pbImage";
            pbImage.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pbImage.Size = new Size(279, 261);
            pbImage.TabIndex = 22;
            pbImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(111, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(92, 15);
            lblTitle.SmartFont = enSmartLabelFont.ScreenTitle;
            lblTitle.TabIndex = 23;
            lblTitle.Text = "Open Cash Shift";
            // 
            // lblOpenningBalance
            // 
            lblOpenningBalance.AutoSize = true;
            lblOpenningBalance.Location = new Point(42, 367);
            lblOpenningBalance.Name = "lblOpenningBalance";
            lblOpenningBalance.Size = new Size(104, 15);
            lblOpenningBalance.TabIndex = 24;
            lblOpenningBalance.Text = "Openning balance";
            // 
            // frmOpenCashSession
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 599);
            Controls.Add(lblOpenningBalance);
            Controls.Add(lblTitle);
            Controls.Add(pbImage);
            Controls.Add(btnOpenShift);
            Controls.Add(numOpenningBalance);
            Controls.Add(btnLogout);
            Name = "frmOpenCashSession";
            Text = "frmOpenShift";
            ((System.ComponentModel.ISupportInitialize)numOpenningBalance).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2NumericUpDown numOpenningBalance;
        private Guna.UI2.WinForms.Guna2Button btnOpenShift;
        private Guna.UI2.WinForms.Guna2PictureBox pbImage;
        private ctrlSmartLabel lblTitle;
        private ctrlSmartLabel lblOpenningBalance;
    }
}