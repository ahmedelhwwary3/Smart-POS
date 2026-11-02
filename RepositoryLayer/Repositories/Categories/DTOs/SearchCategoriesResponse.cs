using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class SearchCategoriesResponse
    {
        public List<CategoryResponse> Categories { get; set; } = new List<CategoryResponse>();
        public int Count { get; set; }
    }
}
