using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.POS.Extensions
{
    public static class extProductVariantCard
    {
        public static void CheckStockAvailability(this ctrlProductVariantCard card )
        {
            card.CardEnabled = card.VariantStockQuantity > 0;  
        }
    }
}
