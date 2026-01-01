using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace AnasSert.Accounting.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var databaseProvider = configuration["DatabaseProvider"] ?? "SqlServer";

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                switch (databaseProvider.ToLower())
                {
                    case "mysql":
                        options.UseMySql(
                            connectionString,
                            ServerVersion.AutoDetect(connectionString),
                            b =>
                            {
                                b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                                b.SchemaBehavior(MySqlSchemaBehavior.Ignore);
                            });
                        break;
                    case "sqlserver":
                    default:
                        options.UseSqlServer(
                            connectionString,
                            b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
                        break;
                }
            });

            services.AddScoped(typeof(IAsyncRepository<>), typeof(EfRepository<>));
            services.AddScoped<IDbExecutor, DbExecutor>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
