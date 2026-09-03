using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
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
        protected readonly IServiceProvider ServiceProvider;
        protected readonly IPreferencesManager Preferences;
        public event EventHandler OnCardClicked;
        public ctrlProductVariantCard()
        {
            InitializeComponent();
            ServiceProvider = Program.ServiceProvider;
            if (ServiceProvider == null)
                return;

            Preferences = ServiceProvider.GetRequiredService<IPreferencesManager>();
        }

        protected override void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;

            pnlCard.Click += (sender,e) => OnCardClicked?.Invoke(this, EventArgs.Empty);
            base.OnLoad(e); 
            Preferences.ApplyThemeFromCurrent(this);
            this.Cursor = Cursors.Hand;
            lblPrice.BackColor = pnlCard.FillColor;
            lblProductName.BackColor = pnlCard.FillColor;
            lblQuantity.BackColor = pnlCard.FillColor;
            lblVariantName.BackColor = pnlCard.FillColor;  
            lblQuantity.ForeColor = Preferences.Theme.Current.SuccessColor;
        }

        protected override void OnClick(EventArgs e)
        {
            OnCardClicked?.Invoke(this,EventArgs.Empty);
        }

    public string ProductName
        {
            set
            {
                lblProductName.Text= value;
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
         
        public decimal VariantPrice
        {
            set
            {
                lblPrice.Text = value.ToString();
            }
            get => Convert.ToDecimal(lblPrice.Text);
        }

        public decimal VariantQuantity
        {
            set
            {
                lblQuantity.Text = value.ToString();
            }
            get => Convert.ToDecimal(lblQuantity.Text);
        }
           
    }
}
