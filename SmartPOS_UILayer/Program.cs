using FluentValidation;
using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.AuditLogs;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.BusinessSettings;
using RepositoryLayer.Repositories.CashSessions;
using RepositoryLayer.Repositories.Categories;
using RepositoryLayer.Repositories.Customers;
using RepositoryLayer.Repositories.InventorySessionItems;
using RepositoryLayer.Repositories.InventorySessions;
using RepositoryLayer.Repositories.InvoiceItems;
using RepositoryLayer.Repositories.InvoiceNumberCounters;
using RepositoryLayer.Repositories.Invoices;
using RepositoryLayer.Repositories.People;
using RepositoryLayer.Repositories.Products;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.SuspendedInvoiceItems;
using RepositoryLayer.Repositories.SuspendedInvoices;
using RepositoryLayer.Repositories.UserPreferences;
using RepositoryLayer.Repositories.UserQuickAccessItems;
using RepositoryLayer.Repositories.UserQuickAccessVariants;
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Repositories.Users.DTOs;
using ServiceLayer.AuditLogs;
using ServiceLayer.BusinessSettings;
using ServiceLayer.CashSessions;
using ServiceLayer.Categories;
using ServiceLayer.Customers;
using ServiceLayer.InventorySessionItems;
using ServiceLayer.InventorySessions;
using ServiceLayer.InvoiceItems;
using ServiceLayer.InvoiceNumberCounters;
using ServiceLayer.Invoices;
using ServiceLayer.People;
using ServiceLayer.Products;
using ServiceLayer.ProductVariants;
using ServiceLayer.SuspendedInvoices;
using ServiceLayer.UserPreferences;
using ServiceLayer.UserQuickAccessVariants;
using ServiceLayer.Users;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Categories;
using SmartPOS_UILayer.Dashboard;
using SmartPOS_UILayer.Inventory;
using SmartPOS_UILayer.License;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.Login.Validators;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using SmartPOS_UILayer.Preferences.Preferences.Language.Manager;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Applier;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using SmartPOS_UILayer.Preferences.Preferences.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Preferences.Theme.ThemeHandlers.Guna;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.Users;
using SmartPOS_UILayer.Users.Validators;
using System.Configuration;

namespace SmartPOS_UILayer
{
    public static class Program
    {
        public static IConfiguration Configuration { get; private set; } = null!;
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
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
            Application.Run(ServiceProvider.GetRequiredService<frmLogin>());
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
                    Configuration.GetConnectionString("SmartPOSDb"))
                .LogTo(Console.WriteLine)
                .EnableSensitiveDataLogging());

            //Settings are setup for 1 time over the application lifetime, so we can use singleton for them 

            services.AddSingleton<ILanguageApplier, LanguageApplier>();
            services.AddSingleton<IThemeApplier, ThemeApplier>();

            services.AddSingleton<IPreferencesManager,PreferencesManager>();
            services.AddSingleton<ILanguageManager, LanguageManager>(); 
            services.AddSingleton<IThemeManager, ThemeManager>();
             
            services.AddSingleton<IGenericControlThemeHandler, SmartLabelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ContextMenueStripThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, SmartSidebarFlowLayoutPanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, BaseFormThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, TableLayoutPanelHandler>();
            services.AddSingleton<IGenericControlThemeHandler, FlowLayoutPanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, PanelThemeHandler>(); 
            services.AddSingleton<IGenericControlThemeHandler, LabelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, LinkLabelThemeHandler>();

            services.AddSingleton<IGenericControlThemeHandler, Guna2CheckBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2PictureBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ShadowPanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2CircleButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2CirclePictureBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2SidebarButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ComboBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2CustomGradientPanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2DataGridViewThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2DateTimePickerThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2GradientButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2GradientCircleButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2GradientPanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2GroupBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2HScrollBarThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2HtmlLabelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ImageButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ImageCheckBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ImageRadioButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2NumericUpDownThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2PanelThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ProgressBarThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2RadioButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2SeparatorThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2TabControlThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2TabPageThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2TextBoxThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2TileButtonThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2ToggleSwitchThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2TrackBarThemeHandler>();
            services.AddSingleton<IGenericControlThemeHandler, Guna2VScrollBarThemeHandler>();  

            services.AddSingleton<IValidator<LoginRequest>,LoginValidator>();
            services.AddSingleton<IValidator<ChangePasswordRequest>, ChangePasswordValidator>();

            services.AddSingleton<IBusinessSettingService, BusinessSettingService>();
            services.AddSingleton<ICustomerService, CustomerService>();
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
            services.AddSingleton<IUserQuickAccesVariantService, UserQuickAccessVariantService>(); 
            services.AddSingleton<IUserPreferenceService, UserPreferenceService>();
            services.AddSingleton<IInvoiceNumberCounterService, InvoiceNumberCounterService>();
            services.AddSingleton<ISuspendedInvoiceService, SuspendedInvoiceService>();
            services.AddSingleton<IUserService, UserService>(); 

            services.AddSingleton<IBusinessSettingsRepository, BusinessSettingsRepository>();
            services.AddSingleton<ISuspendedInvoiceRepository, SuspendedInvoiceRepository>();
            services.AddSingleton<ICategoryRepository, CategoryRepository>(); 
            services.AddSingleton<IAuditLogRepository, AuditLogRepository>();
            services.AddSingleton<ICashSessionRepository, CashSessionRepository>();
            services.AddSingleton<ISuspendedInvoiceItemRepository, SuspendedInvoiceItemRepository>();
            services.AddSingleton<IInventorySessionItemRepository, InventorySessionItemRepository>();
            services.AddSingleton<IInventorySessionRepository, InventorySessionRepository>();
            services.AddSingleton<IInvoiceItemRepository, InvoiceItemRepository>();
            services.AddSingleton<IInvoiceRepository, InvoiceRepository>();
            services.AddSingleton<IPersonRepository, PersonRepository>();
            services.AddSingleton<IProductRepository, ProductRepository>();
            services.AddSingleton<IProductVariantRepository, ProductVariantRepository>(); 
            services.AddSingleton<IUserQuickAccessVariantRepository, UserQuickAccessVariantRepository>();
            services.AddSingleton<IUserPreferencesRepository, UserPreferencesRepository>();
            services.AddSingleton<IInvoiceNumberCounterRepository, InvoiceNumberCounterRepository>();
            services.AddSingleton<ICustomerRepository, CustomerRepository>();
            services.AddSingleton<IUserRepository, UserRepository>(); 

            services.AddTransient<frmCategories>(); 
            services.AddTransient<frmOpenCashSession>(); 
            services.AddTransient<frmInventoryCount>();
            services.AddTransient<frmInventorySummary>();
            services.AddTransient<frmLicense>();
            services.AddTransient<frmProducts>(); 
            services.AddTransient<frmUserPermissions>();
            services.AddTransient<frmCashSessionReview>();
            services.AddTransient<frmUsers>();
            services.AddTransient<frmUserProfile>(); 
            services.AddTransient<frmDashboard>(); 
            services.AddTransient<frmLogin>(); 

            ServiceProvider = services.BuildServiceProvider();
        }
    }
}