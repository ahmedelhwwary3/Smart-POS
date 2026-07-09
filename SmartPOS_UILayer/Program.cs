using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Authentication.DTOs;
using RepositoryLayer.BusinessSettings;
using RepositoryLayer.CashSessions;
using RepositoryLayer.Categories;
using RepositoryLayer.InventorySessionItems;
using RepositoryLayer.InventorySessions;
using RepositoryLayer.InvoiceItems;
using RepositoryLayer.Invoices;
using RepositoryLayer.People;
using RepositoryLayer.Products;
using RepositoryLayer.ProductVariants;
using RepositoryLayer.QuickAccessGroups;
using RepositoryLayer.QuickAccessItems;
using RepositoryLayer.UserPreferences;
using RepositoryLayer.Users;
using ServiceLayer.AuditLogs; 
using ServiceLayer.BusinessSettings;
using ServiceLayer.CashSessions;
using ServiceLayer.Categories;
using ServiceLayer.InventorySessionItems;
using ServiceLayer.InventorySessions;
using ServiceLayer.InvoiceItems;
using ServiceLayer.Invoices;
using ServiceLayer.People;
using ServiceLayer.Products;
using ServiceLayer.ProductVariants;
using ServiceLayer.QuickAccessGroups;
using ServiceLayer.QuickAccessItems;
using ServiceLayer.UserPreferences;
using ServiceLayer.Users;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Inventory;
using SmartPOS_UILayer.License;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.Login.Validators;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Language;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.Shift;
using SmartPOS_UILayer.SystemMangement; 
using SmartPOS_UILayer.Users;
using System.Configuration;

namespace SmartPOS_UILayer
{
    public static class Program
    {
        public static IConfiguration Configuration { get; private set; } = null!; 
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            #region Form Scope
            //using var scope = Program.Services.CreateScope();

            //var form = scope.ServiceProvider.GetRequiredService<SalesForm>();

            //form.ShowDialog(); 
            #endregion

            ConfigureAppSettings();
            ConfigureServices(); 

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(ServiceManager.ServiceProvider.GetRequiredService<frmLogin>());//DI
        }
        private static void ConfigureAppSettings()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        private static void ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddDbContext<SmartPOSDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("SmartPOSDb")));

            //Settings are setup for 1 time over the application lifetime, so we can use singleton for them
            services.AddSingleton<IPreferenceApplier, ThemeApplier>(); 
            services.AddSingleton<IPreferenceApplier, LanguageApplier>();
            services.AddSingleton<PreferenceManager>();

            services.AddSingleton<IValidator<LoginRequest>,LoginValidator>();

            services.AddSingleton<IBusinessSettingService, BusinessSettingService>();
            services.AddSingleton<ICategoryService, CategoryService>();
            services.AddSingleton<IAuditLogService, AuditLogService>();
            services.AddSingleton<ICashSessionService, CashSessionService>();
            services.AddSingleton<IInventorySessionItemService, InventorySessionItemService>();
            services.AddSingleton<IInventorySessionService, InventorySessionService>();
            services.AddSingleton<IInvoiceItemService, InvoiceItemService>();
            services.AddSingleton<IInvoiceService, InvoiceService>();
            services.AddSingleton<IPersonService, PersonService>();
            services.AddSingleton<IProductService, ProductService>();
            services.AddSingleton<IProductVariantService, ProductVariantService>();
            services.AddSingleton<IQuickAccessGroupService, QuickAccessGroupService>();
            services.AddSingleton<IQuickAccessItemService, QuickAccessItemService>();
            services.AddSingleton<IUserPreferenceService, UserPreferenceService>();
            services.AddSingleton<IUserService, UserService>(); 

            services.AddSingleton<IBusinessSettingsRepository, BusinessSettingsRepository>();
            services.AddSingleton<ICategoryRepository, CategoryRepository>();
            services.AddSingleton<IAuditLogRepository, AuditLogRepository>();
            services.AddSingleton<ICashSessionRepository, CashSessionRepository>();
            services.AddSingleton<IInventorySessionItemRepository, InventorySessionItemRepository>();
            services.AddSingleton<IInventorySessionRepository, InventorySessionRepository>();
            services.AddSingleton<IInvoiceItemRepository, InvoiceItemRepository>();
            services.AddSingleton<IInvoiceRepository, InvoiceRepository>();
            services.AddSingleton<IPersonRepository, PersonRepository>();
            services.AddSingleton<IProductRepository, ProductRepository>();
            services.AddSingleton<IProductVariantRepository, ProductVariantRepository>();
            services.AddSingleton<IQuickAccessGroupRepository, QuickAccessGroupRepository>();
            services.AddSingleton<IQuickAccessItemRepository, QuickAccessItemRepository>();
            services.AddSingleton<IUserPreferencesRepository, UserPreferencesRepository>();
            services.AddSingleton<IUserRepository, UserRepository>();
             
            services.AddTransient<frmCategories>(); 
            services.AddTransient<frmOpenShift>(); 
            services.AddTransient<frmInventoryCount>();
            services.AddTransient<frmInventorySummary>();
            services.AddTransient<frmLicense>();
            services.AddTransient<frmProducts>(); 
            services.AddTransient<frmUserPermissions>();
            services.AddTransient<frmShiftReview>();
            services.AddTransient<frmUsers>();
            services.AddTransient<frmUserProfile>(); 
            services.AddTransient<frmDashboard>(); 
            services.AddTransient<frmLogin>(); 

            ServiceManager.ServiceProvider = services.BuildServiceProvider();
        }
    }
}