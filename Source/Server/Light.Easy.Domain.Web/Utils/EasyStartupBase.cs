//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using Microsoft.Extensions.Hosting;
//using Light.Easy.Domain.Shared.Context;
//using Light.Easy.Domain.Shared.Configuration;
//using Light.Easy.Domain.Shared;
//using Light.Easy.Domain.Shared.Utils;
//using Newtonsoft.Json;
//using MassTransit;

//namespace Light.Easy.Domain.Web.Utils
//{
//    public class EasyStartupBase
//    {
//        public IConfiguration configuration { get; protected set; }

//        public IServiceCollection services { get; protected set; }

//        public EasyStartupBase(IConfiguration configuration)  
//        {
//            this.configuration = configuration;
//        }

//        // This method gets called by the runtime. Use this method to add services to the container.
//        public void ConfigureServices(IServiceCollection services)
//        {
//            this.services = services;



//            this.services.AddControllers();
//        }

//        public static IServiceCollection AddMessaging(IServiceCollection services,
//            params Type[] consumers)
//        {
//            services
//                .AddMassTransit(mt =>
//                {
//                    consumers.ForEach(consumer => mt.AddConsumer(consumer));

//                    mt.AddBus(context => Bus.Factory.CreateUsingRabbitMq(rmq => ConfigureBus(context, consumers)));
//                });

//            // Core registrations
//            //services.AddScoped<IHostedService, Light.Easy.Domain.Infrastructure.MassTransitConsoleHostedService>();

//            services.AddMassTransitHostedService();

//            return services;
//        }

//        static IBusControl ConfigureBus(IBusRegistrationContext context,
//            params Type[] consumers)
//        {

//            var bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
//            {
//                rmq.Host("localhost", host =>
//                {
//                    host.Username("guest");
//                    host.Password("guest");
//                });

//                rmq.UseHealthCheck(context);

//                consumers.ForEach(consumer => rmq.ReceiveEndpoint(consumer.FullName, endpoint =>
//                {
//                    endpoint.ConfigureConsumer(context, consumer);
//                }));
//            });

//            return bus;
//        }

//        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//        void Configure(IApplicationBuilder app, 
//            IWebHostEnvironment env)
//        {
//            this.ConfigureContainer();

//            if (env.IsDevelopment())
//            {
//                app.UseDeveloperExceptionPage();
//            }

//            app.UseHttpsRedirection();

//            app.UseRouting();

//            app.UseAuthorization();

//            app.UseEndpoints(endpoints =>
//            {
//                endpoints.MapControllers();
//            });
//        }

//        protected void ConfigureBase(IApplicationBuilder app, IWebHostEnvironment env)
//        {
//            this.Configure(app ,env);
//        }

//        void ConfigureContainer() {
//            if (ContainerContext.Current == null) {
//                var section = this.configuration.GetSection(EasyConfiguration.Key);
                
//                var config = section.Get<EasyConfiguration>();

//                if (config.AppKey != Constants.Containers.Gateway) {
//                    var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(config.Gateway.Url, "configuration/containers") });
//                    if(res.StatusCode == System.Net.HttpStatusCode.OK) {
//                        config.Containers = JsonConvert.DeserializeObject<List<EasyContainer>>(res.Raw);
//                    }
//                }

//                ContainerContext.Current = new ContainerContext(config);
//            }
//        }
//    }
//}
