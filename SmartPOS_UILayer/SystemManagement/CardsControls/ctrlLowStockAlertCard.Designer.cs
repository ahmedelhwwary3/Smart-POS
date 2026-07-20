namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    partial class ctrlLowStockAlertCard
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
            lblProductName = new Label();
            lblVariantName = new Label();
            lblQuantityOverMinimum = new Label();
            prgQuantitiesRate = new ProgressBar();
            lblNoAlerts = new Label();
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
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(46, 15);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(49, 15);
            lblProductName.TabIndex = 36;
            lblProductName.Tag = "";
            lblProductName.Text = "Product";
            // 
            // lblVariantName
            // 
            lblVariantName.AutoSize = true;
            lblVariantName.Location = new Point(12, 43);
            lblVariantName.Name = "lblVariantName";
            lblVariantName.Size = new Size(83, 15);
            lblVariantName.TabIndex = 38;
            lblVariantName.Tag = "";
            lblVariantName.Text = "(VariantName)";
            // 
            // lblQuantityOverMinimum
            // 
            lblQuantityOverMinimum.AutoSize = true;
            lblQuantityOverMinimum.Location = new Point(307, 15);
            lblQuantityOverMinimum.Name = "lblQuantityOverMinimum";
            lblQuantityOverMinimum.Size = new Size(53, 15);
            lblQuantityOverMinimum.TabIndex = 39;
            lblQuantityOverMinimum.Tag = "";
            lblQuantityOverMinimum.Text = "Qnt/Min";
            // 
            // prgQuantitiesRate
            // 
            prgQuantitiesRate.Location = new Point(307, 37);
            prgQuantitiesRate.Name = "prgQuantitiesRate";
            prgQuantitiesRate.Size = new Size(53, 21);
            prgQuantitiesRate.TabIndex = 40;
            // 
            // lblNoAlerts
            // 
            lblNoAlerts.AutoSize = true;
            lblNoAlerts.Font = new Font("Segoe UI", 12F);
            lblNoAlerts.Location = new Point(165, 26);
            lblNoAlerts.Name = "lblNoAlerts";
            lblNoAlerts.Size = new Size(73, 21);
            lblNoAlerts.TabIndex = 41;
            lblNoAlerts.Tag = "NoAlerts";
            lblNoAlerts.Text = "No alerts";
            lblNoAlerts.Visible = false;
            // 
            // ctrlLowStockAlertCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblNoAlerts);
            Controls.Add(prgQuantitiesRate);
            Controls.Add(lblQuantityOverMinimum);
            Controls.Add(lblVariantName);
            Controls.Add(pbIcon);
            Controls.Add(lblProductName);
            Name = "ctrlLowStockAlertCard";
            Size = new Size(373, 70);
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbIcon;
        private Label lblProductName;
        private Label lblVariantName;
        private Label lblQuantityOverMinimum;
        private ProgressBar prgQuantitiesRate;
        private Label lblNoAlerts;
    }
}
