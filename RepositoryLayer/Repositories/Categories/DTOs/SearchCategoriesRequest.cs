using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class SearchCategoriesRequest
    {
        public string? Name { get; set; }
        public enRecordStatusFilter? Status { get; set; } 
    }
}
