namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using Automatonymous;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using MassTransit.Saga;

    public class GetSupportTypesState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddress { get; set; }

        public Domain.Support.Messages.GetTypesResponse GetTypesResponse { get; set; }
    }

    public class GetSupportTypesStateMachine : MassTransitStateMachine<GetSupportTypesState>
    {
        public GetSupportTypesStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.PendingResponses, this.ResponsesRecieved);

            this.Event(() => this.GetTypesRequest, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));
            this.Event(() => this.GetTypesResponse);

            this.Initially(
             this.When(this.GetTypesRequest).Then(x =>
             {
                 x.Instance.GetTypesResponse = new Domain.Support.Messages.GetTypesResponse();
                 var test = x.Data;
             })
             .Then(x =>
             {
                 if (!x.TryGetPayload(out SagaConsumeContext<GetSupportTypesState, GetTypesRequest> payload))
                 {
                     throw new Exception("Unable to retrieve required payload for callback data.");
                 }

                 x.Instance.RequestId = payload.RequestId;
                 x.Instance.ResponseAddress = payload.ResponseAddress;
             })
             .ThenAsync(async x =>
             {
                 ISendEndpoint endpointBooking = null;
                 ISendEndpoint endpointEPM = null;
                 ISendEndpoint endpointAM = null;
                 ISendEndpoint endpointLog = null;

                 endpointBooking = await x.GetSendEndpoint(new Uri("queue:get-support-types-booking"));
                 endpointEPM = await x.GetSendEndpoint(new Uri("queue:get-support-types-epm"));
                 endpointAM = await x.GetSendEndpoint(new Uri("queue:get-support-types-am"));
                 endpointLog = await x.GetSendEndpoint(new Uri("queue:get-support-types-log"));

                 if (endpointBooking != null)
                 {
                     await endpointBooking.Send<GetTypesRequest>(new
                     {
                         x.Instance.CorrelationId
                     });
                 }

                 if (endpointEPM != null)
                 {
                     await endpointEPM.Send<GetTypesRequest>(new
                     {
                         x.Instance.CorrelationId
                     });
                 }

                 if (endpointAM != null)
                 {
                     await endpointAM.Send<GetTypesRequest>(new
                     {
                         x.Instance.CorrelationId
                     });
                 }

                 if (endpointLog != null)
                 {
                     await endpointLog.Send<GetTypesRequest>(new
                     {
                         x.Instance.CorrelationId
                     });
                 }
             })
             .TransitionTo(this.PendingResponses));

            this.During(
                this.PendingResponses,
                this.When(this.GetTypesResponse)
                .Then(x =>
                {
                    foreach (var prop in x.Data.ResponseTypeFromService.GetType().GetProperties())
                    {
                        var value = prop.GetValue(x.Data.ResponseTypeFromService);
                        if (value != null)
                        {
                            x.Instance.GetTypesResponse.GetType().GetProperty(prop.Name).SetValue(x.Instance.GetTypesResponse, value);
                        }
                    }
                }) // until all properties in the model response are not filled do not transition to final step response

               // .If(x => x.Instance.GetTypesResponse.GetType().GetProperties().All(p => p.GetValue(x.Instance.GetTypesResponse) != null), v => v.TransitionTo(ResponsesRecieved)));
               .If(
                   x =>
               x.Instance.GetTypesResponse.AccountBookingPackageType != null
               && x.Instance.GetTypesResponse.AccountFilterType != null
               && x.Instance.GetTypesResponse.Regions != null
               && x.Instance.GetTypesResponse.ActivationType != null
               && x.Instance.GetTypesResponse.BusinessCase != null
               && x.Instance.GetTypesResponse.PortationType != null
               && x.Instance.GetTypesResponse.PropertyType != null
               && x.Instance.GetTypesResponse.Salutations != null
               && x.Instance.GetTypesResponse.Positions != null
               && x.Instance.GetTypesResponse.Statuses != null
               && x.Instance.GetTypesResponse.MonitoringStatusType != null
               && x.Instance.GetTypesResponse.MonitoringType != null
               && x.Instance.GetTypesResponse.JournalType != null
               && x.Instance.GetTypesResponse.Users != null
               && x.Instance.GetTypesResponse.UserTypes != null, v => v.TransitionTo(this.ResponsesRecieved)));

            this.During(
                this.ResponsesRecieved,
                this.When(this.ResponsesRecieved.Enter).Then(async x =>
                {
                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    await endpoint.Send<GetTypesResponse>(
                     x.Instance.GetTypesResponse,
                     r => r.RequestId = x.Instance.RequestId);
                })
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State PendingResponses { get; private set; }

        public State ResponsesRecieved { get; private set; }

        public Event<GetTypesRequest> GetTypesRequest { get; private set; }

        public Event<Domain.Support.Messages.IGetSupportTypesResponse> GetTypesResponse { get; private set; }
    }
}
