namespace Light.Easy.Web.Vf.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using GreenPipes;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class GetLoginDataConsumerDefinition : MassTransit.Definition.ConsumerDefinition<LoginDataConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetLoginDataConsumerDefinition()
        {
            EndpointName = "get-login-data-vf";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoginDataConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class LoginDataConsumer : IConsumer<LoginData>
    {
        public async Task Consume(ConsumeContext<LoginData> context)
        {
            if (context.Message.Brand != "VF")
                return;

            context.Message.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "VF" });

            string xmlFilePath = "D:\\projects\\easy4\\Api\\Source\\Server\\Web\\Brands\\Dsl\\Light.Easy.Dsl.Web\\Messaging\\2023073116051899999999004_1045.xml";

            using HttpClient httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));

            using MultipartFormDataContent formContent = new MultipartFormDataContent();

            using FileStream xmlStream = File.OpenRead(xmlFilePath);
            StreamContent xmlContent = new StreamContent(xmlStream);
            xmlContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");

            formContent.Add(xmlContent, "file", Path.GetFileName(xmlFilePath));

            HttpResponseMessage response = await httpClient.PostAsync("http://localhost:5012/epos", formContent);

            if (!response.IsSuccessStatusCode)
                throw new EasyException(ErrorCodes.Parser.GeneralParserError);

        }
    }
}
