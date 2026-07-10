namespace SmartPOS_UILayer.Login
{
    partial class frmLauncher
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            tblLauncher = new TableLayoutPanel();
            pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            btnLogout = new Guna.UI2.WinForms.Guna2Button();
            btnExit = new Guna.UI2.WinForms.Guna2Button();
            pnlBody = new Guna.UI2.WinForms.Guna2Panel();
            lblPOS = new Label();
            lblDashboard = new Label();
            btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            btnPOS = new Guna.UI2.WinForms.Guna2Button();
            pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            lblRole = new Label();
            lblWelcomeUser = new Label();
            tblLauncher.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tblLauncher
            // 
            tblLauncher.ColumnCount = 1;
            tblLauncher.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLauncher.Controls.Add(pnlFooter, 0, 2);
            tblLauncher.Controls.Add(pnlBody, 0, 1);
            tblLauncher.Controls.Add(pnlHeader, 0, 0);
            tblLauncher.Dock = DockStyle.Fill;
            tblLauncher.Location = new Point(0, 0);
            tblLauncher.Name = "tblLauncher";
            tblLauncher.RowCount = 3;
            tblLauncher.RowStyles.Add(new RowStyle(SizeType.Percent, 12.902256F));
            tblLauncher.RowStyles.Add(new RowStyle(SizeType.Percent, 75.18797F));
            tblLauncher.RowStyles.Add(new RowStyle(SizeType.Percent, 11.9097748F));
            tblLauncher.Size = new Size(683, 618);
            tblLauncher.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnLogout);
            pnlFooter.Controls.Add(btnExit);
            pnlFooter.CustomizableEdges = customizableEdges5;
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(3, 546);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlFooter.Size = new Size(677, 69);
            pnlFooter.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.CustomizableEdges = customizableEdges1;
            btnLogout.DisabledState.BorderColor = Color.DarkGray;
            btnLogout.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogout.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogout.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(87, 8);
            btnLogout.Name = "btnLogout";
            btnLogout.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLogout.Size = new Size(130, 52);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExit
            // 
            btnExit.CustomizableEdges = customizableEdges3;
            btnExit.DisabledState.BorderColor = Color.DarkGray;
            btnExit.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExit.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExit.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExit.Font = new Font("Segoe UI", 9F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(451, 8);
            btnExit.Name = "btnExit";
            btnExit.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnExit.Size = new Size(130, 52);
            btnExit.TabIndex = 0;
            btnExit.Text = "Exit";
            btnExit.Click += btnExit_Click;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(lblPOS);
            pnlBody.Controls.Add(lblDashboard);
            pnlBody.Controls.Add(btnDashboard);
            pnlBody.Controls.Add(btnPOS);
            pnlBody.CustomizableEdges = customizableEdges11;
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(3, 82);
            pnlBody.Name = "pnlBody";
            pnlBody.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlBody.Size = new Size(677, 458);
            pnlBody.TabIndex = 1;
            // 
            // lblPOS
            // 
            lblPOS.AutoSize = true;
            lblPOS.Location = new Point(52, 352);
            lblPOS.Name = "lblPOS";
            lblPOS.Size = new Size(91, 15);
            lblPOS.TabIndex = 5;
            lblPOS.Text = "POS description";
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.Location = new Point(52, 200);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(126, 15);
            lblDashboard.TabIndex = 4;
            lblDashboard.Tag = "DashboardOption";
            lblDashboard.Text = "Dashboard description";
            // 
            // btnDashboard
            // 
            btnDashboard.CustomizableEdges = customizableEdges7;
            btnDashboard.DisabledState.BorderColor = Color.DarkGray;
            btnDashboard.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDashboard.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDashboard.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDashboard.Font = new Font("Segoe UI", 9F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = Resources.Icons.dashboard_64;
            btnDashboard.ImageAlign = HorizontalAlignment.Left;
            btnDashboard.ImageSize = new Size(64, 64);
            btnDashboard.Location = new Point(52, 112);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnDashboard.Size = new Size(265, 67);
            btnDashboard.TabIndex = 3;
            btnDashboard.Tag = "Dashboard";
            btnDashboard.Text = "Dashboard";
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnPOS
            // 
            btnPOS.CustomizableEdges = customizableEdges9;
            btnPOS.DisabledState.BorderColor = Color.DarkGray;
            btnPOS.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPOS.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPOS.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPOS.Font = new Font("Segoe UI", 9F);
            btnPOS.ForeColor = Color.White;
            btnPOS.Image = Resources.Icons.invoice_64;
            btnPOS.ImageAlign = HorizontalAlignment.Left;
            btnPOS.ImageSize = new Size(64, 64);
            btnPOS.Location = new Point(52, 264);
            btnPOS.Name = "btnPOS";
            btnPOS.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnPOS.Size = new Size(265, 67);
            btnPOS.TabIndex = 2;
            btnPOS.Tag = "POS";
            btnPOS.Text = "Point Of Sale";
            btnPOS.Click += btnPOS_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Controls.Add(lblWelcomeUser);
            pnlHeader.CustomizableEdges = customizableEdges13;
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.ShadowDecoration.CustomizableEdges = customizableEdges14;
            pnlHeader.Size = new Size(677, 73);
            pnlHeader.TabIndex = 0;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Poppins Medium", 12F, FontStyle.Bold);
            lblRole.Location = new Point(30, 38);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(50, 28);
            lblRole.TabIndex = 15;
            lblRole.Text = "Role";
            // 
            // lblWelcomeUser
            // 
            lblWelcomeUser.AutoSize = true;
            lblWelcomeUser.Font = new Font("Poppins Medium", 12F, FontStyle.Bold);
            lblWelcomeUser.Location = new Point(30, 10);
            lblWelcomeUser.Name = "lblWelcomeUser";
            lblWelcomeUser.Size = new Size(148, 28);
            lblWelcomeUser.TabIndex = 14;
            lblWelcomeUser.Text = "Welcome User1";
            // 
            // frmLauncher
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnLogout;
            ClientSize = new Size(683, 618);
            Controls.Add(tblLauncher);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLauncher";
            StartPosition = FormStartPosition.CenterScreen;
            Tag = "";
            tblLauncher.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblLauncher;
        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Panel pnlBody;
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Label lblRole;
        private Label lblWelcomeUser;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2Button btnExit;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2Button btnPOS;
        private Label lblPOS;
        private Label lblDashboard;
    }
}