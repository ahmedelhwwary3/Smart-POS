using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class GetTopProductsRequest
    {
        public int CategoryId { get; set; }
        public int TopCount { get; set; } = 20;
    }
}
