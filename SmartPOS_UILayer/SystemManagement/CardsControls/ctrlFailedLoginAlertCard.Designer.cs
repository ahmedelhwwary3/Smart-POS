namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    partial class ctrlFailedLoginAlertCard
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
            pbIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            lblAttempts = new Label();
            lblNoAlerts = new Label();
            lblAttemptsCount = new Label();
            lblUserName = new Label();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            SuspendLayout();
            // 
            // pbIcon
            // 
            pbIcon.CustomizableEdges = customizableEdges1;
            pbIcon.Image = Resources.Icons.alert;
            pbIcon.ImageRotate = 0F;
            pbIcon.Location = new Point(9, 4);
            pbIcon.Name = "pbIcon";
            pbIcon.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbIcon.Size = new Size(31, 31);
            pbIcon.TabIndex = 37;
            pbIcon.TabStop = false;
            // 
            // lblAttempts
            // 
            lblAttempts.AutoSize = true;
            lblAttempts.Location = new Point(248, 15);
            lblAttempts.Name = "lblAttempts";
            lblAttempts.Size = new Size(62, 15);
            lblAttempts.TabIndex = 39;
            lblAttempts.Tag = "Count";
            lblAttempts.Text = "Attempts :";
            // 
            // lblNoAlerts
            // 
            lblNoAlerts.AutoSize = true;
            lblNoAlerts.Font = new Font("Segoe UI", 12F);
            lblNoAlerts.Location = new Point(145, 10);
            lblNoAlerts.Name = "lblNoAlerts";
            lblNoAlerts.Size = new Size(73, 21);
            lblNoAlerts.TabIndex = 41;
            lblNoAlerts.Tag = "NoAlerts";
            lblNoAlerts.Text = "No alerts";
            lblNoAlerts.Visible = false;
            // 
            // lblAttemptsCount
            // 
            lblAttemptsCount.AutoSize = true;
            lblAttemptsCount.Location = new Point(313, 15);
            lblAttemptsCount.Name = "lblAttemptsCount";
            lblAttemptsCount.Size = new Size(13, 15);
            lblAttemptsCount.TabIndex = 42;
            lblAttemptsCount.Tag = "";
            lblAttemptsCount.Text = "2";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(46, 15);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(62, 15);
            lblUserName.TabIndex = 43;
            lblUserName.Tag = "";
            lblUserName.Text = "UserName";
            // 
            // ctrlFailedLoginAlertCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblUserName);
            Controls.Add(lblAttemptsCount);
            Controls.Add(lblNoAlerts);
            Controls.Add(lblAttempts);
            Controls.Add(pbIcon);
            Name = "ctrlFailedLoginAlertCard";
            Size = new Size(340, 39);
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbIcon; 
        private Label lblAttempts; 
        private Label lblNoAlerts;
        private Label lblAttemptsCount;
        private Label lblUserName;
    }
}
