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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            dgvSuspendedInvoices = new Guna.UI2.WinForms.Guna2DataGridView();
            cmsCompleteInvoice = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            lblSuspendedInvoices = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            flwItems = new FlowLayoutPanel();
            lblCustomerValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSuspendedAtValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDeliverylFeeValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDiscountValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSubTotalText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDiscountText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblDeliverylFeeText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTotalPriceText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSubTotalValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblTotalPriceValue = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblSuspendedAtText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCustomerText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblInvoiceDetails = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuspendedInvoices).BeginInit();
            cmsCompleteInvoice.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(dgvSuspendedInvoices);
            splitContainer1.Panel1.Controls.Add(lblSuspendedInvoices);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(flwItems);
            splitContainer1.Panel2.Controls.Add(lblCustomerValue);
            splitContainer1.Panel2.Controls.Add(lblSuspendedAtValue);
            splitContainer1.Panel2.Controls.Add(lblDeliverylFeeValue);
            splitContainer1.Panel2.Controls.Add(lblDiscountValue);
            splitContainer1.Panel2.Controls.Add(lblSubTotalText);
            splitContainer1.Panel2.Controls.Add(lblDiscountText);
            splitContainer1.Panel2.Controls.Add(lblDeliverylFeeText);
            splitContainer1.Panel2.Controls.Add(lblTotalPriceText);
            splitContainer1.Panel2.Controls.Add(lblSubTotalValue);
            splitContainer1.Panel2.Controls.Add(lblTotalPriceValue);
            splitContainer1.Panel2.Controls.Add(lblSuspendedAtText);
            splitContainer1.Panel2.Controls.Add(lblCustomerText);
            splitContainer1.Panel2.Controls.Add(lblInvoiceDetails);
            splitContainer1.Size = new Size(907, 527);
            splitContainer1.SplitterDistance = 489;
            splitContainer1.TabIndex = 0;
            // 
            // dgvSuspendedInvoices
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvSuspendedInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSuspendedInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSuspendedInvoices.ColumnHeadersHeight = 4;
            dgvSuspendedInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvSuspendedInvoices.ContextMenuStrip = cmsCompleteInvoice;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSuspendedInvoices.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSuspendedInvoices.Dock = DockStyle.Bottom;
            dgvSuspendedInvoices.GridColor = Color.FromArgb(231, 229, 255);
            dgvSuspendedInvoices.Location = new Point(0, 65);
            dgvSuspendedInvoices.Name = "dgvSuspendedInvoices";
            dgvSuspendedInvoices.RowHeadersVisible = false;
            dgvSuspendedInvoices.Size = new Size(489, 462);
            dgvSuspendedInvoices.TabIndex = 2;
            dgvSuspendedInvoices.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvSuspendedInvoices.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvSuspendedInvoices.ThemeStyle.HeaderStyle.Height = 4;
            dgvSuspendedInvoices.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvSuspendedInvoices.ThemeStyle.RowsStyle.Height = 25; 
            dgvSuspendedInvoices.DataBindingComplete += dgvSuspendedInvoices_DataBindingComplete;
            dgvSuspendedInvoices.SelectionChanged += dgvSuspendedInvoices_SelectionChanged;
            // 
            // cmsCompleteInvoice
            // 
            cmsCompleteInvoice.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            cmsCompleteInvoice.Name = "cmsCompleteInvoice";
            cmsCompleteInvoice.RenderStyle.ArrowColor = Color.FromArgb(151, 143, 255);
            cmsCompleteInvoice.RenderStyle.BorderColor = Color.Gainsboro;
            cmsCompleteInvoice.RenderStyle.ColorTable = null;
            cmsCompleteInvoice.RenderStyle.RoundedEdges = true;
            cmsCompleteInvoice.RenderStyle.SelectionArrowColor = Color.White;
            cmsCompleteInvoice.RenderStyle.SelectionBackColor = Color.FromArgb(100, 88, 255);
            cmsCompleteInvoice.RenderStyle.SelectionForeColor = Color.White;
            cmsCompleteInvoice.RenderStyle.SeparatorColor = Color.Gainsboro;
            cmsCompleteInvoice.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            cmsCompleteInvoice.Size = new Size(68, 26);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(67, 22);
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
            // flwItems
            // 
            flwItems.Location = new Point(16, 83);
            flwItems.Name = "flwItems";
            flwItems.Size = new Size(386, 198);
            flwItems.TabIndex = 19;
            // 
            // lblCustomerValue
            // 
            lblCustomerValue.AutoSize = true;
            lblCustomerValue.Location = new Point(343, 65);
            lblCustomerValue.Name = "lblCustomerValue";
            lblCustomerValue.Size = new Size(59, 15);
            lblCustomerValue.TabIndex = 18;
            lblCustomerValue.Text = "Customer";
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
            // lblDeliverylFeeValue
            // 
            lblDeliverylFeeValue.AutoSize = true;
            lblDeliverylFeeValue.Location = new Point(348, 374);
            lblDeliverylFeeValue.Name = "lblDeliverylFeeValue";
            lblDeliverylFeeValue.Size = new Size(54, 15);
            lblDeliverylFeeValue.TabIndex = 16;
            lblDeliverylFeeValue.Text = "Discount";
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
            // lblSuspendedAtText
            // 
            lblSuspendedAtText.AutoSize = true;
            lblSuspendedAtText.Location = new Point(14, 482);
            lblSuspendedAtText.Name = "lblSuspendedAtText";
            lblSuspendedAtText.Size = new Size(80, 15);
            lblSuspendedAtText.TabIndex = 8;
            lblSuspendedAtText.Text = "Suspended At";
            // 
            // lblCustomerText
            // 
            lblCustomerText.AutoSize = true;
            lblCustomerText.Location = new Point(14, 65);
            lblCustomerText.Name = "lblCustomerText";
            lblCustomerText.Size = new Size(59, 15);
            lblCustomerText.TabIndex = 3;
            lblCustomerText.Text = "Customer";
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
            ((System.ComponentModel.ISupportInitialize)dgvSuspendedInvoices).EndInit();
            cmsCompleteInvoice.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Global.Controls.ctrlSmartLabel lblSuspendedInvoices;
        private Global.Controls.ctrlSmartLabel lblInvoiceDetails;
        private Global.Controls.ctrlSmartLabel lblSuspendedAtText;
        private Global.Controls.ctrlSmartLabel lblCustomerText;
        private Global.Controls.ctrlSmartLabel lblSubTotalText;
        private Global.Controls.ctrlSmartLabel lblDiscountText;
        private Global.Controls.ctrlSmartLabel lblDeliverylFeeText;
        private Global.Controls.ctrlSmartLabel lblTotalPriceText;
        private Global.Controls.ctrlSmartLabel lblSubTotalValue;
        private Global.Controls.ctrlSmartLabel lblTotalPriceValue;
        private Global.Controls.ctrlSmartLabel lblDeliverylFeeValue;
        private Global.Controls.ctrlSmartLabel lblDiscountValue;
        private Global.Controls.ctrlSmartLabel lblSuspendedAtValue;
        private Guna.UI2.WinForms.Guna2DataGridView dgvSuspendedInvoices;
        private Global.Controls.ctrlSmartLabel lblCustomerValue;
        private FlowLayoutPanel flwItems;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip cmsCompleteInvoice;
        private ToolStripMenuItem toolStripMenuItem1;
    }
}