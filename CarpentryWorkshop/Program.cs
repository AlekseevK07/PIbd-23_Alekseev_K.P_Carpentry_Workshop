using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Forms;
using WoodworkingWorkshop.Reports;
using WoodworkingWorkshop.Repositories;
using WoodworkingWorkshop.Repositories.Implementations;

namespace WoodworkingWorkshop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // 1. Настройка логгера
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var loggerFactory = new LoggerFactory()
                .AddSerilog(new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .CreateLogger());

            container.AddExtension(new LoggingExtension(loggerFactory));

            // 2. Регистрация DataContext
            container.RegisterType<DataContext>(new TransientLifetimeManager());

            // 3. Регистрация репозиториев
            container.RegisterType<IMaterialRepository, MaterialRepository>(new TransientLifetimeManager());
            container.RegisterType<IProductRepository, ProductRepository>(new TransientLifetimeManager());
            container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());
            container.RegisterType<IOrderRepository, OrderRepository>(new TransientLifetimeManager());
            container.RegisterType<IMaterialUsageRepository, MaterialUsageRepository>(new TransientLifetimeManager());
            container.RegisterType<DocReport>();
            container.RegisterType<TableReport>();
            container.RegisterType<ChartReport>();
            return container;
        }
    }
}