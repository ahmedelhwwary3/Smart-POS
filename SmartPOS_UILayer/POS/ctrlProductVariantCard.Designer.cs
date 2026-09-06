namespace SmartPOS_UILayer.POS
{
    partial class ctrlProductVariantCard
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
            lblQuantity = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblPrice = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblProductName = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            lblVariantName = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(7, 97);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(53, 15);
            lblQuantity.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblQuantity.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblQuantity.TabIndex = 29;
            lblQuantity.Text = "Quantity";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(7, 67);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(33, 15);
            lblPrice.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblPrice.TabIndex = 28;
            lblPrice.Text = "Price";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(7, 7);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(49, 15);
            lblProductName.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblProductName.TabIndex = 30;
            lblProductName.Text = "Product";
            // 
            // pnlCard
            // 
            pnlCard.Controls.Add(lblVariantName);
            pnlCard.CustomizableEdges = customizableEdges1;
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlCard.Size = new Size(218, 125);
            pnlCard.TabIndex = 31;
            // 
            // lblVariantName
            // 
            lblVariantName.AutoSize = true;
            lblVariantName.Location = new Point(7, 37);
            lblVariantName.Name = "lblVariantName";
            lblVariantName.Size = new Size(46, 15);
            lblVariantName.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblVariantName.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblVariantName.TabIndex = 31;
            lblVariantName.Text = "Variant ";
            // 
            // ctrlProductVariantCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblProductName);
            Controls.Add(lblQuantity);
            Controls.Add(lblPrice);
            Controls.Add(pnlCard);
            Name = "ctrlProductVariantCard";
            Size = new Size(218, 125);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Global.Controls.ctrlSmartLabel lblQuantity;
        private Global.Controls.ctrlSmartLabel lblPrice;
        private Global.Controls.ctrlSmartLabel lblProductName;
        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Global.Controls.ctrlSmartLabel lblVariantName;
    }
}
