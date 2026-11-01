namespace SmartPOS_UILayer.POS
{
    partial class ctrlMemberOfGroupCounter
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            lblGroupNumber = new Guna.UI2.WinForms.Guna2HtmlLabel();
            nudMemberNumber = new Guna.UI2.WinForms.Guna2NumericUpDown();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMemberNumber).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = SystemColors.Control;
            pnlCard.BorderColor = SystemColors.Control;
            pnlCard.BorderRadius = 20;
            pnlCard.Controls.Add(lblGroupNumber);
            pnlCard.Controls.Add(nudMemberNumber);
            pnlCard.CustomizableEdges = customizableEdges3;
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlCard.Size = new Size(252, 42);
            pnlCard.TabIndex = 0;
            // 
            // lblGroupNumber
            // 
            lblGroupNumber.BackColor = Color.Transparent;
            lblGroupNumber.Location = new Point(137, 13);
            lblGroupNumber.Name = "lblGroupNumber";
            lblGroupNumber.Size = new Size(44, 17);
            lblGroupNumber.TabIndex = 3;
            lblGroupNumber.Text = "Total : 5";
            // 
            // nudMemberNumber
            // 
            nudMemberNumber.BackColor = Color.Transparent;
            nudMemberNumber.BorderRadius = 5;
            nudMemberNumber.CustomizableEdges = customizableEdges1;
            nudMemberNumber.Font = new Font("Segoe UI", 9F);
            nudMemberNumber.Location = new Point(3, 3);
            nudMemberNumber.Name = "nudMemberNumber";
            nudMemberNumber.ShadowDecoration.CustomizableEdges = customizableEdges2;
            nudMemberNumber.Size = new Size(117, 36);
            nudMemberNumber.TabIndex = 2;
            nudMemberNumber.ValueChanged += nudMemberNumber_ValueChanged;
            // 
            // ctrlMemberOfGrouplTextBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(pnlCard);
            Name = "ctrlMemberOfGrouplCounter";
            Size = new Size(252, 42);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMemberNumber).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblGroupNumber;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudMemberNumber;
    }
}
