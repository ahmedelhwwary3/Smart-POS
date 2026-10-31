using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using ServiceLayer.UserQuickAccessVariants;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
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
    public partial class ctrlProductVariantCard : UserControl
    {
        public event EventHandler QuickAccessChanged;
        private bool _cardEnabled;
        private int _variantId;
        private readonly IUserQuickAccesVariantService _userQuickAccesVariantService;
        private bool _isQuickAccessVariant=false;
        protected readonly IServiceProvider ServiceProvider;
        protected readonly IPreferencesManager Preferences;
        private readonly ILanguageApplier _languageApplier;
        public event EventHandler OnCardSelected;
        public ctrlProductVariantCard()
        {
            InitializeComponent();
            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider.GetRequiredService<IPreferencesManager>();
            _userQuickAccesVariantService = ServiceProvider.GetRequiredService<IUserQuickAccesVariantService>();
            _languageApplier = ServiceProvider.GetRequiredService<ILanguageApplier>();
        }
          
        protected override void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;
             
            pnlCard.Click += (sender, e) => OnCardSelected?.Invoke(this, EventArgs.Empty);
            base.OnLoad(e);
            Preferences.ApplyThemeFromCurrent(this);
            string buttonText = _isQuickAccessVariant ? _languageApplier
                .Get(LanguageKeys.RemoveQuickAccessVariantToolTip) : 
                _languageApplier.Get(LanguageKeys.AddQuickAccessVariantToolTip);
            toolTip1.SetToolTip(btnQuickAccess, buttonText);

            pnlCard.Cursor =_cardEnabled? Cursors.Hand : Cursors.Default;
            lblPrice.BackColor = pnlCard.FillColor;
            lblProductName.BackColor = pnlCard.FillColor;
            lblQuantity.BackColor = pnlCard.FillColor;
            lblVariantName.BackColor = pnlCard.FillColor;
            lblQuantity.ForeColor = Preferences.Theme.Current.SuccessColor;
            btnQuickAccess.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            btnQuickAccess.Location = new Point(
             pnlCard.ClientSize.Width - btnQuickAccess.Width - 8, 8);
        }

        protected override void OnClick(EventArgs e)
        {
            OnCardSelected?.Invoke(this, EventArgs.Empty);
        }

        public bool CardEnabled
        {
            set
            {
                if (!value)
                {
                    this.OnCardSelected = null;
                }
                _cardEnabled= value;
                pnlCard.Cursor = _cardEnabled ? Cursors.Hand : Cursors.Default; 
                lblProductName.Enabled = _cardEnabled;
                lblVariantName.Enabled = _cardEnabled;
                lblPrice.Enabled = _cardEnabled;
                lblQuantity.Enabled = _cardEnabled;
                //btnQuickAccess.Enabled = value;
            }
            get => _cardEnabled;
        }

        private async void btnQuickAccess_Click(object sender, EventArgs e)
        { 
            if (_isQuickAccessVariant)
            {
                var request = new DeleteUserQuickAccessVariantRequest
                {
                    UserId = Session.User.Id,
                    VariantId = _variantId
                };
                await _userQuickAccesVariantService
                    .DeleteByVariantAndUserIdAsync(request); 
            }
            else
            {
                var request = new AddUserQuickAccessVariantRequest 
                {
                    UserId = Session.User.Id,
                    VariantId = _variantId
                };
                await _userQuickAccesVariantService
                    .AddAsync(request);
            }
            QuickAccessChanged?.Invoke(this, EventArgs.Empty);
           

        }

        public bool IsQuickAccessVariant
        {
            set
            {
                _isQuickAccessVariant = value ;
                btnQuickAccess.Image = _isQuickAccessVariant ?
                    Resources.Icons.bookmarkDelete32 : Resources.Icons.bookmarkAdd32;
            }
            get => _isQuickAccessVariant;
        }

        public string ProductName
        {
            set
            {
                lblProductName.Text = value;
            }
            get => lblProductName.Text;
        }
        public string ProductVariantName
        {
            set
            {
                lblVariantName.Text = value;
            }
            get => lblVariantName.Text;
        }

        public required int VariantId
        {
            set
            {
                _variantId=value;
            }
            get => _variantId;
        }

        public decimal VariantPrice
        {
            set
            {
                lblPrice.Text = value.ToString();
            }
            get => Convert.ToDecimal(lblPrice.Text);
        }

        public decimal VariantStockQuantity
        {
            set
            {
                lblQuantity.Text = value.ToString();
            }
            get => Convert.ToDecimal(lblQuantity.Text);
        }

    }
}
