namespace SmartPOS_UILayer.SystemManagement.ContentControls
{
    partial class ctrlSmartAlertPanel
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
            lblAlert = new Label();
            ((System.ComponentModel.ISupportInitialize)pbAlert).BeginInit();
            SuspendLayout();
            // 
            // pbAlert
            // 
            pbAlert.CustomizableEdges = customizableEdges1;
            pbAlert.Image = Resources.Icons.alert;
            pbAlert.ImageRotate = 0F;
            pbAlert.Location = new Point(9, 4);
            pbAlert.Name = "pbAlert";
            pbAlert.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbAlert.Size = new Size(31, 31);
            pbAlert.TabIndex = 37;
            pbAlert.TabStop = false;
            // 
            // lblAlert
            // 
            lblAlert.AutoSize = true;
            lblAlert.Location = new Point(53, 15);
            lblAlert.Name = "lblAlert";
            lblAlert.Size = new Size(121, 15);
            lblAlert.TabIndex = 36;
            lblAlert.Tag = "RecentSecurityAlerts";
            lblAlert.Text = "Recent Security Alerts";
            // 
            // ctrlSmartAlertPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pbAlert);
            Controls.Add(lblAlert);
            Name = "ctrlSmartAlertPanel";
            Size = new Size(329, 40);
            ((System.ComponentModel.ISupportInitialize)pbAlert).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbAlert;
        private Label lblAlert;
    }
}
