using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.ProductVariants.DTOs; 
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using ServiceLayer.Categories;
using ServiceLayer.ProductVariants; 
using ServiceLayer.UserQuickAccessVariants;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class frmPOS : frmBase
    {
        public event EventHandler OnBackRequested;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        private readonly ICategoryService _categoryService;
        private readonly IProductVariantService _variantService;
        private readonly IUserQuickAccesVariantService _userQuickAccessItemService;
        private List<QuickAccessProductVariantsResponse> _quickAccessVariants;
        public frmPOS(
            frmLogin frmLogin = null, frmLauncher frmLauncher = null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _frmLauncher = frmLauncher;
            FormClosed += btnClose_Click;

            _categoryService = ServiceProvider
                .GetRequiredService<ICategoryService>();
            _variantService = ServiceProvider
                .GetRequiredService<IProductVariantService>();
            _userQuickAccessItemService=ServiceProvider
                .GetRequiredService<IUserQuickAccesVariantService>();
        }

        protected override async void OnLoad(EventArgs e)
        {
            SetLanguageKeys();
            await FillCategoriesInFlowLayoutPanel();
            _quickAccessVariants = await _userQuickAccessItemService
                .GetQuickAccessVariantsByUserIdAsync(Session.User.Id);
            var page = flwCategories.Controls[0];
            if (page is not ctrlSmartSidebarButton quickAccessPage)
                throw new InvalidCastException(); 
            base.OnLoad(e);
            SetFormValues();
            quickAccessPage.PerformClick();
        }

        protected override void SetFormValues()
        {
            CustomizeFormControls();
            btnClose.ForeColor = Preferences.Theme.Current.PrimaryText;
            flwProductCards.HorizontalScroll.Enabled = false;
            lblShiftOpenedAtValue.Text = Session.Cash.OpenedAt
                .ToString(GlobalFormats.DashboardDateTime);

            lblAppName.Text = GetApplicationName();
            lblVersion.Text = GetApplicationVersion();
            lblEmail.Text = GetDeveloperEmail();
            lblDevelopedBy.Text = GetDeveloperName();
            lblWhatsApp.Text = GetDeveloperWhatsApp();
            lblRole.Text = Session.User.Role.ToString();
            lblUserName.Text = Session.User.UserName;
        }

        protected override void CustomizeFormControls()
        {
            SetGuna2PanelsToDafaultBorder();
            pnlFooter.CustomBorderThickness=new Padding(0,
                Preferences.Theme.Current.BorderThickness, 0, 0);
            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0,
                Preferences.Theme.Current.BorderThickness);
            pnlFooter.CustomBorderColor = Preferences.Theme.Current.BorderColor;
            pnlHeader.CustomBorderColor = Preferences.Theme.Current.BorderColor;
        }

        private async Task FillCategoriesInFlowLayoutPanel()
        {
            var categories = await _categoryService
                .GetAllCategoryLookUpItemsAsync();
            flwCategories.Controls.Clear();
            var firstPage = CreateCategoryNavigation(LanguageKeys.QuickAccess);
            flwCategories.Controls.Add(firstPage); 
            foreach (var category in categories)
            {
                var page = CreateCategoryNavigation(category.Name);
                flwCategories.Controls.Add(page);
            }
        }

        private ctrlSmartSidebarButton CreateCategoryNavigation(string name)
        {
            var btn = new ctrlSmartSidebarButton(); 
            btn.Tag = name;
            btn.Click += ShowClickedCategoryVariants; 
            btn.BackColor = Color.Transparent; 
            btn.Font = new Font("Segoe UI", 9F); 
            btn.Name = $"{name}";
            btn.Padding = new Padding(12, 0, 0, 0); 
            btn.Size = new Size(224, 42);  

            return btn;
        }

        private async void ShowClickedCategoryVariants
            (object sender, EventArgs e)
        {
            if (sender is not ctrlSmartSidebarButton btn)
                throw new InvalidCastException();

            if (btn.Tag == LanguageKeys.QuickAccess)
            {
                FillVariantsInFlowLayoutPanelCards(_quickAccessVariants);
                return;
            }

            var variants = await _variantService
                .GetProductVariantsByCategoryNameAsync(btn.Tag.ToString());
            FillVariantsInFlowLayoutPanelCards(variants);
        }

        private void FillVariantsInFlowLayoutPanelCards
            (List<ProductVariantResponse> variants)
        {
            flwProductCards.Controls.Clear();
            foreach (var variant in variants)
            {
                var card = new ctrlProductVariantCard();
                card.ProductName=variant.ProductName;
                card.VariantName = variant.VariantName;
                card.VariantQuantity = variant.VariantQuantity;
                card.VariantPrice = variant.Price; 
                flwProductCards.Controls.Add(card);
            }
        }

        private void FillVariantsInFlowLayoutPanelCards
            (List<QuickAccessProductVariantsResponse> variants)
        {
            flwProductCards.Controls.Clear();
            foreach (var variant in variants)
            {
                var card = new ctrlProductVariantCard();
                card.ProductName = variant.ProductName;
                card.VariantName = variant.VariantName;
                card.VariantQuantity = variant.VariantQuantity;
                card.VariantPrice = variant.Price;
                flwProductCards.Controls.Add(card);
            }
        }

        protected override void SetLanguageKeys()
        {
            btnClose.Tag = LanguageKeys.Close;
            lblShiftOpendAtText.Tag = LanguageKeys.SessionStartedAt; 
        }
          
        private void btnClose_Click(object sender, EventArgs e)
        {
            OnBackRequested?.Invoke(this, EventArgs.Empty);
            if (_frmLauncher != null)
            {
                _frmLauncher.Show();
            }
            else
            {
                Session.User = null;
                _frmLogin.Show();
            }
            this.Close();
        }
    }
}
