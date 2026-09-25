namespace SmartPOS_UILayer.POS
{
    partial class dlgSuspendedInvoices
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            lstSuspendedInvoices = new ListBox();
            lblSuspendedInvoices = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblInvoiceDetails = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCustomer = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSuspendedAtText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            flwInvoiceVariants = new FlowLayoutPanel();
            lblSubTotalText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDiscountText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDeliverylFeeText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTotalPriceText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSubTotalValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTotalPriceValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDiscountValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDeliverylFeeValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSuspendedAtValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lblSuspendedInvoices);
            splitContainer1.Panel1.Controls.Add(lstSuspendedInvoices);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lblSuspendedAtValue);
            splitContainer1.Panel2.Controls.Add(lblDeliverylFeeValue);
            splitContainer1.Panel2.Controls.Add(lblDiscountValue);
            splitContainer1.Panel2.Controls.Add(lblSubTotalText);
            splitContainer1.Panel2.Controls.Add(lblDiscountText);
            splitContainer1.Panel2.Controls.Add(lblDeliverylFeeText);
            splitContainer1.Panel2.Controls.Add(lblTotalPriceText);
            splitContainer1.Panel2.Controls.Add(lblSubTotalValue);
            splitContainer1.Panel2.Controls.Add(lblTotalPriceValue);
            splitContainer1.Panel2.Controls.Add(flwInvoiceVariants);
            splitContainer1.Panel2.Controls.Add(lblSuspendedAtText);
            splitContainer1.Panel2.Controls.Add(lblCustomer);
            splitContainer1.Panel2.Controls.Add(lblInvoiceDetails);
            splitContainer1.Size = new Size(907, 527);
            splitContainer1.SplitterDistance = 489;
            splitContainer1.TabIndex = 0;
            // 
            // lstSuspendedInvoices
            // 
            lstSuspendedInvoices.Dock = DockStyle.Bottom;
            lstSuspendedInvoices.FormattingEnabled = true;
            lstSuspendedInvoices.ItemHeight = 15;
            lstSuspendedInvoices.Location = new Point(0, 43);
            lstSuspendedInvoices.Name = "lstSuspendedInvoices";
            lstSuspendedInvoices.Size = new Size(489, 484);
            lstSuspendedInvoices.TabIndex = 0;
            // 
            // lblSuspendedInvoices
            // 
            lblSuspendedInvoices.AutoSize = true;
            lblSuspendedInvoices.Location = new Point(174, 15);
            lblSuspendedInvoices.Name = "lblSuspendedInvoices";
            lblSuspendedInvoices.Size = new Size(108, 15);
            lblSuspendedInvoices.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblSuspendedInvoices.TabIndex = 1;
            lblSuspendedInvoices.Text = "SuspendedInvoices";
            // 
            // lblInvoiceDetails
            // 
            lblInvoiceDetails.AutoSize = true;
            lblInvoiceDetails.Location = new Point(178, 15);
            lblInvoiceDetails.Name = "lblInvoiceDetails";
            lblInvoiceDetails.Size = new Size(80, 15);
            lblInvoiceDetails.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lblInvoiceDetails.TabIndex = 2;
            lblInvoiceDetails.Text = "InvoiceDetails";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(14, 65);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(59, 15);
            lblCustomer.TabIndex = 3;
            lblCustomer.Text = "Customer";
            // 
            // lblSuspendedAtText
            // 
            lblSuspendedAtText.AutoSize = true;
            lblSuspendedAtText.Location = new Point(14, 482);
            lblSuspendedAtText.Name = "lblSuspendedAtText";
            lblSuspendedAtText.Size = new Size(80, 15);
            lblSuspendedAtText.TabIndex = 8;
            lblSuspendedAtText.Text = "Suspended At";
            // 
            // flwInvoiceVariants
            // 
            flwInvoiceVariants.AutoScroll = true;
            flwInvoiceVariants.FlowDirection = FlowDirection.TopDown;
            flwInvoiceVariants.Location = new Point(14, 87);
            flwInvoiceVariants.Name = "flwInvoiceVariants";
            flwInvoiceVariants.Padding = new Padding(3);
            flwInvoiceVariants.Size = new Size(388, 202);
            flwInvoiceVariants.TabIndex = 2;
            flwInvoiceVariants.WrapContents = false;
            // 
            // lblSubTotalText
            // 
            lblSubTotalText.AutoSize = true;
            lblSubTotalText.Location = new Point(16, 298);
            lblSubTotalText.Name = "lblSubTotalText";
            lblSubTotalText.Size = new Size(52, 15);
            lblSubTotalText.TabIndex = 9;
            lblSubTotalText.Text = "SubTotal";
            // 
            // lblDiscountText
            // 
            lblDiscountText.AutoSize = true;
            lblDiscountText.Location = new Point(16, 336);
            lblDiscountText.Name = "lblDiscountText";
            lblDiscountText.Size = new Size(54, 15);
            lblDiscountText.TabIndex = 10;
            lblDiscountText.Text = "Discount";
            // 
            // lblDeliverylFeeText
            // 
            lblDeliverylFeeText.AutoSize = true;
            lblDeliverylFeeText.Location = new Point(16, 374);
            lblDeliverylFeeText.Name = "lblDeliverylFeeText";
            lblDeliverylFeeText.Size = new Size(70, 15);
            lblDeliverylFeeText.TabIndex = 11;
            lblDeliverylFeeText.Text = "Delivery Fee";
            // 
            // lblTotalPriceText
            // 
            lblTotalPriceText.AutoSize = true;
            lblTotalPriceText.Location = new Point(16, 412);
            lblTotalPriceText.Name = "lblTotalPriceText";
            lblTotalPriceText.Size = new Size(32, 15);
            lblTotalPriceText.TabIndex = 12;
            lblTotalPriceText.Text = "Total";
            // 
            // lblSubTotalValue
            // 
            lblSubTotalValue.AutoSize = true;
            lblSubTotalValue.Location = new Point(350, 298);
            lblSubTotalValue.Name = "lblSubTotalValue";
            lblSubTotalValue.Size = new Size(52, 15);
            lblSubTotalValue.TabIndex = 14;
            lblSubTotalValue.Text = "SubTotal";
            // 
            // lblTotalPriceValue
            // 
            lblTotalPriceValue.AutoSize = true;
            lblTotalPriceValue.Location = new Point(370, 412);
            lblTotalPriceValue.Name = "lblTotalPriceValue";
            lblTotalPriceValue.Size = new Size(32, 15);
            lblTotalPriceValue.TabIndex = 13;
            lblTotalPriceValue.Text = "Total";
            // 
            // lblDiscountValue
            // 
            lblDiscountValue.AutoSize = true;
            lblDiscountValue.Location = new Point(348, 336);
            lblDiscountValue.Name = "lblDiscountValue";
            lblDiscountValue.Size = new Size(54, 15);
            lblDiscountValue.TabIndex = 15;
            lblDiscountValue.Text = "Discount";
            // 
            // lblDeliverylFeeValue
            // 
            lblDeliverylFeeValue.AutoSize = true;
            lblDeliverylFeeValue.Location = new Point(348, 374);
            lblDeliverylFeeValue.Name = "lblDeliverylFeeValue";
            lblDeliverylFeeValue.Size = new Size(54, 15);
            lblDeliverylFeeValue.TabIndex = 16;
            lblDeliverylFeeValue.Text = "Discount";
            // 
            // lblSuspendedAtValue
            // 
            lblSuspendedAtValue.AutoSize = true;
            lblSuspendedAtValue.Location = new Point(110, 482);
            lblSuspendedAtValue.Name = "lblSuspendedAtValue";
            lblSuspendedAtValue.Size = new Size(80, 15);
            lblSuspendedAtValue.TabIndex = 17;
            lblSuspendedAtValue.Text = "1/1/2026 2PM";
            // 
            // dlgSuspendedInvoices
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(907, 527);
            Controls.Add(splitContainer1);
            Name = "dlgSuspendedInvoices";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private ListBox lstSuspendedInvoices;
        private Global.Controls.ctrlSmartLabel lblSuspendedInvoices;
        private Global.Controls.ctrlSmartLabel lblInvoiceDetails;
        private Global.Controls.ctrlSmartLabel lblSuspendedAtText;
        private Global.Controls.ctrlSmartLabel lblCustomer;
        private FlowLayoutPanel flwInvoiceVariants;
        private Global.Controls.ctrlSmartLabel lblSubTotalText;
        private Global.Controls.ctrlSmartLabel lblDiscountText;
        private Global.Controls.ctrlSmartLabel lblDeliverylFeeText;
        private Global.Controls.ctrlSmartLabel lblTotalPriceText;
        private Global.Controls.ctrlSmartLabel lblSubTotalValue;
        private Global.Controls.ctrlSmartLabel lblTotalPriceValue;
        private Global.Controls.ctrlSmartLabel lblDeliverylFeeValue;
        private Global.Controls.ctrlSmartLabel lblDiscountValue;
        private Global.Controls.ctrlSmartLabel lblSuspendedAtValue;
    }
}