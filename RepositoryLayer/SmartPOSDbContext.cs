using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;

namespace RepositoryLayer;

public partial class SmartPOSDbContext : DbContext
{
    public SmartPOSDbContext()
    {
    }

    public SmartPOSDbContext(DbContextOptions<SmartPOSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    
    public virtual DbSet<BusinessSettings> BusinessSettings { get; set; }

    public virtual DbSet<CashSession> CashSessions { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<InventorySession> InventorySessions { get; set; }

    public virtual DbSet<InventorySessionItem> InventorySessionItems { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceItem> InvoiceItems { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductVariant> ProductVariants { get; set; }  

    public virtual DbSet<UserQuickAccessVariant>UserQuickAccessVariants { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPreferences> UserPreferences { get; set; }

    public virtual DbSet<ReturnedInvoice> ReturnedInvoices { get; set; }

    public virtual DbSet<ReturnedInvoiceItem> ReturnedInvoiceItems { get; set; }

    public virtual DbSet<InvoiceNumberCounter> InvoiceNumberCounters { get; set; }

    public virtual DbSet<SuspendedInvoice> SuspendedInvoices { get; set; }

    public virtual DbSet<SuspendedInvoiceItem> SuspendedInvoiceItems { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartPOSDbContext).Assembly);
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
