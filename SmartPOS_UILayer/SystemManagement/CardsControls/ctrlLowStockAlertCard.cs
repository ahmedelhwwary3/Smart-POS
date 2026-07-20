using RepositoryLayer.Repositories.Invoices.Enums;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.SystemManagement.CardControls
{
    public partial class ctrlLowStockAlertCard : UserControl
    {
        private decimal _minQuantity;
        private decimal _quantity;
        private int _variantId;
        private bool _isEmptyCard;
        public ctrlLowStockAlertCard()
        {
            InitializeComponent();
        }

        public string Product
        {
            get => lblProductName.Text;
            set
            {
                lblProductName.Text = value;
            }
        }

        public string Variant
        {
            //TRIM '(' & ')' 
            get => lblVariantName.Text.Substring(1, lblVariantName.Text.Length - 3);
            set
            { 
                lblVariantName.Text = value;
            }
        }

        public int VariantId
        {
            get => _variantId;
            set
            {
                _variantId = value;
            }
        }

        public (decimal min, decimal quantity) Quantities
        {
            get => new (_minQuantity,_quantity);
            set
            {
                _quantity = value.quantity;
                _minQuantity = value.min;

                prgQuantitiesRate.Value = (int)((_quantity /_minQuantity)*100m);
                lblQuantityOverMinimum.Text = $"{value.quantity.ToString("F0")} / {value.min.ToString("F0")}";
            }
        } 
          
        public bool EmptyCard
        {
            get => _isEmptyCard;
            set
            {
                lblNoAlerts.Visible = value;
                _isEmptyCard = value;

                lblProductName.Visible = !_isEmptyCard;
                lblProductName.Visible = !_isEmptyCard;
                lblProductName.Visible = !_isEmptyCard;
                prgQuantitiesRate.Visible = !_isEmptyCard;
                pbIcon.Visible = !_isEmptyCard;
            }
        }

        public enDashboardAlertType AlertType { get => enDashboardAlertType.LowStock; }
    }
}
