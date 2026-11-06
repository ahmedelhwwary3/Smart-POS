using Azure;
using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Categories.DTOs;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using ServiceLayer.Categories;
using ServiceLayer.Invoices;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Categories
{
    public partial class navCategories : navBaseDashboard
    {
        private ICategoryService _cagegoryService; 
        private bool _isLoadingCategories = true;
        public navCategories()
        {
            if (ServiceProvider == null)
                return;

            _cagegoryService = ServiceProvider.GetRequiredService<ICategoryService>();
            InitializeComponent();
        }

        protected override async void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;
            _isLoadingCategories = true; 
            base.OnLoad(e);
            SetLanguageKeys();
            SetDefaultFormValues();
            Preferences.ApplyAllFromCurrent(this);
            FillStatusesInComboBox();
            FillModifyChooicesInContextMenueStripe();
            await RefreshCategoriesAsync();
        }

        private void SetDefaultFormValues()
        {
            string emptyText = LanguageApplier.Get(LanguageKeys.NotAvailable);
            lblCategoryNameText.Text = emptyText;
            lblTotalProductsCount.Text = emptyText;
            lblCategoryStatusText.Text = emptyText;
            dgvCategoryTopProducts.DataSource = null;
        }

        private void FillModifyChooicesInContextMenueStripe()
        {
            cmsModifyCategory.Items.Clear();

            var editItem = new ToolStripMenuItem(LanguageApplier.Get(LanguageKeys.Edit));
            editItem.Click += EditCategory_Click;
            cmsModifyCategory.Items.Add(editItem);

            var addItem = new ToolStripMenuItem(LanguageApplier.Get(LanguageKeys.Add));
            addItem.Click += AddCategory_Click;
            cmsModifyCategory.Items.Add(addItem);

            var activateItem = new ToolStripMenuItem(LanguageApplier.Get(LanguageKeys.Activate));
            activateItem.Click += ActivateCategory_Click;
            cmsModifyCategory.Items.Add(activateItem);

            var deactivateItem = new ToolStripMenuItem(LanguageApplier.Get(LanguageKeys.Deactivate));
            deactivateItem.Click += DeactivateCategory_Click;
            cmsModifyCategory.Items.Add(deactivateItem);

            var deleteItem = new ToolStripMenuItem(LanguageApplier.Get(LanguageKeys.Delete));
            deleteItem.Click += DeleteCategory_Click;
            cmsModifyCategory.Items.Add(deleteItem);
        }

        private void cmsModifyCategory_Opening(object sender, CancelEventArgs e)
        {
            var currentStatus = (enRecordStatus)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Status)].Value;
            var items = cmsModifyCategory.Items;

            items.Cast<ToolStripMenuItem>()
                .FirstOrDefault(x => x.Text == LanguageApplier.Get(LanguageKeys.Activate))!
                .Visible = currentStatus == enRecordStatus.Inactive;

            items.Cast<ToolStripMenuItem>()
                .FirstOrDefault(x => x.Text == LanguageApplier.Get(LanguageKeys.Deactivate))!
                .Visible = currentStatus == enRecordStatus.Active;

            items.Cast<ToolStripMenuItem>()
                .FirstOrDefault(x => x.Text == LanguageApplier.Get(LanguageKeys.Delete))!
                .Visible = currentStatus != enRecordStatus.Deleted;
        }

        private void EditCategory_Click(object sender, EventArgs e)
        {
            dlgAddEditCategory dlg = new dlgAddEditCategory();
            dlg.ShowDialog();
        }

        private void AddCategory_Click(object sender, EventArgs e)
        {
            btnAdd.PerformClick();
        }

        private async void ActivateCategory_Click(object sender, EventArgs e)
        {
            await ChangeActivationStatusAsync();
        }

        private async void DeactivateCategory_Click(object sender, EventArgs e)
        {
            await ChangeActivationStatusAsync();
        }

        private async Task ChangeActivationStatusAsync()
        {
            var mboxResult = MessageBox.Show(
                     LanguageApplier.Get(LanguageKeys.AreYouSureChangeCategoryStatusText), 
                     LanguageApplier.Get(LanguageKeys.AreYouSureChangeCategoryStatysTitle),
                     MessageBoxButtons.OKCancel,
                     MessageBoxIcon.Question);

            if (mboxResult == DialogResult.Cancel)
                return;
             
            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            bool success = await _cagegoryService
                .ChangeActivationStatusByIdAsync(Id);
            if (!success)
            {
                MessageBox.Show(
                   LanguageApplier.Get(LanguageKeys.CategoryActivationStatusChangeFailedText),
                   LanguageApplier.Get(LanguageKeys.Error),
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error); 
                SystemSounds.Exclamation.Play();
                return;
            }


            MessageBox.Show(
                   LanguageApplier.Get(LanguageKeys.CategoryActivationStatusChangedText),
                   LanguageApplier.Get(LanguageKeys.Success),
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
            SystemSounds.Beep.Play();

            _isLoadingCategories = true;
            await RefreshCategoriesAsync();

        }

        private async void DeleteCategory_Click(object sender, EventArgs e)
        {
            var mboxResult = MessageBox.Show(
                     LanguageApplier.Get(LanguageKeys.AreYouSureDeleteCategoryText),
                     LanguageApplier.Get(LanguageKeys.AreYouSureDeleteCategoryTitle),
                     MessageBoxButtons.OKCancel,
                     MessageBoxIcon.Question);

            if (mboxResult == DialogResult.Cancel)
                return;
             
            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            bool success = await _cagegoryService.DeleteByIdAsync(Id);
            if (!success)
            {
                MessageBox.Show(
                     LanguageApplier.Get(LanguageKeys.CategoryDeleteFailedText),
                     LanguageApplier.Get(LanguageKeys.Error),
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);

                SystemSounds.Exclamation.Play();
                return;
            }

            MessageBox.Show(
                  LanguageApplier.Get(LanguageKeys.CategoryDeleteSuccessText),
                  LanguageApplier.Get(LanguageKeys.Success),
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Information); 
            SystemSounds.Beep.Play(); 

            _isLoadingCategories = true;
            await RefreshCategoriesAsync();
        }

        private async Task RefreshCategoriesAsync()
        {
            var request = new SearchCategoriesRequest
            {
                Name = txtSearch.Text.Trim(),
                Status = (enRecordStatusFilter)cbStatus.SelectedIndex
            };

            var response = await _cagegoryService.SearchCategoriesAsync(request);
            RefreshCategoryCount(response.Count); 
            dgvCategories.DataSource = response.Categories;
            _isLoadingCategories = false;
            await ShowCurrentCategoryDetails();

        }

        private void RefreshCategoryCount(int count)
        {
            lblCategoriesCount.Text = $"{LanguageApplier.Get(LanguageKeys.Count)}: {count}";
        }

        private void FillStatusesInComboBox()
        {
            cbStatus.Items.Clear();
            foreach (var status in Enum.GetValues(typeof(enRecordStatusFilter)))
            {
                cbStatus.Items.Add(status);
            }
            cbStatus.SelectedIndex = 0;
        }

        protected override void SetLanguageKeys()
        {
            TitleTag = LanguageKeys.Categories;
            SubitleTag = LanguageKeys.CategoriesSubTitle;
            lblStatus.Tag = LanguageKeys.Status;
            txtSearch.PlaceHolderTag = LanguageKeys.SearchByName;

            lblCategoryNameTitle.Tag = LanguageKeys.Name;
            lblTotalProductsCount.Tag = LanguageKeys.Products;
            lblCategoryStatusTitle.Tag = LanguageKeys.Status;

            lbCategoryDetailsHeader.Tag = LanguageKeys.CategoryDetails;
        }

        private void dgvCategories_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvCategories.Columns.Count != 4)
                throw new Exception();

            dgvCategories.Columns[nameof(CategoryResponse.Id)].Visible = false;

            dgvCategories.Columns[nameof(CategoryResponse.Name)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Name);

            dgvCategories.Columns[nameof(CategoryResponse.Products)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Products);

            dgvCategories.Columns[nameof(CategoryResponse.Status)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Status);

            dgvCategories.Columns[nameof(CategoryResponse.Name)].FillWeight = 50;
            dgvCategories.Columns[nameof(CategoryResponse.Products)].FillWeight = 20;
            dgvCategories.Columns[nameof(CategoryResponse.Status)].FillWeight = 30;
        }

        private async void txtSearch_OnTextChanged(object sender, EventArgs e)
        {
            if (_isLoadingCategories)
                return;

            await RefreshCategoriesAsync();
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCategories)
                return;

            await RefreshCategoriesAsync();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dlgAddEditCategory dlg = new dlgAddEditCategory();
            dlg.ShowDialog();
        }

        private async void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingCategories)
                return;

            await ShowCurrentCategoryDetails();
        }

        private async Task ShowCurrentCategoryDetails()
        {
            var current = dgvCategories.CurrentRow;
            if (current == null )
                return;

            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            var request = new GetTopProductsRequest { CategoryId = Id };
            var details = await _cagegoryService.GetTopProductsByIdAsync(request);
            DisplaySelectedCategoryDetails(details);
            RefreshCategoryProductsCount(details.TotalCount);
        }

        private void RefreshCategoryProductsCount(int count)
        {
            lblTotalProductsCount.Text = $"{LanguageApplier.Get(LanguageKeys.Count)}: {count}";
        }

        private void DisplaySelectedCategoryDetails(GetCategoryTopProductsResponse details = null)
        {
            dgvCategoryTopProducts.DataSource = details.TopProducts;  
            lblCategoryStatusText.Text = details.Status.ToString(); 
            lblCategoryNameText.Text = details.CategoryName;
            lblTotalProductsCount.Text = details.TotalCount.ToString(); 
        }

        private void dgvCategoryTopProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        { 
            if (dgvCategoryTopProducts.Columns.Count != 7)
                throw new Exception();

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.VariantId)].Visible = false;
            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.ProductId)].Visible = false;    

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Name)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Name);

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.SellingPrice)].HeaderText =
                LanguageApplier.Get(LanguageKeys.SellingPrice); 

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Profit)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Profit);

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Quantity)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Quantity);

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Status)].HeaderText =
                LanguageApplier.Get(LanguageKeys.Status);

            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Name)].FillWeight = 65;
            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.SellingPrice)].FillWeight = 30;
            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Status)].FillWeight = 30;
            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Quantity)].FillWeight = 20;
            dgvCategoryTopProducts.Columns[nameof(CategoryTopProductResponse.Profit)].FillWeight = 30;
        }
    }
}
