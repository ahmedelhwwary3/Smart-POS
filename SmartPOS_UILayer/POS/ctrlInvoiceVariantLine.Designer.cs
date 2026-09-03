namespace SmartPOS_UILayer.POS
{
    partial class ctrlInvoiceVariantLine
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
            lblProductVariantName = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            nudQuantity = new NumericUpDown();
            lblProductName = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblUnitPrice = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTotalPrice = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            pnlLine = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            pnlLine.SuspendLayout();
            SuspendLayout();
            // 
            // lblProductVariantName
            // 
            lblProductVariantName.AutoSize = true;
            lblProductVariantName.Location = new Point(6, 31);
            lblProductVariantName.Name = "lblProductVariantName";
            lblProductVariantName.Size = new Size(35, 15);
            lblProductVariantName.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblProductVariantName.TabIndex = 8;
            lblProductVariantName.Text = "Pepsi";
            // 
            // nudQuantity
            // 
            nudQuantity.DecimalPlaces = 2;
            nudQuantity.Increment = new decimal(new int[] { 10, 0, 0, 196608 });
            nudQuantity.Location = new Point(358, 6);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(186, 23);
            nudQuantity.TabIndex = 11;
            nudQuantity.ValueChanged += nudQuantity_ValueChanged;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(6, 6);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(84, 15);
            lblProductName.TabIndex = 12;
            lblProductName.Text = "Product Name";
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(300, 8);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(28, 15);
            lblUnitPrice.TabIndex = 13;
            lblUnitPrice.Text = "5 LE";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(300, 33);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(34, 15);
            lblTotalPrice.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblTotalPrice.TabIndex = 14;
            lblTotalPrice.Text = "50 LE";
            // 
            // pnlLine
            // 
            pnlLine.Controls.Add(lblTotalPrice);
            pnlLine.Controls.Add(nudQuantity);
            pnlLine.Controls.Add(lblUnitPrice);
            pnlLine.CustomizableEdges = customizableEdges1;
            pnlLine.Dock = DockStyle.Fill;
            pnlLine.Location = new Point(0, 0);
            pnlLine.Name = "pnlLine";
            pnlLine.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlLine.Size = new Size(561, 55);
            pnlLine.TabIndex = 15;
            // 
            // ctrlInvoiceVariantLine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(lblProductName);
            Controls.Add(lblProductVariantName);
            Controls.Add(pnlLine);
            Name = "ctrlInvoiceVariantLine";
            Size = new Size(561, 55);
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            pnlLine.ResumeLayout(false);
            pnlLine.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Global.Controls.ctrlSmartLabel lblProductVariantName;
        private NumericUpDown nudQuantity;
        private Global.Controls.ctrlSmartLabel lblProductName;
        private Global.Controls.ctrlSmartLabel lblUnitPrice;
        private Global.Controls.ctrlSmartLabel lblTotalPrice;
        private Guna.UI2.WinForms.Guna2Panel pnlLine;
    }
}
