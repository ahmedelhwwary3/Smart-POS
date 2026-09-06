using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Enums;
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
using strHP = SmartPOS_UILayer.Global.Helpers.StringHelper;
using SmartPOS_UILayer.Global.Helpers;
using ServiceLayer.Invoices;

namespace SmartPOS_UILayer.POS
{
    public partial class frmPOS : frmBase
    {
        private readonly IInvoiceService _invoiceService;
        ctrlSmartSidebarButton _lastClickedCategoryButton;
        public event EventHandler OnBackRequested;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        private readonly ICategoryService _categoryService;
        private readonly IProductVariantService _variantService;
        private readonly IUserQuickAccesVariantService _userQuickAccessItemService;
        private List<QuickAccessProductVariantsResponse> _quickAccessVariants;
        private List<Tuple<string, string>> _productVariantNames = new List<Tuple<string, string>>();
        public frmPOS(
            frmLogin frmLogin = null, frmLauncher frmLauncher = null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _frmLauncher = frmLauncher;
            FormClosed += btnClose_Click;

            _categoryService = ServiceProvider.GetRequiredService<ICategoryService>();
            _variantService = ServiceProvider.GetRequiredService<IProductVariantService>();
            _userQuickAccessItemService = ServiceProvider.GetRequiredService<IUserQuickAccesVariantService>();
            _invoiceService = ServiceProvider.GetRequiredService<IInvoiceService>();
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
            FillPaymentMethodsInComboBox();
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

        private void FillPaymentMethodsInComboBox()
        {
            cbPaymentMethod.Items.Clear();
            cbPaymentMethod.Items.Add(new { Value = enPaymentMethod.Cash, Text = strHP.GetSeperatedString(enPaymentMethod.Cash.ToString()) });
            cbPaymentMethod.Items.Add(new { Value = enPaymentMethod.Card, Text = strHP.GetSeperatedString(enPaymentMethod.Card.ToString()) });
            cbPaymentMethod.Items.Add(new { Value = enPaymentMethod.Wallet, Text = strHP.GetSeperatedString(enPaymentMethod.Wallet.ToString()) });
            cbPaymentMethod.Items.Add(new { Value = enPaymentMethod.BankTransfer, Text = strHP.GetSeperatedString(enPaymentMethod.BankTransfer.ToString()) });
            cbPaymentMethod.SelectedIndex = cbPaymentMethod.FindString(strHP.GetSeperatedString(enPaymentMethod.Cash.ToString()));
        }

        protected override void CustomizeFormControls()
        {
            SetGuna2PanelsToDafaultBorder();  
            int borderThickness = Preferences.Theme.Current.BorderThickness;
            pnlCustomer.CustomBorderColor = Preferences.Theme.Current.BorderColor;
            pnlInvoicePrices.CustomBorderColor = Preferences.Theme.Current.BorderColor;
            pnlCustomer.CustomBorderThickness = new Padding(0, borderThickness, 0, borderThickness);
            pnlInvoicePrices.CustomBorderThickness = new Padding(0, borderThickness, 0, borderThickness);
            btnNextInvoice.Image = Resources.Icons.next32;
            btnPrevInvoice.Image = Resources.Icons.prev32;
            flwInvoiceVariantLines.BackColor = pnlInvoicePaging.FillColor;
            lblTotalPriceValue.ForeColor = Preferences.Theme.Current.SuccessColor;
            lblTotalPriceText.ForeColor = Preferences.Theme.Current.SuccessColor;
            pnlFooter.CustomBorderThickness = new Padding(0,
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

            var request = new GetProductVariantRequest
            {
                CategoryName = btn.Tag.ToString(),
                UserId = Session.User.Id
            };
            var variants = await _variantService
                .GetProductVariantsByCategoryNameAsync(request);
            FillVariantsInFlowLayoutPanelCards(variants);
        }

        private ctrlSmartSidebarButton CreateCategoryNavigation(string name)
        {
            var btn = new ctrlSmartSidebarButton();
            btn.Tag = name;
            btn.Click += ShowClickedCategoryVariants;
            btn.Click+=(sender,e) =>
            { 
                _lastClickedCategoryButton = btn;
            };
            btn.BackColor = Color.Transparent;
            btn.Font = new Font("Segoe UI", 9F);
            btn.Name = $"{name}";
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Size = new Size(224, 42);

            return btn;
        }

        private void FillVariantsInFlowLayoutPanelCards
            (List<ProductVariantResponse> variants)
        {
            flwProductCards.Controls.Clear();
            foreach (var variant in variants)
            {
                var card = new ctrlProductVariantCard()
                {
                    VariantId = variant.VariantId,
                    ProductName = variant.ProductName,
                    ProductVariantName = variant.VariantName,
                    VariantQuantity = variant.VariantQuantity,
                    VariantPrice = variant.Price 
                };
                card.QuickAccessChanged += RefreshProductVariants;
                card.OnCardClicked += AddProductVariantToInvoice;
                card.IsQuickAccessVariant = variant.IsUserQuickAccessVariant; 
                flwProductCards.Controls.Add(card); 
            }
        }

        private async void RefreshProductVariants(object sender, EventArgs e)
        {
            _quickAccessVariants = await _userQuickAccessItemService
              .GetQuickAccessVariantsByUserIdAsync(Session.User.Id);
            _lastClickedCategoryButton.PerformClick();
        }

        private void FillVariantsInFlowLayoutPanelCards
            (List<QuickAccessProductVariantsResponse> variants)
        {
            flwProductCards.Controls.Clear();
            foreach (var variant in variants)
            {
                var card = new ctrlProductVariantCard()
                {
                    VariantId = variant.VariantId,
                    ProductName = variant.ProductName,
                    ProductVariantName = variant.VariantName,
                    VariantQuantity = variant.VariantQuantity,
                    VariantPrice = variant.Price,
                    IsQuickAccessVariant=true
                };
                card.IsQuickAccessVariant =  true;
                card.QuickAccessChanged += RefreshProductVariants;
                card.OnCardClicked += AddProductVariantToInvoice;
                flwProductCards.Controls.Add(card);
            }
        }

        private void AddProductVariantToInvoice(object sender, EventArgs e)
        {
            var card = sender as ctrlProductVariantCard;
            var variantIdentifier = Tuple.Create(card.ProductName, card.ProductVariantName);
            if (_productVariantNames.Contains(variantIdentifier))
                return;

            var line = new ctrlInvoiceVariantLine()
            {
                ProductVariantName = card.ProductVariantName,
                ProductName = card.ProductName,
                ProductVariantMaxQuantity = card.VariantQuantity,
                UnitPrice = card.VariantPrice,
                Margin = new Padding(15, 0, 15, 0),
                ProductVariantId = card.VariantId 
            };

            flwInvoiceVariantLines.Controls.Add(line);
            _productVariantNames.Add(variantIdentifier);
        }

        protected override void SetLanguageKeys()
        {
            btnClose.Tag = LanguageKeys.Close;
            lblCustomerAddress.Tag = LanguageKeys.Address;
            lblShiftOpendAtText.Tag = LanguageKeys.SessionStartedAt;
            lblCutsomerTitle.Tag = LanguageKeys.Customer;
            lblCustomerPhone.Tag = LanguageKeys.Phone;
            lblCustomerName.Tag = LanguageKeys.Name;
            lblDiscountAmount.Tag = LanguageKeys.DiscountAmount;
            lblTotalPriceText.Tag = LanguageKeys.TotalPrice;
            lblSubTotalText.Tag = LanguageKeys.SubTotal;
            lblDeliverylFee.Tag = LanguageKeys.DeliveryFee;
            btnInvoicePayment.Tag = LanguageKeys.Payment;
            btnSuspend.Tag = LanguageKeys.Suspend;
            btnCancel.Tag = LanguageKeys.Cancel;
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

        private void btnNextInvoice_Click(object sender, EventArgs e)
        {

        }

        private void btnPrevInvoice_Click(object sender, EventArgs e)
        {

        }

        private async void btnInvoicePayment_Click(object sender, EventArgs e)
        {
            var request = new AddInvoiceRequest
            {
                CustomerAddressSnapshot = txtCustomerAddress.Text.Trim(),
                CustomerNameSnapshot = txtCustomerName.Text.Trim(),
                CustomerPhoneSnapshot = txtCustomerPhone.Text.Trim(),

                SessionId=Session.Cash.SessionId,
                UserId=Session.User.Id,

                PaymentMethod = (enPaymentMethod)cbPaymentMethod.SelectedValue,
                DiscountAmount = nudDiscount.Value,
                DeliveryFee = nudDeliveryFee.Value 
            }; 

            foreach(var item in flwInvoiceVariantLines.Controls)
            {
                if (item is not ctrlInvoiceVariantLine line)
                    throw new InvalidCastException();

                request.InvoiceItems.Add(new AddInvoiceItemRequest
                {
                    VariantId = line.ProductVariantId,
                    Quantity = line.ProductVariantQuantity,
                    ProductNameSnapshot=line.ProductName,
                    VariantNameSnapshot= line.ProductVariantName,
                    UnitPrice=line.UnitPrice,
                });
            }

            await _invoiceService.AddAsync(request);
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
