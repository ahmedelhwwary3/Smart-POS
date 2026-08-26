namespace SmartPOS_UILayer.Dashboard
{
    partial class ctrlDashboardKPICard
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pbIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            lblChangePercentage = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pbIcon
            // 
            pbIcon.CustomizableEdges = customizableEdges1;
            pbIcon.FillColor = Color.Transparent;
            pbIcon.Image = Resources.Icons.invoice_64;
            pbIcon.ImageRotate = 0F;
            pbIcon.Location = new Point(16, 17);
            pbIcon.Name = "pbIcon";
            pbIcon.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbIcon.Size = new Size(64, 64);
            pbIcon.TabIndex = 23;
            pbIcon.TabStop = false;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.Transparent;
            pnlCard.Controls.Add(lblChangePercentage);
            pnlCard.Controls.Add(pbIcon);
            pnlCard.Controls.Add(lblValue);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.CustomizableEdges = customizableEdges3;
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlCard.Size = new Size(332, 186);
            pnlCard.TabIndex = 24;
            // 
            // lblChangePercentage
            // 
            lblChangePercentage.AutoSize = true;
            lblChangePercentage.Location = new Point(29, 132);
            lblChangePercentage.Name = "lblChangePercentage";
            lblChangePercentage.Size = new Size(110, 15);
            lblChangePercentage.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblChangePercentage.TabIndex = 25;
            lblChangePercentage.Text = "Change Percentage";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.Location = new Point(29, 102);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(35, 15);
            lblValue.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblValue.TabIndex = 24;
            lblValue.Text = "Value";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(91, 51);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(29, 15);
            lblTitle.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblTitle.TabIndex = 26;
            lblTitle.Text = "Title";
            // 
            // ctrlDashboardKPICard
            // 
            BackColor = Color.Transparent;
            Controls.Add(pnlCard);
            Name = "ctrlDashboardKPICard";
            Size = new Size(332, 186);
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2PictureBox pbIcon;
        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Global.Controls.ctrlSmartLabel lblChangePercentage;
        private Global.Controls.ctrlSmartLabel lblValue;
        private Global.Controls.ctrlSmartLabel lblTitle;
    }
}
