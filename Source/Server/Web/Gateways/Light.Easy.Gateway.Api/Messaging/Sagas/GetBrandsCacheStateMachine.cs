namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Automatonymous;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.Saga;
    using static Light.Easy.Domain.Common.Constants;

    public class GetBrandsCacheState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }

        public int Version { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddress { get; set; }

        public int BrandsFromDBCount { get; set; }

        public GetBrandsCacheResponse GetBrandsCacheResponse { get; set; }
    }

    public class GetBrandsCacheStateMachine : MassTransitStateMachine<GetBrandsCacheState>
    {
        public GetBrandsCacheStateMachine()
        {
            this.Response = new List<BrandEPM>();

            this.InstanceState(x => x.CurrentState, this.PendingResponses, this.ResponsesRecieved);
            this.Event(() => this.GetBrandsCacheInitialRequest, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));
            this.Event(() => this.GetBrandsCacheResponse);

            this.Initially(
            this.When(this.GetBrandsCacheInitialRequest).Then(x =>
            {
                x.Saga.GetBrandsCacheResponse = new GetBrandsCacheResponse
                {
                    Brands = new List<BrandEPM>()
                };
            })
            .Then(x =>
            {
                if (!x.TryGetPayload(out SagaConsumeContext<GetBrandsCacheState, GetBrandsCacheInitialRequest> payload))
                {
                    throw new Exception("Unable to retrieve required payload for callback data.");
                }

                x.Saga.RequestId = payload.RequestId;
                x.Saga.ResponseAddress = payload.ResponseAddress;
            })
            .ThenAsync(async x =>
            {
                ISendEndpoint endpointVF = null;
                ISendEndpoint endpointKabel = null;

                ISendEndpoint endpointOtelo = null;
                ISendEndpoint endpointDSL = null;
                ISendEndpoint endpoinTivano = null;

                endpointVF = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-vf"));
                endpointKabel = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-cable"));
                endpointOtelo = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-otelo"));
                endpointDSL = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-dsl"));
                endpoinTivano = await x.GetSendEndpoint(new Uri("queue:get-brand-cache-tivano"));

                x.Saga.BrandsFromDBCount = x.Message.Brands.Count();

                if (endpointVF != null)
                {
                    await endpointVF.Send<GetBrandsCacheRequest>(new
                    {
                        x.Saga.CorrelationId,
                        Brand = x.Message.Brands.Where(x => x.Id == BrandKeys.Vodafone).FirstOrDefault(),
                        Void = x.Message.VoId,
                        x.Message.Token,
                        Brands = new List<BrandEPM>()
                    });
                }

                if (endpointKabel != null)
                {
                    await endpointKabel.Send<GetBrandsCacheRequest>(new
                    {
                        x.Saga.CorrelationId,
                        Void = x.Message.VoId,
                        x.Message.Token,
                        Brand = x.Message.Brands.Where(x => x.Id == BrandKeys.Cable2).FirstOrDefault()
                    });
                }

                if (endpointOtelo != null)
                {
                    await endpointOtelo.Send<GetBrandsCacheRequest>(new
                    {
                        x.Saga.CorrelationId,
                        Void = x.Message.VoId,
                        x.Message.Token,
                        Brand = x.Message.Brands.Where(x => x.Id == BrandKeys.Otelo).FirstOrDefault()
                    });
                }

                if (endpointDSL != null)
                {
                    await endpointDSL.Send<GetBrandsCacheRequest>(new
                    {
                        x.Saga.CorrelationId,
                        Void = x.Message.VoId,
                        x.Message.Token,
                        Brand = x.Message.Brands.Where(x => x.Id == BrandKeys.Dsl).FirstOrDefault()
                    });
                }

                if (endpoinTivano != null)
                {
                    await endpoinTivano.Send<GetBrandsCacheRequest>(new
                    {
                        x.Saga.CorrelationId,
                        Void = x.Message.VoId,
                        x.Message.Token,
                        Brand = x.Message.Brands.Where(x => x.Id == BrandKeys.Tivano).FirstOrDefault()
                    });
                }
            })
            .TransitionTo(this.PendingResponses));

            this.During(
                this.PendingResponses,
                this.When(this.GetBrandsCacheResponse)
                .Then(x =>
                {
                    if (x.Message.ResponseBrandsCacheFromService.Brand.Filtered)
                    {
                        if (!this.Response.Where(b => b.Id == x.Message.ResponseBrandsCacheFromService.Brand.Id).Any())
                        {
                            this.Response.Add(x.Message.ResponseBrandsCacheFromService.Brand);
                        }
                    }
                })
               .If(
                   x =>
               (this.Response.Select(b => b.Filtered).Count() == 5), v => v.TransitionTo(this.ResponsesRecieved)));

            this.During(
                this.ResponsesRecieved,
                this.When(this.ResponsesRecieved.Enter).Then(async x =>
                {
                    x.Saga.GetBrandsCacheResponse.Brands = this.Response;

                    // check this endpoint carefully
                    var endpoint = await x.GetSendEndpoint(x.Saga.ResponseAddress);
                    await endpoint.Send(
                     x.Saga.GetBrandsCacheResponse,
                     r => r.RequestId = x.Saga.RequestId);
                })
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public List<BrandEPM> Response { get; set; }

        public State PendingResponses { get; private set; }

        public State ResponsesRecieved { get; private set; }

        public Event<GetBrandsCacheInitialRequest> GetBrandsCacheInitialRequest { get; private set; }

        public Event<IGetBrandsCacheResponse> GetBrandsCacheResponse { get; private set; }
    }
}
