namespace SmartPOS_UILayer
{
    partial class BaseDashboardUserControl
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
            pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            lblSubtitle = new Label();
            lblLastUpdatedValue = new Label();
            lblLastUpdatedText = new Label();
            lblTitle = new Label();
            pnlSeperator = new Guna.UI2.WinForms.Guna2Panel();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblLastUpdatedValue);
            pnlHeader.Controls.Add(lblLastUpdatedText);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.CustomizableEdges = customizableEdges1;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 18, 20, 12);
            pnlHeader.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlHeader.Size = new Size(825, 92);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(100, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(47, 15);
            lblSubtitle.TabIndex = 5;
            lblSubtitle.Tag = "";
            lblSubtitle.Text = "Subtitle";
            // 
            // lblLastUpdatedValue
            // 
            lblLastUpdatedValue.AutoSize = true;
            lblLastUpdatedValue.Location = new Point(457, 62);
            lblLastUpdatedValue.Name = "lblLastUpdatedValue";
            lblLastUpdatedValue.Size = new Size(30, 15);
            lblLastUpdatedValue.TabIndex = 4;
            lblLastUpdatedValue.Tag = "";
            lblLastUpdatedValue.Text = "date";
            // 
            // lblLastUpdatedText
            // 
            lblLastUpdatedText.AutoSize = true;
            lblLastUpdatedText.Location = new Point(356, 62);
            lblLastUpdatedText.Name = "lblLastUpdatedText";
            lblLastUpdatedText.Size = new Size(79, 15);
            lblLastUpdatedText.TabIndex = 2;
            lblLastUpdatedText.Tag = "LastUpdated";
            lblLastUpdatedText.Text = "Last Updated:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(95, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(56, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Tag = "";
            lblTitle.Text = "Title";
            // 
            // pnlSeperator
            // 
            pnlSeperator.CustomizableEdges = customizableEdges3;
            pnlSeperator.Dock = DockStyle.Top;
            pnlSeperator.Location = new Point(0, 92);
            pnlSeperator.Margin = new Padding(0, 12, 0, 18);
            pnlSeperator.Name = "pnlSeperator";
            pnlSeperator.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlSeperator.Size = new Size(825, 1);
            pnlSeperator.TabIndex = 1;
            // 
            // BaseDashboardUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlSeperator);
            Controls.Add(pnlHeader);
            Name = "BaseDashboardUserControl";
            Size = new Size(825, 656);
            Load += BaseDashboardUserControl_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Label lblTitle;
        private Label lblLastUpdatedText;
        private Label lblLastUpdatedValue;
        private Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSeperator;
    }
}
