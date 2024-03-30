namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Essentials.Epos.BusinessLogic;

    public interface IEposLegacyService
    {
        Task<object> ProcessAsync(OperationContext context);

        Task<IEnumerable<EposClient>> StatusAsync();
    }

    /// <summary>
    /// Will take care of all legacy epos implementations for the new vpn.
    /// </summary>
    public class EposLegacyService : IEposLegacyService
    {
        private readonly EposContext eposContext;

        private readonly IMongoService mongo;

        private readonly IBus bus;

        public EposLegacyService(
            IBus bus,
            IMongoService mongo,
            EposContext eposContext)
        {
            this.eposContext = eposContext;

            this.mongo = mongo;

            this.bus = bus;
        }

        public async Task<object> ProcessAsync(OperationContextTyped<EposFile> context)
        {
            var m = context.GetModel();

            m.Id = EposC

            var mg = await EposFileMG.AutoAsync(this.mongo, m);

            await this.eposContext.ModifyAsync(eposClient.Key, DateTime.Now, default, 1);

            ISendEndpoint sendEndpoint = await this.bus.GetSendEndpoint(new Uri($"queue:{endpointName}"));

            await sendEndpoint.Send<IEposRequestMessage>(new
            {
                file.FileName,
                Requestor = requestor,
                Xml = file.OpenReadStream(),
                InputCreated = DateTime.Now,
            });
        }

        public async Task<IEnumerable<EposClient>> StatusAsync() => await this.eposContext.StatusAsync();

        private EposFile Prepare(OperationContextTyped<EposFile> context)
        {
            var m = context.GetModel();

            var data = m.ContentEncoding == Constants.ContentEncoding.Base64 ? m.Content.DecodeBase64() : m.Content;

            var doc = XDocument.Load(data);

            m.OrderId = doc.GetOrderIdFromDocument();

            m.Id

            m.Username = context.Principal != null ? context.Principal.Username : null;

            m.Callback = context.Reaction;

            return m;
        }
    }
}
