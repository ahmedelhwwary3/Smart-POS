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
            lblIsExpired = new Label();
            lblExpirationDate = new Label();
            lblIsExpiredText = new Label();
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
            pbAlert.Location = new Point(7, 8);
            pbAlert.Name = "pbAlert";
            pbAlert.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbAlert.Size = new Size(139, 138);
            pbAlert.TabIndex = 37;
            pbAlert.TabStop = false;
            // 
            // lblIsExpired
            // 
            lblIsExpired.AutoSize = true;
            lblIsExpired.Location = new Point(265, 27);
            lblIsExpired.Name = "lblIsExpired";
            lblIsExpired.Size = new Size(28, 15);
            lblIsExpired.TabIndex = 36;
            lblIsExpired.Tag = "";
            lblIsExpired.Text = "true";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(265, 66);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(30, 15);
            lblExpirationDate.TabIndex = 38;
            lblExpirationDate.Tag = "";
            lblExpirationDate.Text = "date";
            // 
            // lblIsExpiredText
            // 
            lblIsExpiredText.AutoSize = true;
            lblIsExpiredText.Location = new Point(156, 27);
            lblIsExpiredText.Name = "lblIsExpiredText";
            lblIsExpiredText.Size = new Size(63, 15);
            lblIsExpiredText.TabIndex = 39;
            lblIsExpiredText.Tag = "";
            lblIsExpiredText.Text = "Is Expired :";
            // 
            // lblExpirationDateText
            // 
            lblExpirationDateText.AutoSize = true;
            lblExpirationDateText.Location = new Point(156, 66);
            lblExpirationDateText.Name = "lblExpirationDateText";
            lblExpirationDateText.Size = new Size(92, 15);
            lblExpirationDateText.TabIndex = 40;
            lblExpirationDateText.Tag = "";
            lblExpirationDateText.Text = "Expiration date :";
            // 
            // lblDaysRemainingText
            // 
            lblDaysRemainingText.AutoSize = true;
            lblDaysRemainingText.Location = new Point(156, 112);
            lblDaysRemainingText.Name = "lblDaysRemainingText";
            lblDaysRemainingText.Size = new Size(95, 15);
            lblDaysRemainingText.TabIndex = 42;
            lblDaysRemainingText.Tag = "";
            lblDaysRemainingText.Text = "DaysRemaining :";
            // 
            // lblDaysRemaining
            // 
            lblDaysRemaining.AutoSize = true;
            lblDaysRemaining.Location = new Point(265, 112);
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
            Controls.Add(lblIsExpiredText);
            Controls.Add(lblExpirationDate);
            Controls.Add(pbAlert);
            Controls.Add(lblIsExpired);
            Name = "ctrlLicenseAlertCard";
            Size = new Size(373, 156);
            ((System.ComponentModel.ISupportInitialize)pbAlert).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbAlert;
        private Label lblIsExpired;
        private Label lblExpirationDate;
        private Label lblIsExpiredText;
        private Label lblExpirationDateText;
        private Label lblDaysRemainingText;
        private Label lblDaysRemaining;
    }
}
