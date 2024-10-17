namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;

    public class GetSupportTypesState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddress { get; set; }

        public GetTypesResponse GetTypesResponse { get; set; }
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
                 x.Saga.GetTypesResponse = new GetTypesResponse();
                 var test = x.Message;
             })
             .Then(x =>
             {
                 if (!x.TryGetPayload(out SagaConsumeContext<GetSupportTypesState, GetTypesRequest> payload))
                 {
                     throw new Exception("Unable to retrieve required payload for callback data.");
                 }

                 x.Saga.RequestId = payload.RequestId;
                 x.Saga.ResponseAddress = payload.ResponseAddress;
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
                         x.Saga.CorrelationId
                     });
                 }

                 if (endpointEPM != null)
                 {
                     await endpointEPM.Send<GetTypesRequest>(new
                     {
                         x.Saga.CorrelationId
                     });
                 }

                 if (endpointAM != null)
                 {
                     await endpointAM.Send<GetTypesRequest>(new
                     {
                         x.Saga.CorrelationId
                     });
                 }

                 if (endpointLog != null)
                 {
                     await endpointLog.Send<GetTypesRequest>(new
                     {
                         x.Saga.CorrelationId
                     });
                 }
             })
             .TransitionTo(this.PendingResponses));

            this.During(
                this.PendingResponses,
                this.When(this.GetTypesResponse)
                .Then(x =>
                {
                    foreach (var prop in x.Message.ResponseTypeFromService.GetType().GetProperties())
                    {
                        var value = prop.GetValue(x.Message.ResponseTypeFromService);
                        if (value != null)
                        {
                            x.Saga.GetTypesResponse.GetType().GetProperty(prop.Name).SetValue(x.Saga.GetTypesResponse, value);
                        }
                    }
                }) // until all properties in the model response are not filled do not transition to final step response

               // .If(x => x.Instance.GetTypesResponse.GetType().GetProperties().All(p => p.GetValue(x.Instance.GetTypesResponse) != null), v => v.TransitionTo(ResponsesRecieved)));
               .If(
                   x =>
               x.Saga.GetTypesResponse.AccountBookingPackageType != null
               && x.Saga.GetTypesResponse.AccountFilterType != null
               && x.Saga.GetTypesResponse.Regions != null
               && x.Saga.GetTypesResponse.ActivationType != null
               && x.Saga.GetTypesResponse.BusinessCase != null
               && x.Saga.GetTypesResponse.PortationType != null
               && x.Saga.GetTypesResponse.PropertyType != null
               && x.Saga.GetTypesResponse.Salutations != null
               && x.Saga.GetTypesResponse.Positions != null
               && x.Saga.GetTypesResponse.Statuses != null
               && x.Saga.GetTypesResponse.MonitoringStatusType != null
               && x.Saga.GetTypesResponse.MonitoringType != null
               && x.Saga.GetTypesResponse.JournalType != null
               && x.Saga.GetTypesResponse.MessageGroups != null
               && x.Saga.GetTypesResponse.Users != null
               && x.Saga.GetTypesResponse.UserTypes != null, v => v.TransitionTo(this.ResponsesRecieved)));

            this.During(
                this.ResponsesRecieved,
                this.When(this.ResponsesRecieved.Enter).Then(async x =>
                {
                    var endpoint = await x.GetSendEndpoint(x.Saga.ResponseAddress);
                    await endpoint.Send<GetTypesResponse>(
                     x.Saga.GetTypesResponse,
                     r => r.RequestId = x.Saga.RequestId);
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
