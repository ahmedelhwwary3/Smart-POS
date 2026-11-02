using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories.DTOs
{
    public class CategoryTopProductResponse
    {
        public int VariantId { get; set; } 
        public int ProductId { get; set; } 
        public string Name { get; set; } = null!;  
        public decimal SellingPrice { get; set; } 
        public decimal Profit { get; set; }
        public decimal Quantity { get; set; }  

        public enRecordStatus Status { get; set; }
    }
}
