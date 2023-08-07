namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Automatonymous;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.Saga;

    public class GetBrandsCacheState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }

        public int Version { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddress { get; set; }

        public Domain.Support.Messages.GetBrandsCacheResponse GetBrandsCacheResponse { get; set; }
    }

    public class GetBrandsCacheStateMachine : MassTransitStateMachine<GetBrandsCacheState>
    {
        public GetBrandsCacheStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.PendingResponses, this.ResponsesRecieved);
            this.Event(() => this.GetBrandsCacheRequest, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));
            this.Event(() => this.GetBrandsCacheResponse);

            this.Initially(
            this.When(this.GetBrandsCacheRequest).Then(x =>
            {
                x.Instance.GetBrandsCacheResponse = new Domain.Support.Messages.GetBrandsCacheResponse();
            })
            .Then(x =>
            {
                if (!x.TryGetPayload(out SagaConsumeContext<GetBrandsCacheState, GetBrandsCacheRequest> payload))
                {
                    throw new Exception("Unable to retrieve required payload for callback data.");
                }

                x.Instance.RequestId = payload.RequestId;
                x.Instance.ResponseAddress = payload.ResponseAddress;
            })
            .ThenAsync(async x =>
            {
                ISendEndpoint endpointVF = null;
                ISendEndpoint endpointKabel = null;
                ISendEndpoint endpointOtelo = null;
                ISendEndpoint endpointDSL = null;

                endpointVF = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-vf"));
                // endpointKabel = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-kabel"));
                // endpointOtelo = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-otelo"));
                // endpointDSL = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-dsl"));
                if (endpointVF != null)
                {
                    await endpointVF.Send<GetBrandsCacheRequest>(new
                    {
                        CorrelationId = x.Instance.CorrelationId,
                        Brand = x.Data.Brands[0],
                        Void = x.Data.VoId,
                    })
                    ;
                }

                // if (endpointKabel != null)
                // {
                //    await endpointKabel.Send<GetBrandsCacheRequest>(new
                //    {
                //        x.Instance.CorrelationId
                //    });
                // }

                // if (endpointOtelo != null)
                // {
                //    await endpointOtelo.Send<GetBrandsCacheRequest>(new
                //    {
                //        x.Instance.CorrelationId
                //    });
                // }

                // if (endpointDSL != null)
                // {
                //    await endpointDSL.Send<GetBrandsCacheRequest>(new
                //    {
                //        x.Instance.CorrelationId
                //    });
                // }
            })
            .TransitionTo(this.PendingResponses));

            this.During(
                this.PendingResponses,
                this.When(this.GetBrandsCacheResponse)
                .Then(x =>
                {
                    if (x.Data.ResponseBrandsCacheFromService.Brand.Filtered)
                    {
                        // var index = x.Instance.GetBrandsCacheResponse.Brands.FindIndex(b => b.Id == x.Data.ResponseBrandsCacheFromService.Brand.Id);
                        // if (index > -1)
                        // {
                        if (x.Instance.GetBrandsCacheResponse.Brands == null)
                        {
                            x.Instance.GetBrandsCacheResponse.Brands = new List<BrandEPM>();
                        }

                        x.Instance.GetBrandsCacheResponse.Brands.Add(x.Data.ResponseBrandsCacheFromService.Brand);
                        // }
                    }
                })
               .If(
                   x => (
               // place here a rule such as if all brands.filtered =true
               true), v => v.TransitionTo(this.ResponsesRecieved)));

            this.During(
                this.ResponsesRecieved,
                this.When(this.ResponsesRecieved.Enter).Then(async x =>
                {
                    // check this endpoint carefully
                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    await endpoint.Send<GetBrandsCacheResponse>(
                     x.Instance.GetBrandsCacheResponse
                    , r => r.RequestId = x.Instance.RequestId);
                })
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State PendingResponses { get; private set; }

        public State ResponsesRecieved { get; private set; }

        public Event<GetBrandsCacheRequest> GetBrandsCacheRequest { get; private set; }

        public Event<Domain.Support.Messages.IGetBrandsCacheResponse> GetBrandsCacheResponse { get; private set; }
    }
}
