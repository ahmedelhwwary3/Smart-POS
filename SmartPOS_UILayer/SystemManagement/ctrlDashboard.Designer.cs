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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            ctrlSales = new SmartPOS_UILayer.SystemManagement.ContentControls.ctrlSmartCard();
            ctrlInvoices = new SmartPOS_UILayer.SystemManagement.ContentControls.ctrlSmartCard();
            ctrlProducts = new SmartPOS_UILayer.SystemManagement.ContentControls.ctrlSmartCard();
            ctrlUsers = new SmartPOS_UILayer.SystemManagement.ContentControls.ctrlSmartCard();
            ctrlSmartSeperatorPanel1 = new SmartPOS_UILayer.Controls.ctrlSmartSeperatorPanel();
            lbl1 = new Label();
            guna2ShadowPanel2 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            llNewSales = new LinkLabel();
            llProducts = new LinkLabel();
            llInventory = new LinkLabel();
            llReports = new LinkLabel();
            llUsers = new LinkLabel();
            lblQuickActions = new Label();
            flwAlerts = new FlowLayoutPanel();
            pnlAlertsTitle = new Guna.UI2.WinForms.Guna2Panel();
            tblAlerts = new TableLayoutPanel();
            guna2ShadowPanel2.SuspendLayout();
            pnlAlertsTitle.SuspendLayout();
            tblAlerts.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlSales
            // 
            ctrlSales.BackColor = Color.Transparent;
            ctrlSales.Location = new Point(24, 124);
            ctrlSales.Name = "ctrlSales";
            ctrlSales.Size = new Size(170, 113);
            ctrlSales.TabIndex = 2;
            // 
            // ctrlInvoices
            // 
            ctrlInvoices.BackColor = Color.Transparent;
            ctrlInvoices.Location = new Point(212, 124);
            ctrlInvoices.Name = "ctrlInvoices";
            ctrlInvoices.Size = new Size(170, 113);
            ctrlInvoices.TabIndex = 3;
            // 
            // ctrlProducts
            // 
            ctrlProducts.BackColor = Color.Transparent;
            ctrlProducts.Location = new Point(400, 124);
            ctrlProducts.Name = "ctrlProducts";
            ctrlProducts.Size = new Size(170, 113);
            ctrlProducts.TabIndex = 4;
            // 
            // ctrlUsers
            // 
            ctrlUsers.BackColor = Color.Transparent;
            ctrlUsers.Location = new Point(588, 124);
            ctrlUsers.Name = "ctrlUsers";
            ctrlUsers.Size = new Size(170, 113);
            ctrlUsers.TabIndex = 5;
            // 
            // ctrlSmartSeperatorPanel1
            // 
            ctrlSmartSeperatorPanel1.BackColor = Color.FromArgb(225, 230, 238);
            ctrlSmartSeperatorPanel1.CustomizableEdges = customizableEdges1;
            ctrlSmartSeperatorPanel1.Location = new Point(89, 28);
            ctrlSmartSeperatorPanel1.Name = "ctrlSmartSeperatorPanel1";
            ctrlSmartSeperatorPanel1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            ctrlSmartSeperatorPanel1.Size = new Size(173, 1);
            ctrlSmartSeperatorPanel1.TabIndex = 24;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(110, 8);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(121, 15);
            lbl1.TabIndex = 19;
            lbl1.Tag = "RecentSecurityAlerts";
            lbl1.Text = "Recent Security Alerts";
            // 
            // guna2ShadowPanel2
            // 
            guna2ShadowPanel2.BackColor = Color.Transparent;
            guna2ShadowPanel2.Controls.Add(llNewSales);
            guna2ShadowPanel2.Controls.Add(llProducts);
            guna2ShadowPanel2.Controls.Add(llInventory);
            guna2ShadowPanel2.Controls.Add(llReports);
            guna2ShadowPanel2.Controls.Add(llUsers);
            guna2ShadowPanel2.Controls.Add(lblQuickActions);
            guna2ShadowPanel2.FillColor = Color.White;
            guna2ShadowPanel2.Location = new Point(24, 481);
            guna2ShadowPanel2.Name = "guna2ShadowPanel2";
            guna2ShadowPanel2.Radius = 10;
            guna2ShadowPanel2.ShadowColor = Color.Black;
            guna2ShadowPanel2.ShadowDepth = 50;
            guna2ShadowPanel2.Size = new Size(734, 97);
            guna2ShadowPanel2.TabIndex = 30;
            // 
            // llNewSales
            // 
            llNewSales.AutoSize = true;
            llNewSales.Location = new Point(156, 57);
            llNewSales.Name = "llNewSales";
            llNewSales.Size = new Size(57, 15);
            llNewSales.TabIndex = 29;
            llNewSales.TabStop = true;
            llNewSales.Tag = "NewSales";
            llNewSales.Text = "NewSales";
            // 
            // llProducts
            // 
            llProducts.AutoSize = true;
            llProducts.Location = new Point(253, 57);
            llProducts.Name = "llProducts";
            llProducts.Size = new Size(54, 15);
            llProducts.TabIndex = 28;
            llProducts.TabStop = true;
            llProducts.Tag = "Products";
            llProducts.Text = "Products";
            // 
            // llInventory
            // 
            llInventory.AutoSize = true;
            llInventory.Location = new Point(347, 57);
            llInventory.Name = "llInventory";
            llInventory.Size = new Size(57, 15);
            llInventory.TabIndex = 27;
            llInventory.TabStop = true;
            llInventory.Tag = "Inventory";
            llInventory.Text = "Inventory";
            // 
            // llReports
            // 
            llReports.AutoSize = true;
            llReports.Location = new Point(444, 57);
            llReports.Name = "llReports";
            llReports.Size = new Size(47, 15);
            llReports.TabIndex = 26;
            llReports.TabStop = true;
            llReports.Tag = "Reports";
            llReports.Text = "Reports";
            // 
            // llUsers
            // 
            llUsers.AutoSize = true;
            llUsers.Location = new Point(531, 57);
            llUsers.Name = "llUsers";
            llUsers.Size = new Size(35, 15);
            llUsers.TabIndex = 25;
            llUsers.TabStop = true;
            llUsers.Tag = "Users";
            llUsers.Text = "Users";
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Location = new Point(32, 20);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(78, 15);
            lblQuickActions.TabIndex = 19;
            lblQuickActions.Tag = "QuickActions";
            lblQuickActions.Text = "QuickActions";
            // 
            // flwAlerts
            // 
            flwAlerts.AutoScroll = true;
            flwAlerts.BackColor = Color.White;
            flwAlerts.Dock = DockStyle.Fill;
            flwAlerts.FlowDirection = FlowDirection.TopDown;
            flwAlerts.Location = new Point(3, 43);
            flwAlerts.Name = "flwAlerts";
            flwAlerts.Size = new Size(346, 173);
            flwAlerts.TabIndex = 31;
            flwAlerts.WrapContents = false;
            // 
            // pnlAlertsTitle
            // 
            pnlAlertsTitle.BackColor = Color.White;
            pnlAlertsTitle.Controls.Add(lbl1);
            pnlAlertsTitle.Controls.Add(ctrlSmartSeperatorPanel1);
            pnlAlertsTitle.CustomizableEdges = customizableEdges3;
            pnlAlertsTitle.Dock = DockStyle.Fill;
            pnlAlertsTitle.Location = new Point(3, 3);
            pnlAlertsTitle.Name = "pnlAlertsTitle";
            pnlAlertsTitle.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlAlertsTitle.Size = new Size(346, 34);
            pnlAlertsTitle.TabIndex = 0;
            // 
            // tblAlerts
            // 
            tblAlerts.ColumnCount = 1;
            tblAlerts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblAlerts.Controls.Add(flwAlerts, 0, 1);
            tblAlerts.Controls.Add(pnlAlertsTitle, 0, 0);
            tblAlerts.Location = new Point(230, 250);
            tblAlerts.Name = "tblAlerts";
            tblAlerts.RowCount = 2;
            tblAlerts.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblAlerts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblAlerts.Size = new Size(352, 219);
            tblAlerts.TabIndex = 32;
            // 
            // ctrlDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblAlerts);
            Controls.Add(guna2ShadowPanel2);
            Controls.Add(ctrlUsers);
            Controls.Add(ctrlProducts);
            Controls.Add(ctrlInvoices);
            Controls.Add(ctrlSales);
            Name = "ctrlDashboard";
            Size = new Size(784, 592);
            Load += ctrlDashboard_Load;
            Controls.SetChildIndex(ctrlSales, 0);
            Controls.SetChildIndex(ctrlInvoices, 0);
            Controls.SetChildIndex(ctrlProducts, 0);
            Controls.SetChildIndex(ctrlUsers, 0);
            Controls.SetChildIndex(guna2ShadowPanel2, 0);
            Controls.SetChildIndex(tblAlerts, 0);
            guna2ShadowPanel2.ResumeLayout(false);
            guna2ShadowPanel2.PerformLayout();
            pnlAlertsTitle.ResumeLayout(false);
            pnlAlertsTitle.PerformLayout();
            tblAlerts.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SystemManagement.ContentControls.ctrlSmartCard ctrlSales;
        private SystemManagement.ContentControls.ctrlSmartCard ctrlInvoices;
        private SystemManagement.ContentControls.ctrlSmartCard ctrlProducts;
        private SystemManagement.ContentControls.ctrlSmartCard ctrlUsers;
        private Label lbl1;
        private Controls.ctrlSmartSeperatorPanel ctrlSmartSeperatorPanel1;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel2;
        private Label lblQuickActions;
        private FlowLayoutPanel flwAlerts;
        private Guna.UI2.WinForms.Guna2Panel pnlAlertsTitle;
        private TableLayoutPanel tblAlerts;
        private LinkLabel llNewSales;
        private LinkLabel llProducts;
        private LinkLabel llInventory;
        private LinkLabel llReports;
        private LinkLabel llUsers;
    }
}
