using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class AddInvoiceRequest
    {
        public int SessionId { get; set; }   
        public int UserId { get; set; }
         
        public string? CustomerNameSnapshot { get; set; } 
        public string? CustomerPhoneSnapshot { get; set; } 
        public string? CustomerAddressSnapshot { get; set; }

        public enPaymentMethod PaymentMethod { get; set; } 
        public decimal? DiscountAmount { get; set; } 
        public decimal? DeliveryFee { get; set; }
        //public decimal SubTotal { get; set; } 
        //public decimal Total { get; set; } 
        public List<AddInvoiceItemRequest> InvoiceItems { get; set; } = new List<AddInvoiceItemRequest>();
    }
}
