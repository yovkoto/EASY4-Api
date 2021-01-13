using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Hosting;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Utils;
using Newtonsoft.Json;

namespace Light.Easy.Domain.Web.Utils
{
    public class EasyStartupBase
    {
        public IConfiguration Configuration { get; protected set; }

        public EasyStartupBase(IConfiguration configuration)  
        {
            this.Configuration = configuration;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureContainer();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        void ConfigureContainer() {
            if (ContainerContext.Current == null) {
                var section = this.Configuration.GetSection(EasyConfiguration.Key);
                
                var config = section.Get<EasyConfiguration>();

                if (config.AppKey != Constants.Containers.Gateway) {
                    var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(config.Gateway.Url, "configuration/containers") });
                    if(res.StatusCode == System.Net.HttpStatusCode.OK) {
                        config.Containers = JsonConvert.DeserializeObject<List<EasyContainer>>(res.Raw);
                    }
                }

                ContainerContext.Current = new ContainerContext(config);
            }
        }
    }
}
