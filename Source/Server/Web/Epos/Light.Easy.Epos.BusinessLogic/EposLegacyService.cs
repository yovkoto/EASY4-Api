namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Essentials.Epos.BusinessLogic.Extensions;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Xml.Linq;

    public interface IEposLegacyService
    {
        Task<EposFileProcessResponse> ProcessAsync(OperationContextTyped<EposFile> context);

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

        public async Task<EposFileProcessResponse> ProcessAsync(OperationContextTyped<EposFile> context)
        {
            var eposFile = await this.Prepare(context);

            await this.mongo.AddUpdateAsync<EposFile>(eposFile);

            await this.eposContext.UploadAsync(eposFile);

            return new EposFileProcessResponse
            {
                FileId = eposFile.Id
            };
        }

        public async Task<IEnumerable<EposClient>> StatusAsync() => await this.eposContext.StatusAsync();

        private async Task<EposFile> Prepare(OperationContextTyped<EposFile> context)
        {
            var m = context.GetModel();

            var data = m.ContentEncoding == Constants.ContentEncoding.Base64 ? m.Content.DecodeBase64() : m.Content;

            var doc = XDocument.Parse(data);

            m.IsLegacy = true;

            m.Timestamp = DateTime.Now;

            m.Content = data;

            m.ContentEncoding = Constants.ContentEncoding.Plain;

            m.OrderId = doc.GetOrderIdFromDocument();

            // very important - orderid should be set.
            m.EposClientId = (await this.eposContext.Balancer.GetNextAsync(m.OrderId)).Id;

            m.Id = $"{m.EposClientId}-{m.OrderId}";

            m.Status = (int)EEposFileStatus.InProcess;

            m.Creator = context.Principal != null ? context.Principal.Username : null;

            m.Callback = context.Reaction ?? OperationReaction.GetDummy(this.eposContext.Settings.CallbackUrl);

            return m;
        }
    }
}
