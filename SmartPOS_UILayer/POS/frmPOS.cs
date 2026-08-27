using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.ProductVariants.DTOs;
using ServiceLayer.Categories;
using ServiceLayer.ProductVariants;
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
        }

        protected override async void OnLoad(EventArgs e)
        {
            SetLanguageKeys();
            await FillCategoriesInFlowLayoutPanel();
            var firstButton = flwCategories.Controls[0];
            if (firstButton is not ctrlSmartSidebarButton btn)
                throw new InvalidOperationException("Invalid ctrlSmartSidebarButton cast."); 
            btn.PerformClick();
            base.OnLoad(e);
            SetFormValues(); 
            flwCategories.Controls[0].Select();
            // Show Invocie Section & btns
        }

        private void SetFormValues()
        {
            CustomizeFormControls(); 
            btnClose.ForeColor = Preferences.Theme.Current.PrimaryText;
            flwProductCards.HorizontalScroll.Enabled = false;
            lblShiftOpendAtText.Text = Session.Cash.OpenedAt
                .ToString(GlobalFormats.DashboardDateTime);

            lblAppName.Text = GetApplicationName();
            lblVersion.Text = GetApplicationVersion();
            lblEmail.Text = GetDeveloperEmail();
            lblDevelopedBy.Text = GetDeveloperName();
            lblWhatsApp.Text = GetDeveloperWhatsApp();
            lblRole.Text = Session.User.Role.ToString();
            lblUserName.Text = Session.User.UserName; 
        }

        private void CustomizeFormControls()
        {
            pnlUserInfo.BorderRadius = 0;
            pnlUserInfo.BorderThickness = 0;
            pnlSearch.BorderRadius = 0;
            pnlSearch.BorderThickness = 0;
            pnlLogo.BorderRadius = 0;
            pnlLogo.BorderThickness = 0;
        }

        private async Task FillCategoriesInFlowLayoutPanel()
        {
            var categories = await _categoryService
                .GetAllCategoryLookUpItemsAsync();
            flwCategories.Controls.Clear();
            foreach (var category in categories)
            {
                var btn = CreateCategoryNavigation(category.Name);
                flwCategories.Controls.Add(btn);
            }
        }

        private ctrlSmartSidebarButton CreateCategoryNavigation(string name)
        {
            var btn = new ctrlSmartSidebarButton(); 
            btn.Tag = name;
            btn.Click += ShowClickedCategoryVariants;

            btn.Animated = true;
            btn.BackColor = Color.Transparent;
            btn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton; 
            btn.Font = new Font("Segoe UI", 9F);  
            btn.ImageOffset = new Point(8, 0);
            btn.ImageSize = new Size(32, 32);
            btn.Location = new Point(3, 3);
            btn.Name = $"{name}";
            btn.Padding = new Padding(12, 0, 0, 0); 
            btn.Size = new Size(224, 42); 
            btn.TextAlign = HorizontalAlignment.Left;
            btn.TextOffset = new Point(5, 0);
            btn.UseTransparentBackground = true;

            return btn;
        }

        private async void ShowClickedCategoryVariants
            (object sender, EventArgs e)
        {
            if (sender is not ctrlSmartSidebarButton btn)
                return;

            var variants = await _variantService
                .GetProductVariantsByCategoryName(btn.Tag.ToString());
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
