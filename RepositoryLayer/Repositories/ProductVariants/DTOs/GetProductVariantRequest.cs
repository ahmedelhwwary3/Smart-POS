using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants.DTOs
{
    public class GetProductVariantRequest
    {
        public string CategoryName { get; set; }
        public int UserId { get; set; }
    }
}
