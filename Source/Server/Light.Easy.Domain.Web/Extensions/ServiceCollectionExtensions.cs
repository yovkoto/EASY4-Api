namespace Light.Easy.Domain.Web.Extensions
{
    using Light.Easy.Domain.Services.Mapping;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Reflection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSqlServerDb<TDbContext>(this IServiceCollection services, IConfiguration configuration, string conStrName = null) where TDbContext : DbContext
            => services.AddScoped<DbContext, TDbContext>();

        // .AddDbContext<TDbContext>(options => options
        //     .UseSqlServer(
        //         configuration.GetConnectionString(conStrName ?? typeof(TDbContext).Name),
        //         sqlOptions => sqlOptions
        //             .EnableRetryOnFailure(
        //                 maxRetryCount: 10,
        //                 maxRetryDelay: TimeSpan.FromSeconds(30),
        //                 errorNumbersToAdd: null)));

        public static IServiceCollection AddAutoMapperProfile(this IServiceCollection services, Assembly assembly) => services.AddAutoMapper(new MappingProfile(assembly).GetType());
    }
}