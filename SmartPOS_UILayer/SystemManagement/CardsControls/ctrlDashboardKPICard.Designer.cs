namespace SmartPOS_UILayer.SystemManagement.CardControls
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblTitle = new Label();
            lblValue = new Label();
            lblChangePercentage = new Label();
            pnlCard = new Guna.UI2.WinForms.Guna2ShadowPanel();
            pbIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Location = new Point(91, 55);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(29, 15);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "Title";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.BackColor = Color.Transparent;
            lblValue.Location = new Point(29, 106);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(35, 15);
            lblValue.TabIndex = 20;
            lblValue.Text = "Value";
            // 
            // lblChange
            // 
            lblChangePercentage.AutoSize = true;
            lblChangePercentage.BackColor = Color.Transparent;
            lblChangePercentage.ForeColor = SystemColors.ControlText;
            lblChangePercentage.Location = new Point(29, 136);
            lblChangePercentage.Name = "lblChange";
            lblChangePercentage.Size = new Size(48, 15);
            lblChangePercentage.TabIndex = 21;
            lblChangePercentage.Text = "Change";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.Transparent;
            pnlCard.Controls.Add(pbIcon);
            pnlCard.Controls.Add(lblChangePercentage);
            pnlCard.Controls.Add(lblValue);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.FillColor = Color.White;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Radius = 7;
            pnlCard.ShadowColor = Color.Black;
            pnlCard.ShadowDepth = 10;
            pnlCard.ShadowShift = 2;
            pnlCard.Size = new Size(332, 186);
            pnlCard.TabIndex = 22;
            // 
            // pbIcon
            // 
            pbIcon.CustomizableEdges = customizableEdges3;
            pbIcon.Image = Resources.Icons.invoice_64;
            pbIcon.ImageRotate = 0F;
            pbIcon.Location = new Point(16, 21);
            pbIcon.Name = "pbIcon";
            pbIcon.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pbIcon.Size = new Size(64, 64);
            pbIcon.TabIndex = 23;
            pbIcon.TabStop = false;
            // 
            // ctrlDashboardKPICard
            // 
            BackColor = Color.Transparent;
            Controls.Add(pnlCard);
            Name = "ctrlDashboardKPICard";
            Size = new Size(332, 186);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitle;
        private Label lblValue;
        private Label lblChangePercentage;
        private Guna.UI2.WinForms.Guna2ShadowPanel pnlCard;
        private Guna.UI2.WinForms.Guna2PictureBox pbIcon;
    }
}
