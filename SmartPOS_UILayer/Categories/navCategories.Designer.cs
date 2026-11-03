namespace SmartPOS_UILayer.Categories
{
    partial class navCategories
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            txtSearch = new SmartPOS_UILayer.Global.Controls.ctrlSearchTextBox();
            lblStatus = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            cbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            dgvCategories = new Guna.UI2.WinForms.Guna2DataGridView();
            cmsModifyCategory = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            lblCategoriesCount = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            splSections = new SplitContainer();
            lbCategoryDetailsHeader = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            dgvCategoryTopProducts = new Guna.UI2.WinForms.Guna2DataGridView();
            cmsCategoryDetails = new ContextMenuStrip(components);
            variantToolStripMenuItem = new ToolStripMenuItem();
            productToolStripMenuItem = new ToolStripMenuItem();
            lblCategoryProductCountText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCategoryProductCountTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCategoryStatusText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCategoryStatusTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCategoryNameText = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            lblCategoryNameTitle = new SmartPOS_UILayer.Global.Controls.ctrlSmartLabel();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splSections).BeginInit();
            splSections.Panel1.SuspendLayout();
            splSections.Panel2.SuspendLayout();
            splSections.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategoryTopProducts).BeginInit();
            cmsCategoryDetails.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Transparent;
            txtSearch.Location = new Point(30, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceHolderTag = "";
            txtSearch.Size = new Size(334, 38);
            txtSearch.TabIndex = 29;
            txtSearch.OnTextChanged += txtSearch_OnTextChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(-112, 61);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblStatus.TabIndex = 31;
            lblStatus.Text = "Status";
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.Transparent;
            cbStatus.CustomizableEdges = customizableEdges1;
            cbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FocusedColor = Color.FromArgb(94, 148, 255);
            cbStatus.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbStatus.Font = new Font("Segoe UI", 10F);
            cbStatus.ForeColor = Color.FromArgb(68, 88, 112);
            cbStatus.ItemHeight = 30;
            cbStatus.Location = new Point(30, 92);
            cbStatus.Name = "cbStatus";
            cbStatus.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cbStatus.Size = new Size(334, 36);
            cbStatus.TabIndex = 30;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // dgvCategories
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvCategories.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCategories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCategories.ColumnHeadersHeight = 4;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvCategories.ContextMenuStrip = cmsModifyCategory;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCategories.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCategories.GridColor = Color.FromArgb(231, 229, 255);
            dgvCategories.Location = new Point(30, 155);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.Size = new Size(712, 641);
            dgvCategories.TabIndex = 32;
            dgvCategories.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvCategories.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvCategories.ThemeStyle.HeaderStyle.Height = 4;
            dgvCategories.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvCategories.ThemeStyle.RowsStyle.Height = 25;
            dgvCategories.DataBindingComplete += dgvCategories_DataBindingComplete;
            dgvCategories.SelectionChanged += dgvCategories_SelectionChanged;
            // 
            // cmsModifyCategory
            // 
            cmsModifyCategory.Name = "cmsModifyCategory";
            cmsModifyCategory.RenderStyle.ArrowColor = Color.FromArgb(151, 143, 255);
            cmsModifyCategory.RenderStyle.BorderColor = Color.Gainsboro;
            cmsModifyCategory.RenderStyle.ColorTable = null;
            cmsModifyCategory.RenderStyle.RoundedEdges = true;
            cmsModifyCategory.RenderStyle.SelectionArrowColor = Color.White;
            cmsModifyCategory.RenderStyle.SelectionBackColor = Color.FromArgb(100, 88, 255);
            cmsModifyCategory.RenderStyle.SelectionForeColor = Color.White;
            cmsModifyCategory.RenderStyle.SeparatorColor = Color.Gainsboro;
            cmsModifyCategory.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            cmsModifyCategory.Size = new Size(61, 4);
            cmsModifyCategory.Opening += cmsModifyCategory_Opening;
            // 
            // lblCategoriesCount
            // 
            lblCategoriesCount.AutoSize = true;
            lblCategoriesCount.Location = new Point(30, 810);
            lblCategoriesCount.Name = "lblCategoriesCount";
            lblCategoriesCount.Size = new Size(61, 15);
            lblCategoriesCount.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoriesCount.TabIndex = 33;
            lblCategoriesCount.Text = "Count : 10";
            // 
            // btnAdd
            // 
            btnAdd.CustomizableEdges = customizableEdges3;
            btnAdd.DisabledState.BorderColor = Color.DarkGray;
            btnAdd.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAdd.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAdd.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAdd.FillColor = Color.Transparent;
            btnAdd.Font = new Font("Segoe UI", 9F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Image = Resources.Icons.add64;
            btnAdd.ImageSize = new Size(64, 64);
            btnAdd.Location = new Point(667, 74);
            btnAdd.Name = "btnAdd";
            btnAdd.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAdd.Size = new Size(75, 75);
            btnAdd.TabIndex = 34;
            btnAdd.Tag = "";
            btnAdd.Click += btnAdd_Click;
            // 
            // splSections
            // 
            splSections.Dock = DockStyle.Fill;
            splSections.Location = new Point(0, 110);
            splSections.Name = "splSections";
            // 
            // splSections.Panel1
            // 
            splSections.Panel1.Controls.Add(btnAdd);
            splSections.Panel1.Controls.Add(txtSearch);
            splSections.Panel1.Controls.Add(cbStatus);
            splSections.Panel1.Controls.Add(lblStatus);
            splSections.Panel1.Controls.Add(lblCategoriesCount);
            splSections.Panel1.Controls.Add(dgvCategories);
            // 
            // splSections.Panel2
            // 
            splSections.Panel2.Controls.Add(lbCategoryDetailsHeader);
            splSections.Panel2.Controls.Add(dgvCategoryTopProducts);
            splSections.Panel2.Controls.Add(lblCategoryProductCountText);
            splSections.Panel2.Controls.Add(lblCategoryProductCountTitle);
            splSections.Panel2.Controls.Add(lblCategoryStatusText);
            splSections.Panel2.Controls.Add(lblCategoryStatusTitle);
            splSections.Panel2.Controls.Add(lblCategoryNameText);
            splSections.Panel2.Controls.Add(lblCategoryNameTitle);
            splSections.Size = new Size(1720, 842);
            splSections.SplitterDistance = 843;
            splSections.TabIndex = 35;
            // 
            // lbCategoryDetailsHeader
            // 
            lbCategoryDetailsHeader.AutoSize = true;
            lbCategoryDetailsHeader.Location = new Point(59, 23);
            lbCategoryDetailsHeader.Name = "lbCategoryDetailsHeader";
            lbCategoryDetailsHeader.Size = new Size(89, 15);
            lbCategoryDetailsHeader.SmartFont = Global.Controls.Enums.enSmartLabelFont.SectionTitle;
            lbCategoryDetailsHeader.TabIndex = 34;
            lbCategoryDetailsHeader.Text = "ctrlSmartLabel1";
            // 
            // dgvCategoryTopProducts
            // 
            dataGridViewCellStyle4.BackColor = Color.White;
            dgvCategoryTopProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvCategoryTopProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvCategoryTopProducts.ColumnHeadersHeight = 4;
            dgvCategoryTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvCategoryTopProducts.ContextMenuStrip = cmsCategoryDetails;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvCategoryTopProducts.DefaultCellStyle = dataGridViewCellStyle6;
            dgvCategoryTopProducts.GridColor = Color.FromArgb(231, 229, 255);
            dgvCategoryTopProducts.Location = new Point(59, 155);
            dgvCategoryTopProducts.Name = "dgvCategoryTopProducts";
            dgvCategoryTopProducts.RowHeadersVisible = false;
            dgvCategoryTopProducts.Size = new Size(733, 641);
            dgvCategoryTopProducts.TabIndex = 33;
            dgvCategoryTopProducts.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvCategoryTopProducts.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvCategoryTopProducts.ThemeStyle.HeaderStyle.Height = 4;
            dgvCategoryTopProducts.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvCategoryTopProducts.ThemeStyle.RowsStyle.Height = 25;
            dgvCategoryTopProducts.DataBindingComplete += dgvCategoryTopProducts_DataBindingComplete;
            // 
            // cmsCategoryDetails
            // 
            cmsCategoryDetails.Items.AddRange(new ToolStripItem[] { variantToolStripMenuItem, productToolStripMenuItem });
            cmsCategoryDetails.Name = "cmsCategoryDetails";
            cmsCategoryDetails.Size = new Size(117, 48);
            // 
            // variantToolStripMenuItem
            // 
            variantToolStripMenuItem.Name = "variantToolStripMenuItem";
            variantToolStripMenuItem.Size = new Size(116, 22);
            variantToolStripMenuItem.Text = "Variant";
            // 
            // productToolStripMenuItem
            // 
            productToolStripMenuItem.Name = "productToolStripMenuItem";
            productToolStripMenuItem.Size = new Size(116, 22);
            productToolStripMenuItem.Text = "Product";
            // 
            // lblCategoryProductCountText
            // 
            lblCategoryProductCountText.AutoSize = true;
            lblCategoryProductCountText.Location = new Point(703, 126);
            lblCategoryProductCountText.Name = "lblCategoryProductCountText";
            lblCategoryProductCountText.Size = new Size(89, 15);
            lblCategoryProductCountText.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryProductCountText.TabIndex = 5;
            lblCategoryProductCountText.Text = "ctrlSmartLabel5";
            // 
            // lblCategoryProductCountTitle
            // 
            lblCategoryProductCountTitle.AutoSize = true;
            lblCategoryProductCountTitle.Location = new Point(59, 126);
            lblCategoryProductCountTitle.Name = "lblCategoryProductCountTitle";
            lblCategoryProductCountTitle.Size = new Size(89, 15);
            lblCategoryProductCountTitle.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryProductCountTitle.TabIndex = 4;
            lblCategoryProductCountTitle.Text = "ctrlSmartLabel6";
            // 
            // lblCategoryStatusText
            // 
            lblCategoryStatusText.AutoSize = true;
            lblCategoryStatusText.Location = new Point(703, 97);
            lblCategoryStatusText.Name = "lblCategoryStatusText";
            lblCategoryStatusText.Size = new Size(89, 15);
            lblCategoryStatusText.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryStatusText.TabIndex = 3;
            lblCategoryStatusText.Text = "ctrlSmartLabel3";
            // 
            // lblCategoryStatusTitle
            // 
            lblCategoryStatusTitle.AutoSize = true;
            lblCategoryStatusTitle.Location = new Point(59, 97);
            lblCategoryStatusTitle.Name = "lblCategoryStatusTitle";
            lblCategoryStatusTitle.Size = new Size(89, 15);
            lblCategoryStatusTitle.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryStatusTitle.TabIndex = 2;
            lblCategoryStatusTitle.Text = "ctrlSmartLabel4";
            // 
            // lblCategoryNameText
            // 
            lblCategoryNameText.AutoSize = true;
            lblCategoryNameText.Location = new Point(703, 68);
            lblCategoryNameText.Name = "lblCategoryNameText";
            lblCategoryNameText.Size = new Size(89, 15);
            lblCategoryNameText.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryNameText.TabIndex = 1;
            lblCategoryNameText.Text = "ctrlSmartLabel2";
            // 
            // lblCategoryNameTitle
            // 
            lblCategoryNameTitle.AutoSize = true;
            lblCategoryNameTitle.Location = new Point(59, 68);
            lblCategoryNameTitle.Name = "lblCategoryNameTitle";
            lblCategoryNameTitle.Size = new Size(89, 15);
            lblCategoryNameTitle.SmartStyle = Global.Controls.Enums.enSmartLabelStyle.Secondary;
            lblCategoryNameTitle.TabIndex = 0;
            lblCategoryNameTitle.Text = "ctrlSmartLabel1";
            // 
            // navCategories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splSections);
            Name = "navCategories";
            Size = new Size(1720, 952);
            Controls.SetChildIndex(splSections, 0);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            splSections.Panel1.ResumeLayout(false);
            splSections.Panel1.PerformLayout();
            splSections.Panel2.ResumeLayout(false);
            splSections.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splSections).EndInit();
            splSections.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategoryTopProducts).EndInit();
            cmsCategoryDetails.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Global.Controls.ctrlSearchTextBox txtSearch;
        private Global.Controls.ctrlSmartLabel lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatus;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCategories;
        private Global.Controls.ctrlSmartLabel lblCategoriesCount;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip cmsModifyCategory;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private SplitContainer splSections;
        private Global.Controls.ctrlSmartLabel lblCategoryNameText;
        private Global.Controls.ctrlSmartLabel lblCategoryNameTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCategoryTopProducts;
        private Global.Controls.ctrlSmartLabel lblCategoryStatusText;
        private Global.Controls.ctrlSmartLabel lblCategoryStatusTitle;
        private Global.Controls.ctrlSmartLabel lbCategoryDetailsHeader;
        private ContextMenuStrip cmsCategoryDetails;
        private ToolStripMenuItem variantToolStripMenuItem;
        private ToolStripMenuItem productToolStripMenuItem;
        private Global.Controls.ctrlSmartLabel lblCategoryProductCountText;
        private Global.Controls.ctrlSmartLabel lblCategoryProductCountTitle;
    }
}
