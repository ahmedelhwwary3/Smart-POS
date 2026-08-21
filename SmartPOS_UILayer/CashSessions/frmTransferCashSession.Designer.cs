namespace SmartPOS_UILayer.CashSessions
{
    partial class frmTransferCashSession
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            cbCashiers = new Guna.UI2.WinForms.Guna2ComboBox();
            btnTransfer = new Guna.UI2.WinForms.Guna2Button();
            btnClose = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            pbImage = new Guna.UI2.WinForms.Guna2PictureBox();
            lblCurrentCashierTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblNewCashierTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            pnlCurrentCashier = new Guna.UI2.WinForms.Guna2Panel();
            lblCurrentCashierValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            pnlCurrentCashier.SuspendLayout();
            SuspendLayout();
            // 
            // cbCashiers
            // 
            cbCashiers.BackColor = Color.Transparent;
            cbCashiers.CustomizableEdges = customizableEdges11;
            cbCashiers.DrawMode = DrawMode.OwnerDrawFixed;
            cbCashiers.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCashiers.FocusedColor = Color.FromArgb(94, 148, 255);
            cbCashiers.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbCashiers.Font = new Font("Segoe UI", 10F);
            cbCashiers.ForeColor = Color.FromArgb(68, 88, 112);
            cbCashiers.ItemHeight = 30;
            cbCashiers.Location = new Point(49, 428);
            cbCashiers.Name = "cbCashiers";
            cbCashiers.ShadowDecoration.CustomizableEdges = customizableEdges12;
            cbCashiers.Size = new Size(341, 36);
            cbCashiers.TabIndex = 2;
            // 
            // btnTransfer
            // 
            btnTransfer.CustomizableEdges = customizableEdges13;
            btnTransfer.DisabledState.BorderColor = Color.DarkGray;
            btnTransfer.DisabledState.CustomBorderColor = Color.DarkGray;
            btnTransfer.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnTransfer.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnTransfer.Font = new Font("Segoe UI", 9F);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(49, 510);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnTransfer.Size = new Size(135, 52);
            btnTransfer.TabIndex = 23;
            btnTransfer.Text = "Transfer";
            btnTransfer.Click += btnTransfer_Click;
            // 
            // btnClose
            // 
            btnClose.CustomizableEdges = customizableEdges15;
            btnClose.DisabledState.BorderColor = Color.DarkGray;
            btnClose.DisabledState.CustomBorderColor = Color.DarkGray;
            btnClose.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnClose.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(255, 510);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnClose.Size = new Size(135, 52);
            btnClose.TabIndex = 22;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(150, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(119, 15);
            lblTitle.SmartFont = Global.Controls.Enums.enSmartLabelFont.ScreenTitle;
            lblTitle.TabIndex = 25;
            lblTitle.Text = "Transfer Cash Session";
            // 
            // pbImage
            // 
            pbImage.CustomizableEdges = customizableEdges17;
            pbImage.Image = Resources.Icons.transfer256;
            pbImage.ImageRotate = 0F;
            pbImage.Location = new Point(81, 65);
            pbImage.Name = "pbImage";
            pbImage.ShadowDecoration.CustomizableEdges = customizableEdges18;
            pbImage.Size = new Size(279, 261);
            pbImage.TabIndex = 24;
            pbImage.TabStop = false;
            // 
            // lblCurrentCashierTitle
            // 
            lblCurrentCashierTitle.AutoSize = true;
            lblCurrentCashierTitle.Location = new Point(49, 334);
            lblCurrentCashierTitle.Name = "lblCurrentCashierTitle";
            lblCurrentCashierTitle.Size = new Size(89, 15);
            lblCurrentCashierTitle.TabIndex = 26;
            lblCurrentCashierTitle.Text = "Current Cashier";
            // 
            // lblNewCashierTitle
            // 
            lblNewCashierTitle.AutoSize = true;
            lblNewCashierTitle.Location = new Point(49, 410);
            lblNewCashierTitle.Name = "lblNewCashierTitle";
            lblNewCashierTitle.Size = new Size(73, 15);
            lblNewCashierTitle.TabIndex = 27;
            lblNewCashierTitle.Text = "New Cashier";
            // 
            // pnlCurrentCashier
            // 
            pnlCurrentCashier.Controls.Add(lblCurrentCashierValue);
            pnlCurrentCashier.CustomizableEdges = customizableEdges19;
            pnlCurrentCashier.Location = new Point(49, 352);
            pnlCurrentCashier.Name = "pnlCurrentCashier";
            pnlCurrentCashier.ShadowDecoration.CustomizableEdges = customizableEdges20;
            pnlCurrentCashier.Size = new Size(341, 36);
            pnlCurrentCashier.TabIndex = 28;
            // 
            // lblCurrentCashierValue
            // 
            lblCurrentCashierValue.AutoSize = true;
            lblCurrentCashierValue.Location = new Point(12, 10);
            lblCurrentCashierValue.Name = "lblCurrentCashierValue";
            lblCurrentCashierValue.Size = new Size(89, 15);
            lblCurrentCashierValue.TabIndex = 29;
            lblCurrentCashierValue.Text = "Current Cashier";
            // 
            // frmTransferCashSession
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 603);
            Controls.Add(pnlCurrentCashier);
            Controls.Add(lblNewCashierTitle);
            Controls.Add(lblCurrentCashierTitle);
            Controls.Add(lblTitle);
            Controls.Add(pbImage);
            Controls.Add(btnTransfer);
            Controls.Add(btnClose);
            Controls.Add(cbCashiers);
            Name = "frmTransferCashSession";
            Text = "frmTransferCashSession";
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            pnlCurrentCashier.ResumeLayout(false);
            pnlCurrentCashier.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Guna.UI2.WinForms.Guna2TextBox txtCurrentCashier;
        private Guna.UI2.WinForms.Guna2ComboBox cbCashiers;
        private Guna.UI2.WinForms.Guna2Button btnTransfer;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Global.Controls.ctrlSmartLabel lblTitle;
        private Guna.UI2.WinForms.Guna2PictureBox pbImage;
        private Global.Controls.ctrlSmartLabel lblCurrentCashierTitle;
        private Global.Controls.ctrlSmartLabel lblNewCashierTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCurrentCashier;
        private Global.Controls.ctrlSmartLabel lblCurrentCashierValue;
    }
}