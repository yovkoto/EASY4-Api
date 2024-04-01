namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.BusinessLogic.Extensions;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;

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
            var m = this.Prepare(context);

            _ = await EposFileMG.AutoAsync(this.mongo, m);

            await this.eposContext.UploadAsync(m);

            return new EposFileProcessResponse()
            {
                FileId = m.Id
            };
        }

        public async Task<IEnumerable<EposClient>> StatusAsync() => await this.eposContext.StatusAsync();

        private EposFile Prepare(OperationContextTyped<EposFile> context)
        {
            var m = context.GetModel();

            var data = m.ContentEncoding == Constants.ContentEncoding.Base64 ? m.Content.DecodeBase64() : m.Content;

            var doc = XDocument.Parse(data);

            m.IsLegacy = true;

            m.EposClientId = this.eposContext.Client.Id;

            m.OrderId = doc.GetOrderIdFromDocument();

            m.Id = this.eposContext.GetFileId(m);

            m.Status = (int)EEposFileStatus.InProcess;

            m.Creator = context.Principal != null ? context.Principal.Username : null;

            m.Callback = context.Reaction ?? OperationReaction.GetDummy(this.eposContext.Settings.CallbackUrl);

            return m;
        }
    }
}
