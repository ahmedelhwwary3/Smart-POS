namespace SmartPOS_UILayer.SystemManagement.ContentControls
{
    partial class ctrlSmartCard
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
            lblTitle = new Label();
            lblValue = new Label();
            lblDescription = new Label();
            pnlCard = new Guna.UI2.WinForms.Guna2ShadowPanel();
            pbIcon = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.ActiveBorder;
            lblTitle.Location = new Point(74, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(29, 15);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "Title";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.BackColor = SystemColors.ActiveBorder;
            lblValue.Location = new Point(19, 56);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(35, 15);
            lblValue.TabIndex = 20;
            lblValue.Text = "Value";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = SystemColors.ActiveBorder;
            lblDescription.ForeColor = SystemColors.ControlText;
            lblDescription.Location = new Point(19, 75);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 21;
            lblDescription.Text = "Description";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.Transparent;
            pnlCard.Controls.Add(pbIcon);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.FillColor = Color.White;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Radius = 7;
            pnlCard.ShadowColor = Color.Black;
            pnlCard.ShadowDepth = 20;
            pnlCard.ShadowShift = 2;
            pnlCard.Size = new Size(232, 108);
            pnlCard.TabIndex = 22;
            // 
            // pbIcon
            // 
            pbIcon.Image = Resources.Icons.bell;
            pbIcon.ImageRotate = 0F;
            pbIcon.Location = new Point(23, 14);
            pbIcon.Name = "pbIcon";
            pbIcon.ShadowDecoration.CustomizableEdges = customizableEdges1;
            pbIcon.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            pbIcon.Size = new Size(31, 31);
            pbIcon.TabIndex = 20;
            pbIcon.TabStop = false;
            // 
            // ctrlSmartCard
            // 
            BackColor = Color.Transparent;
            Controls.Add(lblDescription);
            Controls.Add(lblValue);
            Controls.Add(pnlCard);
            Name = "ctrlSmartCard";
            Size = new Size(232, 108);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label lblValue;
        private Label lblDescription;
        private Guna.UI2.WinForms.Guna2ShadowPanel pnlCard;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbIcon;
    }
}
