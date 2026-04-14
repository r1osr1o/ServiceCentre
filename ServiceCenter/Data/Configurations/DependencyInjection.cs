using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceCenter.Data.Repositories;
using ServiceCenter.Services;

namespace ServiceCenter.Configurations
{
    public static class DependencyInjection
    {
        // Регистрация репозиториев
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Базовые репозитории
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Специфические репозитории
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ServiceCenter.Data.Repositories.IOrderItemRepository, OrderItemRepository>();
            services.AddScoped<ISparePartRepository, SparePartRepository>();
            services.AddScoped<IStockOperationRepository, StockOperationRepository>();
            services.AddScoped<ISupplierRepository, SupplierRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            return services;
        }

        // Регистрация сервисов
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOrderService, OrderService>();
            
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFileService, FileService>();

            return services;
        }

        // Регистрация всех настроек
        public static IServiceCollection AddSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.Configure<AuthSettings>(configuration.GetSection("AuthSettings"));
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.Configure<StorageSettings>(configuration.GetSection("StorageSettings"));

            return services;
        }
    }
}