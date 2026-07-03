using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Language;
using SmartPOS_UILayer.Preferences.Theme;
using System.Configuration;

namespace SmartPOS_UILayer
{
    internal static class Program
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
             
            services.AddTransient<frmLogin>();

            ServiceManager.ServiceProvider = services.BuildServiceProvider();
        }
    }
}