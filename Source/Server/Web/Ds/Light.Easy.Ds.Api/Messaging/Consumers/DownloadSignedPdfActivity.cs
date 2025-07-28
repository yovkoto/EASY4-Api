namespace Light.Easy.Ds.Api.Messaging.Consumers
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Ds.Api.Messaging.Sagas;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class DownloadSignedPdfActivity : IStateMachineActivity<SignState, IDownloadSignedPdfRequest>
    {
        private readonly IRequestClient<IBlobFileDownloadRequest> requestClient;

        public DownloadSignedPdfActivity(IRequestClient<IBlobFileDownloadRequest> requestClient)
        {
            this.requestClient = requestClient;
        }

        public void Accept(StateMachineVisitor visitor)
        {
            visitor.Visit(this);
        }

        public async Task Execute(BehaviorContext<SignState, IDownloadSignedPdfRequest> context, IBehavior<SignState, IDownloadSignedPdfRequest> next)
        {
            var response = await this.requestClient.GetResponse<IBlobFileDownloadResponse>(new
            {
                BlobName = context.Saga.PdfFileName,
                ContainerName = Constants.BlobContainerNames.IdNow
            });

            context.Saga.PdfBytes = await response.Message.Data.Value;
            context.Saga.PdfContentType = response.Message.ContentType;

            // always call the next activity in the behavior
            await next.Execute(context).ConfigureAwait(false);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<SignState, IDownloadSignedPdfRequest, TException> context, IBehavior<SignState, IDownloadSignedPdfRequest> next) where TException : Exception
        {
            // always call the next activity in the behavior
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
        }
    }
}
