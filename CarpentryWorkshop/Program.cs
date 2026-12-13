using Microsoft.Extensions.Logging;
using System;
using System.Windows.Forms;
using Unity;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Forms;
using WoodworkingWorkshop.Logging;
using WoodworkingWorkshop.Repositories;
using WoodworkingWorkshop.Repositories.Implementations;
using WoodworkingWorkshop.Reports;

namespace WoodworkingWorkshop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = CreateContainer();
            Application.Run(container.Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // 1. ËÎÃÃÈÐÎÂÀÍÈÅ
            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
                builder.AddProvider(new SimpleFileLoggerProvider("Logs/workshop_log.txt"));
                builder.SetMinimumLevel(LogLevel.Information);
            });

            container.RegisterInstance(loggerFactory);

            // Ëîããåðû äëÿ âñåõ êëàññîâ
            container.RegisterInstance(loggerFactory.CreateLogger<DataContext>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormMain>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormMaterials>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormEmployees>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormOrders>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormProducts>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormMaterialUsages>());
            container.RegisterInstance(loggerFactory.CreateLogger<DocReport>());
            container.RegisterInstance(loggerFactory.CreateLogger<TableReport>());
            container.RegisterInstance(loggerFactory.CreateLogger<ChartReport>());
            container.RegisterInstance(loggerFactory.CreateLogger<MaterialRepository>());
            container.RegisterInstance(loggerFactory.CreateLogger<EmployeeRepository>());
            container.RegisterInstance(loggerFactory.CreateLogger<OrderRepository>());
            container.RegisterInstance(loggerFactory.CreateLogger<ProductRepository>());
            container.RegisterInstance(loggerFactory.CreateLogger<MaterialUsageRepository>());
            container.RegisterInstance(loggerFactory.CreateLogger<FormTableReport>());

            // 2. DATACONTEXT
            container.RegisterFactory<DataContext>(c =>
                new DataContext(c.Resolve<ILogger<DataContext>>()));

            // 3. ÐÅÏÎÇÈÒÎÐÈÈ (ðåãèñòðèðóåì ÷åðåç èíòåðôåéñû!)
            container.RegisterFactory<IMaterialRepository>(c =>
                new MaterialRepository(
                    c.Resolve<DataContext>(),
                    c.Resolve<ILogger<MaterialRepository>>()
                ));

            container.RegisterFactory<IEmployeeRepository>(c =>
                new EmployeeRepository(
                    c.Resolve<DataContext>(),
                    c.Resolve<ILogger<EmployeeRepository>>()
                ));

            container.RegisterFactory<IOrderRepository>(c =>
                new OrderRepository(
                    c.Resolve<DataContext>(),
                    c.Resolve<ILogger<OrderRepository>>()
                ));

            container.RegisterFactory<IProductRepository>(c =>
                new ProductRepository(
                    c.Resolve<DataContext>(),
                    c.Resolve<ILogger<ProductRepository>>()
                ));

            container.RegisterFactory<IMaterialUsageRepository>(c =>
                new MaterialUsageRepository(
                    c.Resolve<DataContext>(),
                    c.Resolve<ILogger<MaterialUsageRepository>>()
                ));

            // 4. ÎÒ×¨ÒÛ
            container.RegisterType<DocReport>();
            container.RegisterType<TableReport>();
            container.RegisterType<ChartReport>();

            // 5. ÔÎÐÌÛ
            container.RegisterType<FormMain>();
            container.RegisterType<FormDirectoryReport>();
            container.RegisterType<FormTableReport>();
            container.RegisterType<FormChartReport>();
            container.RegisterType<FormMaterials>();
            container.RegisterType<FormEmployees>();
            container.RegisterType<FormOrders>();
            container.RegisterType<FormProducts>();
            container.RegisterType<FormMaterialUsages>();

            return container;
        }
    }
}