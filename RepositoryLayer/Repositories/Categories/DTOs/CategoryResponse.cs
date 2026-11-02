using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class CategoryResponse
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public int Products { get; set; }
        public enRecordStatus Status { get; set; }

    }
}
