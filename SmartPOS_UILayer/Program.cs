using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer;
using SmartPOS_UILayer.AuditLogs;
using SmartPOS_UILayer.Inventory;
using SmartPOS_UILayer.License;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Language;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Shift;
using SmartPOS_UILayer.Users;
using System.Configuration;
using SmartPOS_UILayer.SystemMangement;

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
            Application.Run(ServiceManager.ServiceProvider.GetRequiredService<frmDashboard>());//DI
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
             
            services.AddTransient<frmLogin>();
            services.AddTransient<frmDashboard>();
            services.AddTransient<frmCategories>();
            services.AddTransient<frmBusinessSettings>();
            services.AddTransient<frmOpenShift>();
            services.AddTransient<frmPOS>();
            services.AddTransient<frmInventoryCount>();
            services.AddTransient<frmInventorySummary>();
            services.AddTransient<frmLicense>();
            services.AddTransient<frmProducts>();
            services.AddTransient<frmReports>();
            services.AddTransient<frmSystemMonitor>();
            services.AddTransient<frmUserPermissions>();
            services.AddTransient<frmShiftReview>();
            services.AddTransient<frmUsers>();
            services.AddTransient<frmUserProfile>(); 

            ServiceManager.ServiceProvider = services.BuildServiceProvider();
        }
    }
}