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
            ctrlInvoices = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlDashboardKPICard();
            ctrlReturns = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlDashboardKPICard();
            ctrlProfits = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlDashboardKPICard();
            ctrlSales = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlDashboardKPICard();
            ctrlCustomers = new SmartPOS_UILayer.SystemManagement.CardControls.ctrlDashboardKPICard();
            SuspendLayout();
            // 
            // ctrlInvoices
            // 
            ctrlInvoices.BackColor = Color.Transparent;
            ctrlInvoices.Icon = null;
            ctrlInvoices.Location = new Point(711, 131);
            ctrlInvoices.Name = "ctrlInvoices";
            ctrlInvoices.Size = new Size(247, 183);
            ctrlInvoices.TabIndex = 2;
            ctrlInvoices.TitleTag = "Title";
            ctrlInvoices.Value = "Value";
            // 
            // ctrlReturns
            // 
            ctrlReturns.BackColor = Color.Transparent;
            ctrlReturns.Icon = null;
            ctrlReturns.Location = new Point(981, 131);
            ctrlReturns.Name = "ctrlReturns";
            ctrlReturns.Size = new Size(247, 183);
            ctrlReturns.TabIndex = 3;
            ctrlReturns.TitleTag = "Title";
            ctrlReturns.Value = "Value";
            // 
            // ctrlProfits
            // 
            ctrlProfits.BackColor = Color.Transparent;
            ctrlProfits.Icon = null;
            ctrlProfits.Location = new Point(441, 131);
            ctrlProfits.Name = "ctrlProfits";
            ctrlProfits.Size = new Size(247, 183);
            ctrlProfits.TabIndex = 4;
            ctrlProfits.TitleTag = "Title";
            ctrlProfits.Value = "Value";
            // 
            // ctrlSales
            // 
            ctrlSales.BackColor = Color.Transparent;
            ctrlSales.Icon = null;
            ctrlSales.Location = new Point(171, 131);
            ctrlSales.Name = "ctrlSales";
            ctrlSales.Size = new Size(247, 183);
            ctrlSales.TabIndex = 5;
            ctrlSales.TitleTag = "Title";
            ctrlSales.Value = "Value";
            // 
            // ctrlCustomers
            // 
            ctrlCustomers.BackColor = Color.Transparent;
            ctrlCustomers.Icon = null;
            ctrlCustomers.Location = new Point(1251, 131);
            ctrlCustomers.Name = "ctrlCustomers";
            ctrlCustomers.Size = new Size(247, 183);
            ctrlCustomers.TabIndex = 33;
            ctrlCustomers.Tag = "";
            ctrlCustomers.TitleTag = "Title";
            ctrlCustomers.Value = "Value";
            // 
            // ctrlDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            Controls.Add(ctrlCustomers);
            Controls.Add(ctrlSales);
            Controls.Add(ctrlProfits);
            Controls.Add(ctrlReturns);
            Controls.Add(ctrlInvoices);
            Name = "ctrlDashboard";
            Size = new Size(1609, 856);
            Controls.SetChildIndex(ctrlInvoices, 0);
            Controls.SetChildIndex(ctrlReturns, 0);
            Controls.SetChildIndex(ctrlProfits, 0);
            Controls.SetChildIndex(ctrlSales, 0);
            Controls.SetChildIndex(ctrlCustomers, 0);
            ResumeLayout(false);
        }

        #endregion

        private SystemManagement.CardControls.ctrlDashboardKPICard ctrlInvoices;
        private SystemManagement.CardControls.ctrlDashboardKPICard ctrlReturns;
        private SystemManagement.CardControls.ctrlDashboardKPICard ctrlProfits;
        private SystemManagement.CardControls.ctrlDashboardKPICard ctrlSales;
        private SystemManagement.CardControls.ctrlDashboardKPICard ctrlCustomers;
    }
}
