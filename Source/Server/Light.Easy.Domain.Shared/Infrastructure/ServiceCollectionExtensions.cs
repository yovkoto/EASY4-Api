namespace Light.Easy.Domain.Infrastructure
{
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Infrastructure;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Reflection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMessaging(
          this IServiceCollection services,
          IConfiguration configuration,
          Type[] stateMachines = default,
          params (Type ConsumerType, Type ConsumerDefinitionType)[] consumers)
        {
            services
                .AddMassTransit(mt =>
                {
                    if (stateMachines != default)
                    {
                        stateMachines.ForEach(stateMachine => mt.AddSagaStateMachine(stateMachine));
                    }

                    mt.AddRabbitMqMessageScheduler();

                    if (consumers != default)
                    {
                        consumers.ForEach(consumer => mt.AddConsumer(consumer.ConsumerType, consumer.ConsumerDefinitionType));
                    }

                    mt.UsingRabbitMq((context, rmq) =>
                    {
                        var serviceEndpoints = configuration
                            .GetSection(nameof(ServiceEndpoints))
                            .Get<ServiceEndpoints>(config => config.BindNonPublicProperties = true);

                        rmq.Host(serviceEndpoints.Rabbit, host =>
                        {
                            host.Username("guest");
                            host.Password("guest");
                        });

                        rmq.UseDelayedExchangeMessageScheduler();

                        rmq.Lazy = true;

                        rmq.UseInMemoryOutbox();

                        rmq.ConfigureEndpoints(context);
                    });

                    mt.SetInMemorySagaRepositoryProvider();
                })
                .AddMassTransitHostedService();

            return services;
        }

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

            services.AddWebServices(configuration);

            return services;
        }

        public static IServiceCollection AddWebServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services
                .AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    opt.JsonSerializerOptions.IgnoreNullValues = true;
                });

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

        public static IServiceCollection AddAutoMapperProfile(this IServiceCollection services, Assembly assembly)
            => services.AddAutoMapper(new MappingProfile(assembly).GetType());
    }
}