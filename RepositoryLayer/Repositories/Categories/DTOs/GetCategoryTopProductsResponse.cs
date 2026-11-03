using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class GetCategoryTopProductsResponse
    {
        public string CategoryName { get; set; }
        public int TotalCount { get; set; }
        public enRecordStatus Status { get; set; } 
        public List<CategoryTopProductResponse> TopProducts { get; set; }
    }
}
