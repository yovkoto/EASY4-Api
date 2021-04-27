namespace Light.Easy.Domain.Web.Extensions
{
    using Light.Easy.Domain.Services.Mapping;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using System.Reflection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSqlServerDb<TDbContext, VDbContext>(this IServiceCollection services) 
            where VDbContext : TDbContext
            where TDbContext : DbContext
            => services.AddScoped<TDbContext, VDbContext>();

        // .AddDbContext<TDbContext>(options => options
        //     .UseSqlServer(
        //         configuration.GetConnectionString(conStrName ?? typeof(TDbContext).Name),
        //         sqlOptions => sqlOptions
        //             .EnableRetryOnFailure(
        //                 maxRetryCount: 10,
        //                 maxRetryDelay: TimeSpan.FromSeconds(30),
        //                 errorNumbersToAdd: null)));

        public static IServiceCollection AddAutoMapperProfile(this IServiceCollection services, Assembly assembly)
            => services.AddAutoMapper(new MappingProfile(assembly).GetType());
    }
}