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

            base.OnLoad(e);
            SetLanguageKeys();
            Preferences.ApplyAllFromCurrent(this);
            FillStatusesInComboBox();
            FillModifyChooicesInContextMenueStripe();
            //RefreshCategoriesAsync Already called by event handlers for txtSearch and cbStatus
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
            items[LanguageApplier.Get(LanguageKeys.Activate)].Visible
                = currentStatus == enRecordStatus.Inactive;
            items[LanguageApplier.Get(LanguageKeys.Deactivate)].Visible
                = currentStatus == enRecordStatus.Active;
            items[LanguageApplier.Get(LanguageKeys.Delete)].Visible
                = currentStatus != enRecordStatus.Deleted;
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
            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            bool success = await _cagegoryService
                .ChangeActivationStatusByIdAsync(Id);
            if (success)
            {
                MessageBox.Show(
                    LanguageApplier.Get(LanguageKeys.CategoryActivationStatusChangedText),
                    LanguageApplier.Get(LanguageKeys.Success),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                SystemSounds.Beep.Play();
            }
            else
            {
                MessageBox.Show(
                    LanguageApplier.Get(LanguageKeys.CategoryActivationStatusChangeFailedText),
                    LanguageApplier.Get(LanguageKeys.Error),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                SystemSounds.Exclamation.Play();
            }

            await RefreshCategoriesAsync();

        }

        private async void DeleteCategory_Click(object sender, EventArgs e)
        {
            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            bool success = await _cagegoryService.DeleteByIdAsync(Id);
            if (success)
            {
                MessageBox.Show(
                    LanguageApplier.Get(LanguageKeys.CategoryDeleteSuccessText),
                    LanguageApplier.Get(LanguageKeys.Success),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                SystemSounds.Beep.Play();
            }
            else
            {
                MessageBox.Show(
                    LanguageApplier.Get(LanguageKeys.CategoryDeleteFailedText),
                    LanguageApplier.Get(LanguageKeys.Error),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                SystemSounds.Exclamation.Play();
            }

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
            RefreshCountAsync(response.Count);
            dgvCategories.DataSource = response.Categories;
        }

        private void RefreshCountAsync(int count)
        {
            lblCategoriesCount.Text = $"{LanguageKeys.Count}: {count}";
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
            await RefreshCategoriesAsync();
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            await RefreshCategoriesAsync();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dlgAddEditCategory dlg = new dlgAddEditCategory();
            dlg.ShowDialog();
        }

        private async void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            await ShowCurrentCategoryDetails();
        }

        private async Task ShowCurrentCategoryDetails()
        {
            var current = dgvCategories.CurrentRow;
            if(current==null)
            {
                DisplayDetails();
                return;
            }

            int Id = (int)dgvCategories.CurrentRow.Cells[nameof(CategoryResponse.Id)].Value;
            var request = new GetTopProductsRequest { CategoryId = Id };
            var details = await _cagegoryService.GetTopProductsByIdAsync(request);
            DisplayDetails(details);
        }

        private void DisplayDetails(GetCategoryTopProductsResponse details=null)
        {
            if (details == null)
            {
                lblCategoryNameText.Text = string.Empty;
                lblCategoryProductCountText.Text = string.Empty;
                lblCategoryStatusText.Text = string.Empty;
                dgvCategoryTopProducts.DataSource = null;
                return;
            }

            dgvCategoryTopProducts.DataSource = details.TopProducts;
            //lblCategoryStatusText.Text =;
            //lblCategoryNameText.Text;

        }
    }
}
