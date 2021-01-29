namespace Light.Easy.Domain.Infrastructure
{
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Controllers;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Reflection;

    public static class ServiceCollectionExtensions
    {
        //static IBusControl bus;

        public static IServiceCollection AddWebService<TDbContext>(
            this IServiceCollection services,
            IConfiguration configuration)
            where TDbContext : DbContext
        {
            services
                .AddDatabase<TDbContext>(configuration)
                .AddApplicationSettings(configuration)
                .AddCors()
                .AddHttpContextAccessor();

            services
                .AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    opt.JsonSerializerOptions.IgnoreNullValues = true;
                })
                .AddApplicationPart(Assembly.GetAssembly(typeof(EasyBaseController)));

            return services;
        }

        public static IServiceCollection AddDatabase<TDbContext>(
            this IServiceCollection services,
            IConfiguration configuration)
            where TDbContext : DbContext
            => services
                .AddScoped<DbContext, TDbContext>()
                .AddDbContext<TDbContext>(options => options
                    .UseSqlServer(
                        configuration.GetConnectionString("DefaultConnection"),
                        sqlOptions => sqlOptions
                            .EnableRetryOnFailure(
                                maxRetryCount: 10,
                                maxRetryDelay: TimeSpan.FromSeconds(30),
                                errorNumbersToAdd: null)));

        public static IServiceCollection AddApplicationSettings(
            this IServiceCollection services,
            IConfiguration configuration)
            => services
                .Configure<ApplicationSettings>(
                    configuration.GetSection(nameof(ApplicationSettings)),
                    config => config.BindNonPublicProperties = true);

        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration = default,
            Type[] stateMachines = default,
            params Type[] consumers)
        {
            services
                .AddMassTransit(mt =>
                {
                    if (stateMachines != default)
                    {
                        stateMachines.ForEach(x => mt.AddSagaStateMachinesFromNamespaceContaining(x));
                    }

                    mt.AddRabbitMqMessageScheduler();

                    consumers.ForEach(consumer => mt.AddConsumer(consumer));

                    mt.AddBus(context => Bus.Factory.CreateUsingRabbitMq(rmq =>
                    {
                        consumers.ForEach(consumer => 
                        {
                            rmq.ReceiveEndpoint(consumer.FullName, endpoint =>
                            {
                                endpoint.AutoDelete = true;
                                endpoint.Durable = true;
                                endpoint.ExchangeType = "topic";
                                endpoint.ConfigureConsumer(context, consumer);
                            });
                        });

                        rmq.Host("localhost", host =>
                        {
                            host.Username("guest");
                            host.Password("guest");
                        });

                        //rmq.UseHealthCheck(context);
                        rmq.UseDelayedExchangeMessageScheduler();

                        rmq.Lazy = true;

                        rmq.UseInMemoryOutbox();

                        rmq.ConfigureEndpoints(context);
                    }));

                    mt.SetInMemorySagaRepositoryProvider();
                })
                .AddMassTransitHostedService();

            return services;
        }

        public static IServiceCollection AddAutoMapperProfile(this IServiceCollection services, Assembly assembly)
            => services.AddAutoMapper(new MappingProfile(assembly).GetType());
    }
}
