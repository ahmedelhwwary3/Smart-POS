using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer;
using System.Configuration;

namespace SmartPOS
{
    internal static class Program
    {
        public static IConfiguration Configuration { get; private set; } = null!;
        public static IServiceProvider Services { get; private set; } = null!;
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
            Application.Run(Services.GetRequiredService<Form1>());//DI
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

            //services.AddScoped<>();
            services.AddTransient<Form1>();

            Services = services.BuildServiceProvider();
        }
    }
}