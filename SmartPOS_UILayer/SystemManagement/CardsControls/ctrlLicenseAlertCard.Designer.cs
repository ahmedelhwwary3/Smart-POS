namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    partial class ctrlLicenseAlertCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pbAlert = new Guna.UI2.WinForms.Guna2PictureBox();
            lblLicenseStatus = new Label();
            lblExpirationDate = new Label();
            lblLicenseStatusText = new Label();
            lblExpirationDateText = new Label();
            lblDaysRemainingText = new Label();
            lblDaysRemaining = new Label();
            ((System.ComponentModel.ISupportInitialize)pbAlert).BeginInit();
            SuspendLayout();
            // 
            // pbAlert
            // 
            pbAlert.CustomizableEdges = customizableEdges1;
            pbAlert.Image = Resources.Icons.license128;
            pbAlert.ImageRotate = 0F;
            pbAlert.Location = new Point(3, 8);
            pbAlert.Name = "pbAlert";
            pbAlert.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbAlert.Size = new Size(115, 116);
            pbAlert.TabIndex = 37;
            pbAlert.TabStop = false;
            // 
            // lblLicenseStatus
            // 
            lblLicenseStatus.AutoSize = true;
            lblLicenseStatus.Location = new Point(244, 27);
            lblLicenseStatus.Name = "lblLicenseStatus";
            lblLicenseStatus.Size = new Size(28, 15);
            lblLicenseStatus.TabIndex = 36;
            lblLicenseStatus.Tag = "";
            lblLicenseStatus.Text = "true";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(244, 66);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(30, 15);
            lblExpirationDate.TabIndex = 38;
            lblExpirationDate.Tag = "";
            lblExpirationDate.Text = "date";
            // 
            // lblLicenseStatusText
            // 
            lblLicenseStatusText.AutoSize = true;
            lblLicenseStatusText.Location = new Point(135, 27);
            lblLicenseStatusText.Name = "lblLicenseStatusText";
            lblLicenseStatusText.Size = new Size(86, 15);
            lblLicenseStatusText.TabIndex = 39;
            lblLicenseStatusText.Tag = "LicenseStatus";
            lblLicenseStatusText.Text = "License status :";
            // 
            // lblExpirationDateText
            // 
            lblExpirationDateText.AutoSize = true;
            lblExpirationDateText.Location = new Point(135, 66);
            lblExpirationDateText.Name = "lblExpirationDateText";
            lblExpirationDateText.Size = new Size(92, 15);
            lblExpirationDateText.TabIndex = 40;
            lblExpirationDateText.Tag = "ExpirationDate";
            lblExpirationDateText.Text = "Expiration date :";
            // 
            // lblDaysRemainingText
            // 
            lblDaysRemainingText.AutoSize = true;
            lblDaysRemainingText.Location = new Point(135, 112);
            lblDaysRemainingText.Name = "lblDaysRemainingText";
            lblDaysRemainingText.Size = new Size(95, 15);
            lblDaysRemainingText.TabIndex = 42;
            lblDaysRemainingText.Tag = "DaysRemaining";
            lblDaysRemainingText.Text = "DaysRemaining :";
            // 
            // lblDaysRemaining
            // 
            lblDaysRemaining.AutoSize = true;
            lblDaysRemaining.Location = new Point(244, 112);
            lblDaysRemaining.Name = "lblDaysRemaining";
            lblDaysRemaining.Size = new Size(13, 15);
            lblDaysRemaining.TabIndex = 41;
            lblDaysRemaining.Tag = "";
            lblDaysRemaining.Text = "3";
            // 
            // ctrlLicenseAlertCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblDaysRemainingText);
            Controls.Add(lblDaysRemaining);
            Controls.Add(lblExpirationDateText);
            Controls.Add(lblLicenseStatusText);
            Controls.Add(lblExpirationDate);
            Controls.Add(pbAlert);
            Controls.Add(lblLicenseStatus);
            Name = "ctrlLicenseAlertCard";
            Size = new Size(376, 156);
            ((System.ComponentModel.ISupportInitialize)pbAlert).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbAlert;
        private Label lblLicenseStatus;
        private Label lblExpirationDate;
        private Label lblLicenseStatusText;
        private Label lblExpirationDateText;
        private Label lblDaysRemainingText;
        private Label lblDaysRemaining;
    }
}
