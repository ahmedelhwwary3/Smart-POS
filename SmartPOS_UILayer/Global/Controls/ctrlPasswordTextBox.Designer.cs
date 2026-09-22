namespace SmartPOS_UILayer.Controls
{
    partial class ctrlPasswordTextBox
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            pbVisibility = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            ((System.ComponentModel.ISupportInitialize)pbVisibility).BeginInit();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.Transparent;
            txtPassword.BorderRadius = 12;
            txtPassword.CustomizableEdges = customizableEdges4;
            txtPassword.DefaultText = "";
            txtPassword.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtPassword.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtPassword.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtPassword.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPassword.Font = new Font("Segoe UI", 9F);
            txtPassword.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPassword.Location = new Point(0, 0);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "";
            txtPassword.SelectedText = "";
            txtPassword.ShadowDecoration.CustomizableEdges = customizableEdges5;
            txtPassword.Size = new Size(378, 54);
            txtPassword.TabIndex = 27;
            // 
            // pbVisibility
            // 
            pbVisibility.BackColor = Color.Transparent;
            pbVisibility.Dock = DockStyle.Right;
            pbVisibility.FillColor = Color.Transparent;
            pbVisibility.Image = Resources.Icons.eye_hide;
            pbVisibility.ImageRotate = 0F;
            pbVisibility.Location = new Point(332, 0);
            pbVisibility.Name = "pbVisibility";
            pbVisibility.Padding = new Padding(5);
            pbVisibility.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pbVisibility.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            pbVisibility.Size = new Size(46, 54);
            pbVisibility.SizeMode = PictureBoxSizeMode.CenterImage;
            pbVisibility.TabIndex = 34;
            pbVisibility.TabStop = false;
            pbVisibility.UseTransparentBackground = true;
            pbVisibility.Click += pbIcon_Click;
            // 
            // ctrlPasswordTextBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(pbVisibility);
            Controls.Add(txtPassword);
            Name = "ctrlPasswordTextBox";
            Size = new Size(378, 54);
            ((System.ComponentModel.ISupportInitialize)pbVisibility).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbVisibility;
    }
}
