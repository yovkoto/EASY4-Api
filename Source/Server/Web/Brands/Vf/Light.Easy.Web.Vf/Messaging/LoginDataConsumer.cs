namespace Light.Easy.Web.Vf.Messaging
{
    using System.IO;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    //using Light.Easy.Web.Vf.Domain.Xml.SubHandyUndOderKundendaten;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using static Light.Easy.Domain.Common.Constants;

    public class GetLoginDataConsumerDefinition : MassTransit.Definition.ConsumerDefinition<LoginDataConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetLoginDataConsumerDefinition()
        {
            this.EndpointName = "get-login-data-vf";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoginDataConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class LoginDataConsumer : IConsumer<LoginData>
    {
        private readonly ICache cache;

        public LoginDataConsumer(ICache cache)
        {
            this.cache = cache;
        }

        public async Task Consume(ConsumeContext<LoginData> context)
        {
            if (context.Message.Brand != "VF" || context.Message.EPOSRequestType != EEposRequestType.VfLogin)
                return;

            context.Message.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "VF" });

            //SubHandyUndOderKundendaten subHandyUndOderKundendaten = new SubHandyUndOderKundendaten();

            string xmlFilePath = "D:\\projects\\easy4\\Api\\Source\\Server\\Web\\Brands\\Dsl\\Light.Easy.Dsl.Web\\Messaging\\2023073116051899999999004_1048.xml";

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
            else
                await this.cache.SetObjectAsync("LoginData", context.Message);
        }
    }
}
