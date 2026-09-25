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
    public partial class ctrlSuspendedInvoiceItem : UserControl
    {  
        private readonly IServiceProvider _serviceProvider;
        private readonly IPreferencesManager Preferences;
        public ctrlSuspendedInvoiceItem()
        {
            InitializeComponent();
            _serviceProvider = Program.ServiceProvider;
            if (_serviceProvider == null)
                return;
            Preferences = _serviceProvider.GetRequiredService<IPreferencesManager>();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Preferences.ApplyAllFromCurrent(this);
            pnlLine.FillColor = ControlPaint.Light(pnlLine.FillColor, 0.15F);
            pnlLine.BackColor = pnlLine.FillColor; 
            lblUnitPrice.BackColor = pnlLine.FillColor;
            lblProductName.BackColor = pnlLine.FillColor;
            lblProductVariantName.BackColor = pnlLine.FillColor;
            lblTotalPrice.BackColor = pnlLine.FillColor; 
            this.Margin = new Padding(5);
        }
         
          
        public string ProductVariantName
        {
            get => lblProductVariantName.Text;
            set => lblProductVariantName.Text = value;
        }

        public string ProductName
        {
            get => lblProductName.Text;
            set => lblProductName.Text = value;
        }

        public decimal UnitPrice
        {
            get => decimal.Parse(lblUnitPrice.Text);
            set => lblUnitPrice.Text = value.ToString();
        }

        public decimal TotalPrice
        {
            get => decimal.Parse(lblTotalPrice.Text);
            set => lblTotalPrice.Text = value.ToString("F2");
        }

        public decimal Quantity
        {
            get => decimal.Parse(lblQuantity.Text);
            set => lblQuantity.Text = value.ToString("F2");
        }
         
    }
}
