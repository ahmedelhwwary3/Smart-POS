using Azure.Core;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Entities;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Customers.DTOs;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using RepositoryLayer.Repositories.InvoiceNumberCounters;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.Invoices.Enums;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.ProductVariants.DTOs; 
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using ServiceLayer.Categories;
using ServiceLayer.InvoiceNumberCounters;
using ServiceLayer.Invoices;
using ServiceLayer.ProductVariants;
using ServiceLayer.SuspendedInvoices;
using ServiceLayer.UserQuickAccessVariants;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Global.Helpers;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.POS.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SmartPOS_UILayer.POS.ctrlMemberOfGroupCounter;
using static SmartPOS_UILayer.POS.dlgSuspendedInvoices;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.Mime.MediaTypeNames;
using strHP = SmartPOS_UILayer.Global.Helpers.StringHelper;

namespace SmartPOS_UILayer.POS
{
    public partial class frmPOS : frmBase
    {
        private int _totalInvoices;
        private CancellationTokenSource? _searchCts;
        private int _variantLineIndex = -1;
        private long? _currentInvoiceId;
        private ctrlSmartSidebarButton _quickAccessNav;
        private ctrlSmartSidebarButton _lastClickedCategoryButton;
        public event EventHandler OnBackRequested;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        private readonly ICategoryService _categoryService;
        private readonly IProductVariantService _variantService;
        private readonly IUserQuickAccesVariantService _userQuickAccessItemService;
        private readonly IInvoiceService _invoiceService;
        private readonly ISuspendedInvoiceService _suspendedInvoiceService;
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
            _suspendedInvoiceService = ServiceProvider.GetRequiredService<ISuspendedInvoiceService>();
            txtSearch.OnTextChanged += Search;
        }



        protected override async void OnLoad(EventArgs e)
        {
            SetLanguageKeys();
            await FillCategoriesInFlowLayoutPanel();
            _quickAccessVariants = await _userQuickAccessItemService
                .GetQuickAccessVariantsByUserIdAsync(Session.User.Id);
            var page = flwCategories.Controls[0];
            if (page is not ctrlSmartSidebarButton quickAccessNav)
                throw new InvalidCastException();
            _quickAccessNav = quickAccessNav;
            base.OnLoad(e);
            SetFormValues();
            await RefreshSuspendedInvoiceCount();
            await DisplayCurrentInvoice(true);
            _quickAccessNav.PerformClick();

        }

        private async void Search(object sender, EventArgs e)
        {
            _searchCts?.Cancel();
            _searchCts?.Dispose();

            _searchCts = new CancellationTokenSource();
            var token = _searchCts.Token;

            string search = txtSearch.Text.Trim();

            //1. None
            if (string.IsNullOrEmpty(search))
            {
                var navQuickAccess = flwCategories.Controls[0] as ctrlSmartSidebarButton;

                if (navQuickAccess == null)
                    throw new Exception("navQuickAccess is not found");

                navQuickAccess.PerformClick();
                return;
            }

            //2. Barcode
            var request = new SearchProductVariantRequest
            {
                Search = search,
                UserId = Session.User.Id
            };
            var variant = await _variantService.GetByBarcodeAsync(request);
            if (variant != null)
            {
                await AddProductVariantToInvoice(variant);
                return;
            }

            try
            {
                // Debounce: wait until the user stops typing
                await Task.Delay(800, token);

                if (token.IsCancellationRequested)
                    return;

                //3. Manual search 
                var variants = await _variantService.SearchByNameAsync(request);

                if (token.IsCancellationRequested)
                    return;

                FillVariantCardsInFlowLayoutPanel(variants);
            }
            catch (OperationCanceledException)
            {
                // Normal behavior:
                // The user typed another character before the 300ms elapsed.
            }
        }

        private async Task RefreshSuspendedInvoiceCount()
        {
            int suspendedInvoices = await _suspendedInvoiceService
                .GetCountByCashSessionIdAsync(Session.Cash.SessionId);
            btnSuspendedInvoices.Text = $"{LanguageApplier.Get(LanguageKeys.SuspendendInvoices)} ({suspendedInvoices})";
        }

        private async Task DisplayCurrentInvoice(bool archived, long? Id = null)
        {
            if (Id.HasValue)
            {
                _currentInvoiceId = Id;
            }

            var invoiceRequest = new GetSessionInvoiceRequest
            {
                InvoiceId = Id,
                SessionId = Session.Cash.SessionId,
                Status = enSessionInvoiceStatus.Last
            };
            var currentInvoice = await _invoiceService.GetSessionInvoiceAsync(invoiceRequest);
            if (currentInvoice == null)
            {
                ArchiveInvoice();
                return;
            }

            _currentInvoiceId = currentInvoice.InvoiceId;
            FillInvoiceDataInPanels(currentInvoice, archived);
            await RefreshInvoiceCounts(currentInvoice.InvoiceId);
        }

        /// <summary>
        /// Null means Last invoice
        /// </summary>
        /// <param name="invoiceId"></param>
        /// <returns></returns>
        private async Task RefreshInvoiceCounts(long? invoiceId = null)
        {
            var countRequest = new GetInvoiceNumberCountRequest
            {
                InvoiceId = invoiceId,
                SessionId = Session.Cash.SessionId
            };

            var counts = await _invoiceService.GetCountAsync(countRequest);
            _totalInvoices = counts.Total;
            ctrlMemberOfGrouplCounter.MemberNumber = counts.Current;
            ctrlMemberOfGrouplCounter.GroupNumber = counts.Total; 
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
            foreach (var pay in Enum.GetValues<enPaymentMethod>())
            {
                cbPaymentMethod.Items.Add(strHP.GetSeperatedString(pay.ToString()));
            }
            cbPaymentMethod.SelectedItem = cbPaymentMethod.Items[0];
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

            btnInvoicePayment.Enabled = false;
            btnReset.Enabled = false;
            btnSuspend.Enabled = false;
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

            var request = new GetProductVariantByCategoryNameRequest
            {
                CategoryName = btn.Tag.ToString(),
                UserId = Session.User.Id
            };
            var variants = await _variantService
                .GetVariantsByCategoryNameAsync(request);
            FillVariantCardsInFlowLayoutPanel(variants);
        }

        private ctrlSmartSidebarButton CreateCategoryNavigation(string name)
        {
            var btn = new ctrlSmartSidebarButton();
            btn.Tag = name;
            btn.Click += ShowClickedCategoryVariants;
            btn.Click += (sender, e) =>
            {
                _lastClickedCategoryButton = btn;
            };
            btn.BackColor = Color.Transparent;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F);
            btn.Name = $"{name}";
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Size = new Size(224, 42);

            return btn;
        }

        private void FillVariantCardsInFlowLayoutPanel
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
                    VariantStockQuantity = variant.VariantStockQuantity,
                    VariantPrice = variant.Price,
                };
                SubscribeToVariantCardEvents(card);
                card.IsQuickAccessVariant = variant.IsUserQuickAccessVariant;
                card.CheckStockAvailability();
                flwProductCards.Controls.Add(card);
            }
        }

        private void FillVariantsInFlowLayoutPanelLines
            (List<AddInvoiceItemRequest> variants, bool archived)
        {
            flwProductCards.Controls.Clear();
            foreach (var v in variants)
            {
                var line = new ctrlInvoiceVariantLine()
                {
                    ProductVariantId = v.VariantId,
                    ProductName = v.ProductNameSnapshot,
                    ProductVariantName = v.VariantNameSnapshot,
                    UnitPrice = v.UnitPrice,
                    VariantSelectedQuantity = v.SelectedQuantity,
                };
                line.Enabled = !archived;
                flwInvoiceVariantLines.Enabled = !archived;
                flwInvoiceVariantLines.Controls.Add(line);
            }
        }

        private void SubscribeToVariantCardEvents(ctrlProductVariantCard card)
        { 
            card.OnCardSelected += AddProductVariantToInvoice;
            card.QuickAccessChanged += RefreshProductVariants;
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
                    VariantStockQuantity = variant.VariantQuantity,
                    VariantPrice = variant.Price,
                    IsQuickAccessVariant = true
                };
                card.QuickAccessChanged += RefreshProductVariants;
                card.OnCardSelected += AddProductVariantToInvoice;
                card.OnCardSelected += EnableInvoiceActionButtons;
                card.CheckStockAvailability();// must be after cardSelected event subscription 
                flwProductCards.Controls.Add(card);
            }
        }

        private void EnableInvoiceActionButtons(object sender, EventArgs e)
        {
            btnSuspend.Enabled = true;
            btnReset.Enabled = true;
            btnInvoicePayment.Enabled = true;
        }

        private async Task AddProductVariantToInvoice(ProductVariantResponse response)
        {
            if (!flwInvoiceVariantLines.Enabled)
            {
                btnReset.PerformClick();
                ArchiveInvoice(false);
            }

            _variantLineIndex++;
            btnSuspend.Enabled = true;
            var variantIdentifier = Tuple.Create(response.ProductName, response.VariantName);
            if (_productVariantNames.Contains(variantIdentifier))
                return;

            var line = new ctrlInvoiceVariantLine()
            {
                ProductVariantName = response.VariantName,
                ProductName = response.ProductName,
                VariantStockQuantity = response.VariantStockQuantity,
                UnitPrice = response.Price,
                Margin = new Padding(15, 0, 15, 0),
                ProductVariantId = response.VariantId
            };

            line.OnInvoiceVariantRemoved += (sender, e) =>
            {
                flwInvoiceVariantLines.Controls.RemoveAt(_variantLineIndex--);
                if (flwInvoiceVariantLines.Controls.Count == 0)
                    DisableInvoiceActionButtons(null, null);
            };

            btnReset.Enabled = true;
            line.OnInvoiceVariantQuantityChanged += RecalculatePrices;
            line.OnInvoiceVariantRemoved += RecalculatePrices;
            flwInvoiceVariantLines.Controls.Add(line);
            _productVariantNames.Add(variantIdentifier);
            RecalculatePrices(null, null);
            await RefreshInvoiceCounts();
        }

        private async void AddProductVariantToInvoice(object sender, EventArgs e)
        {
            if (!flwInvoiceVariantLines.Enabled)
            {
                btnReset_Click(null, null);
                ArchiveInvoice(false);
            }

            _variantLineIndex++;
            btnSuspend.Enabled = true;
            var card = sender as ctrlProductVariantCard;
            var variantIdentifier = Tuple.Create(card.ProductName, card.ProductVariantName);
            if (_productVariantNames.Contains(variantIdentifier))
                return;

            var line = ConvertVariantCardToLine(card);
            line.OnInvoiceVariantRemoved += (sender, e) =>
            {
                flwInvoiceVariantLines.Controls.RemoveAt(_variantLineIndex--);
                if (flwInvoiceVariantLines.Controls.Count == 0)
                    DisableInvoiceActionButtons(null, null);
            };

            btnReset.Enabled = true;
            line.OnInvoiceVariantQuantityChanged += RecalculatePrices;
            line.OnInvoiceVariantRemoved += RecalculatePrices;
            flwInvoiceVariantLines.Controls.Add(line);
            _productVariantNames.Add(variantIdentifier);
            RecalculatePrices(null, null);
            await RefreshInvoiceCounts();
        }

        private ctrlInvoiceVariantLine ConvertVariantCardToLine
            (ctrlProductVariantCard card)
        {
            return new ctrlInvoiceVariantLine()
            {
                ProductVariantName = card.ProductVariantName,
                ProductName = card.ProductName,
                VariantStockQuantity = card.VariantStockQuantity,
                UnitPrice = card.VariantPrice,
                VariantSelectedQuantity = card.VariantStockQuantity > 1 ? 1 : card.VariantStockQuantity,
                Margin = new Padding(15, 0, 15, 0),
                ProductVariantId = card.VariantId
            };
        }

        private void RecalculatePrices(object sender, EventArgs e)
        {
            decimal subTotal = 0;
            decimal total = 0;
            foreach (var line in flwInvoiceVariantLines.Controls)
            {
                if (line is not ctrlInvoiceVariantLine variant)
                    throw new InvalidCastException();

                subTotal += variant.UnitPrice * variant.VariantSelectedQuantity;
            }
            total = subTotal + nudDeliveryFee.Value - nudDiscount.Value;
            lblSubTotalValue.Text = subTotal.ToString("F2");
            lblTotalPriceValue.Text = total.ToString("F2");
        }

        private async void btnPayment_Click(object sender, EventArgs e)
        {
            btnSuspend.Enabled = false;
            var request = new AddInvoiceRequest
            {
                Customer = new AddOrUpdateCustomerRequest
                {
                    AddressSnapshot = txtCustomerAddress.Text.Trim(),
                    FullNameSnapshot = txtCustomerName.Text.Trim(),
                    PhoneSnapshot = txtCustomerPhone.Text.Trim(),
                },

                SessionId = Session.Cash.SessionId,
                UserId = Session.User.Id,

                PaymentMethod = (enPaymentMethod)cbPaymentMethod.SelectedIndex + 1,
                DiscountAmount = nudDiscount.Value,
                DeliveryFee = nudDeliveryFee.Value,

                InvoiceItems = ConvertVariantLinesToInvoiceItems()
            };

            bool succeeded = await _invoiceService.AddAsync(request);
            if (!succeeded)
                return;

            SystemSounds.Asterisk.Play();
            await RefreshInvoiceCounts();
            RefreshProductVariants(null, null);
            ArchiveInvoice();
            _currentInvoiceId = null;
        }

        private List<AddInvoiceItemRequest> ConvertVariantLinesToInvoiceItems()
        {
            var items = new List<AddInvoiceItemRequest>();
            foreach (var item in flwInvoiceVariantLines.Controls)
            {
                if (item is not ctrlInvoiceVariantLine line)
                    throw new InvalidCastException();

                items.Add(new AddInvoiceItemRequest
                {
                    VariantId = line.ProductVariantId,
                    SelectedQuantity = line.VariantSelectedQuantity,
                    ProductNameSnapshot = line.ProductName,
                    VariantNameSnapshot = line.ProductVariantName,
                    UnitPrice = line.UnitPrice,
                });
            }
            return items;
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
            btnReset.Tag = LanguageKeys.Reset;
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


        private async void btnPrevInvoice_Click(object sender, EventArgs e)
        {
            await MoveInvoice(false);
        }

        private async void btnNextInvoice_Click(object sender, EventArgs e)
        {
            //1.cureent is new invoice
            if (flwInvoiceVariantLines.Enabled)
                return;

            //2.current is old invoice 
            await MoveInvoice(true);
        }

        private async Task MoveInvoice(bool toNext)
        {
            var request = new GetSessionInvoiceRequest
            {
                SessionId = Session.Cash.SessionId,
                InvoiceId = _currentInvoiceId,
                Status = flwInvoiceVariantLines.Enabled ? enSessionInvoiceStatus.Last :
                toNext ? enSessionInvoiceStatus.Next : enSessionInvoiceStatus.Previous
            };

            var movedToInvoice = await _invoiceService.GetSessionInvoiceAsync(request);
            if (movedToInvoice == null)
                return;

            ClearInvoiceFullData();
            FillInvoiceDataInPanels(movedToInvoice, true);
            if (movedToInvoice.InvoiceId == _currentInvoiceId ||
                request.Status == enSessionInvoiceStatus.Previous)
            {
                ArchiveInvoice();
            }

            _currentInvoiceId = movedToInvoice.InvoiceId;
            await RefreshInvoiceCounts(movedToInvoice.InvoiceId);
        }

        private void FillInvoiceDataInPanels(GetSessionInvoiceResponse invoice, bool archived)
        {
            if (invoice == null)
                return;

            ctrlMemberOfGrouplCounter.MemberNumber = invoice.InvoiceNumber;

            nudDeliveryFee.Value = invoice.DeliveryFee ?? 0;
            nudDiscount.Value = invoice.DiscountAmount ?? 0;

            txtCustomerAddress.Text = invoice.Customer?.AddressSnapshot;
            txtCustomerName.Text = invoice.Customer?.FullNameSnapshot;
            txtCustomerPhone.Text = invoice.Customer?.PhoneSnapshot;

            cbPaymentMethod.SelectedIndex = ((byte?)invoice?.PaymentMethod - 1) ?? 0;

            lblTotalPriceValue.Text = invoice.Total.ToString("F2");
            lblSubTotalValue.Text = invoice.SubTotal.ToString("F2"); 

            FillVariantsInFlowLayoutPanelLines(invoice.InvoiceItems, archived);
            _currentInvoiceId = invoice.InvoiceId;
            if (_currentInvoiceId == null) // suspended invoice
                ArchiveInvoice(archived); // enable to complete
        }

        private void ArchiveInvoice(bool archived = true)
        {
            if (archived)
            {
                DisableInvoiceActionButtons(null, null);
            }
            else
            {
                EnableInvoiceActionButtons(null, null);
            }
            pnlCustomer.Enabled = !archived;
            pnlInvoicePrices.Enabled = !archived;
            pnlInvoiceTotalPrice.Enabled = !archived;
            pnlPaymentMethod.Enabled = !archived;
            flwInvoiceVariantLines.Enabled = !archived;
            foreach (Control line in flwInvoiceVariantLines.Controls)
            {
                line.Enabled = !archived;
            }
            btnSuspend.Enabled = !archived;
            btnInvoicePayment.Enabled = !archived;
        }

        private void DisableInvoiceActionButtons(object sender, EventArgs e)
        {
            btnSuspend.Enabled = false;
            btnInvoicePayment.Enabled = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearInvoiceFullData();
            DisableInvoiceActionButtons(null, null);
            _currentInvoiceId = null;
        }

        private async void btnSuspend_Click(object sender, EventArgs e)
        {
            DisableInvoiceActionButtons(null, null);
            await SuspendInvoiceData();
            ClearInvoiceFullData();
            await DisplayCurrentInvoice(true);
            await RefreshSuspendedInvoiceCount();
            _quickAccessNav.PerformClick();
            SystemSounds.Beep.Play();
            _currentInvoiceId = null;
        }

        private async Task SuspendInvoiceData()
        {
            var request = new AddSuspendedInvoiceRequest
            {
                DiscountAmount = nudDiscount.Value,
                DeliveryFee = nudDiscount.Value,

                SessionId = Session.Cash.SessionId,
                UserId = Session.User.Id,

                Customer = new AddOrUpdateCustomerRequest
                {
                    AddressSnapshot = txtCustomerAddress.Text.Trim(),
                    FullNameSnapshot = txtCustomerName.Text.Trim(),
                    PhoneSnapshot = txtCustomerPhone.Text.Trim()
                },

                SuspendedInvoiceItems = ConvertVariantLinesToInvoiceItems()
            };

            await _suspendedInvoiceService.AddAsync(request);
        }

        private void ClearInvoiceFullData()
        {
            flwInvoiceVariantLines.Controls.Clear();
            _variantLineIndex = -1;
            lblTotalPriceValue.Text = "0.00";
            lblSubTotalValue.Text = "0.00";
            ClearCustomerData();
            nudDiscount.Value = 0;
            nudDeliveryFee.Value = 0;
            cbPaymentMethod.SelectedIndex = (int)enPaymentMethod.Cash - 1;
        }

        private void ClearCustomerData()
        {
            txtCustomerAddress.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtCustomerPhone.Text = string.Empty;
        }

        private void btnSuspendedInvoices_Click(object sender, EventArgs e)
        {
            dlgSuspendedInvoices dlg = new dlgSuspendedInvoices();
            dlg.OnSuspendedInvoiceSelectedForComplete += CompleteSuspendedInvoice;
            dlg.ShowDialog();
        }

        private async void CompleteSuspendedInvoice(object sender, OnSuspendedInvoiceSelectedEventArgs e)
        {
            ClearInvoiceFullData();
            FillInvoiceDataInPanels(e.SelectedInvoice, false);
            await RefreshInvoiceCounts(_currentInvoiceId);
            ArchiveInvoice(false);
            _quickAccessNav.PerformClick();
        }
         

        private async void ctrlMemberOfGroupCounter_OnMemberNumberChanged(object sender, MemberNumberChangedEventArgs e)
        {  
            var request = new GetSessionInvoiceByNumberRequest
            {
                SessionId = Session.Cash.SessionId,
                InvoiceNumber = e.MemberNumber
            };

            var movedToInvoice = await _invoiceService.GetSessionInvoiceByNumberAsync(request);
            if (movedToInvoice == null)
                return;

            ClearInvoiceFullData();
            FillInvoiceDataInPanels(movedToInvoice, true); 

            _currentInvoiceId = movedToInvoice.InvoiceId;
            await RefreshInvoiceCounts(movedToInvoice.InvoiceId);
        }
    }
}
