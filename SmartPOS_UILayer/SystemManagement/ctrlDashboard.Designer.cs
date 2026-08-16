namespace SmartPOS_UILayer.SystemMangement
{
    partial class ctrlDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlDashboard));
            ctrlDeliveryInvoices = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlKPICard();
            ctrlTakeawayInvoices = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlKPICard();
            ctrlDeliverySales = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlKPICard();
            ctrlTakeawaySales = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlKPICard();
            ctrlNewCustomers = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlKPICard();
            SuspendLayout();
            // 
            // ctrlDeliveryInvoices
            // 
            ctrlDeliveryInvoices.BackColor = Color.Transparent;
            ctrlDeliveryInvoices.DescriptionTag = "Description";
            ctrlDeliveryInvoices.Icon = (Image)resources.GetObject("ctrlDeliveryInvoices.Icon");
            ctrlDeliveryInvoices.Location = new Point(1259, 131);
            ctrlDeliveryInvoices.Name = "ctrlDeliveryInvoices";
            ctrlDeliveryInvoices.Size = new Size(247, 183);
            ctrlDeliveryInvoices.TabIndex = 2;
            ctrlDeliveryInvoices.TitleTag = "Title";
            ctrlDeliveryInvoices.Value = "Value";
            // 
            // ctrlTakeawayInvoices
            // 
            ctrlTakeawayInvoices.BackColor = Color.Transparent;
            ctrlTakeawayInvoices.DescriptionTag = "Description";
            ctrlTakeawayInvoices.Icon = (Image)resources.GetObject("ctrlTakeawayInvoices.Icon");
            ctrlTakeawayInvoices.Location = new Point(987, 131);
            ctrlTakeawayInvoices.Name = "ctrlTakeawayInvoices";
            ctrlTakeawayInvoices.Size = new Size(247, 183);
            ctrlTakeawayInvoices.TabIndex = 3;
            ctrlTakeawayInvoices.TitleTag = "Title";
            ctrlTakeawayInvoices.Value = "Value";
            // 
            // ctrlDeliverySales
            // 
            ctrlDeliverySales.BackColor = Color.Transparent;
            ctrlDeliverySales.DescriptionTag = "Description";
            ctrlDeliverySales.Icon = (Image)resources.GetObject("ctrlDeliverySales.Icon");
            ctrlDeliverySales.Location = new Point(171, 131);
            ctrlDeliverySales.Name = "ctrlDeliverySales";
            ctrlDeliverySales.Size = new Size(247, 183);
            ctrlDeliverySales.TabIndex = 4;
            ctrlDeliverySales.TitleTag = "Title";
            ctrlDeliverySales.Value = "Value";
            // 
            // ctrlTakeawaySales
            // 
            ctrlTakeawaySales.BackColor = Color.Transparent;
            ctrlTakeawaySales.DescriptionTag = "Description";
            ctrlTakeawaySales.Icon = (Image)resources.GetObject("ctrlTakeawaySales.Icon");
            ctrlTakeawaySales.Location = new Point(443, 131);
            ctrlTakeawaySales.Name = "ctrlTakeawaySales";
            ctrlTakeawaySales.Size = new Size(247, 183);
            ctrlTakeawaySales.TabIndex = 5;
            ctrlTakeawaySales.TitleTag = "Title";
            ctrlTakeawaySales.Value = "Value";
            // 
            // ctrlNewCustomers
            // 
            ctrlNewCustomers.BackColor = Color.Transparent;
            ctrlNewCustomers.DescriptionTag = "Description";
            ctrlNewCustomers.Icon = (Image)resources.GetObject("ctrlNewCustomers.Icon");
            ctrlNewCustomers.Location = new Point(715, 131);
            ctrlNewCustomers.Name = "ctrlNewCustomers";
            ctrlNewCustomers.Size = new Size(247, 183);
            ctrlNewCustomers.TabIndex = 33;
            ctrlNewCustomers.Tag = "";
            ctrlNewCustomers.TitleTag = "Title";
            ctrlNewCustomers.Value = "Value";
            // 
            // ctrlDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            Controls.Add(ctrlNewCustomers);
            Controls.Add(ctrlTakeawaySales);
            Controls.Add(ctrlDeliverySales);
            Controls.Add(ctrlTakeawayInvoices);
            Controls.Add(ctrlDeliveryInvoices);
            Name = "ctrlDashboard";
            Size = new Size(1609, 856);
            Controls.SetChildIndex(ctrlDeliveryInvoices, 0);
            Controls.SetChildIndex(ctrlTakeawayInvoices, 0);
            Controls.SetChildIndex(ctrlDeliverySales, 0);
            Controls.SetChildIndex(ctrlTakeawaySales, 0);
            Controls.SetChildIndex(ctrlNewCustomers, 0);
            ResumeLayout(false);
        }

        #endregion

        private SystemManagement.CardControls.ctrlKPICard ctrlDeliveryInvoices;
        private SystemManagement.CardControls.ctrlKPICard ctrlTakeawayInvoices;
        private SystemManagement.CardControls.ctrlKPICard ctrlDeliverySales;
        private SystemManagement.CardControls.ctrlKPICard ctrlTakeawaySales;
        private SystemManagement.CardControls.ctrlKPICard ctrlNewCustomers;
    }
}
