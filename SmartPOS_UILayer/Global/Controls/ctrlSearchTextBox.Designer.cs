namespace SmartPOS_UILayer.Global.Controls
{
    partial class ctrlSearchTextBox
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
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            pbClear = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            ((System.ComponentModel.ISupportInitialize)pbClear).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Transparent;
            txtSearch.BorderColor = Color.Transparent;
            txtSearch.BorderRadius = 20;
            txtSearch.CustomizableEdges = customizableEdges1;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(0, 0);
            txtSearch.MaxLength = 50;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearch.Size = new Size(316, 38);
            txtSearch.TabIndex = 28;
            txtSearch.TextOffset = new Point(1, 1);
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pbClear
            // 
            pbClear.BackColor = Color.Transparent;
            pbClear.Dock = DockStyle.Right;
            pbClear.FillColor = Color.Transparent;
            pbClear.Image = Resources.Icons.clear;
            pbClear.ImageRotate = 0F;
            pbClear.Location = new Point(273, 0);
            pbClear.Name = "pbClear";
            pbClear.Padding = new Padding(5);
            pbClear.ShadowDecoration.CustomizableEdges = customizableEdges3;
            pbClear.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            pbClear.Size = new Size(43, 38);
            pbClear.SizeMode = PictureBoxSizeMode.CenterImage;
            pbClear.TabIndex = 35;
            pbClear.TabStop = false;
            pbClear.UseTransparentBackground = true;
            pbClear.Click += pbClear_Click;
            // 
            // ctrlSearchTextBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(pbClear);
            Controls.Add(txtSearch);
            Name = "ctrlSearchTextBox";
            Size = new Size(316, 38);
            ((System.ComponentModel.ISupportInitialize)pbClear).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbClear;
    }
}
