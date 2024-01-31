namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using System.Collections.Generic;
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Domain.Address;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using MassTransit.Definition;
    using MassTransit.Saga;
    using static Light.Easy.Domain.Common.Constants;

    public interface IExpiredValidate
    {
        Guid CorrelationId { get; }
    }

    public sealed class ValidateAddressesStateSagaDefinition : SagaDefinition<ValidateAddressesState>
    {
        private const int ConcurrencyLimit = 20; // this can go up, depending upon the database capacity

        public ValidateAddressesStateSagaDefinition()
        {
        }

        protected override void ConfigureSaga(
            IReceiveEndpointConfigurator endpointConfigurator,
            ISagaConfigurator<ValidateAddressesState> sagaConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(5, 1000));
            endpointConfigurator.UseInMemoryOutbox();
            var partition = endpointConfigurator.CreatePartitioner(ConcurrencyLimit);
            sagaConfigurator.Message<IValidateAddressResponse>(x => x.UsePartitioner(partition, m => m.Message.Index));
        }
    }

    public class ValidateAddressesState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Uri ResponseAddress { get; set; }

        public Guid? RequestId { get; set; }

        public Guid? ExpireTokenId { get; set; }

        public int AddressesCount { get; set; }

        public SortedList<string, AddressResponse> AddressResponses { get; set; }
    }

    public class ValidateAddressesStateMachine : MassTransitStateMachine<ValidateAddressesState>
    {
        public ValidateAddressesStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.PendingResponses, this.ResponsesRecieved);

            this.Event(() => this.ValidateAddressesRequest, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));

            this.Event(() => this.ValidateAddressResponse, x =>
            {
                x.OnMissingInstance(m => m.Fault());
                x.CorrelateById(c => c.Message.CorrelationId);
            });

            this.Schedule(() => this.ValidateTimeout, instance => instance.ExpireTokenId, s =>
            {
                s.Delay = TimeSpan.FromMinutes(15);
                s.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            this.Initially(
              this.When(this.ValidateAddressesRequest)
              .Schedule(this.ValidateTimeout, context => context.Init<IExpiredValidate>(new { CorrelationId = context.CorrelationId }))
              .Then(x =>
              {
                  x.Instance.AddressResponses = new SortedList<string, AddressResponse>(x.Data.Addresses.Count);
                  x.Instance.AddressesCount = x.Data.Addresses.Count;

                  if (!x.TryGetPayload(out SagaConsumeContext<ValidateAddressesState, ValidateAddressesRequest> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Instance.RequestId = payload.RequestId;
                  x.Instance.ResponseAddress = payload.ResponseAddress;

                  for (int i = 0; i < x.Data.Addresses.Count; i++)
                  {
                      ISendEndpoint endpoint = null;

                      var a = x.Data.Addresses[i];

                      if (a.Brand == BrandKeys.Otelo || x.Data.ApiKey == EApiKeyType.magma)
                      {
                          endpoint = x.GetSendEndpoint(new Uri("queue:validate-address-otelo")).GetAwaiter().GetResult();
                      }
                      else if (x.Data.ApiKey == EApiKeyType.tivano || x.Data.ApiKey == EApiKeyType.papi)
                      {
                          //endpoint = x.GetSendEndpoint(new Uri("queue:validate-address-cable?type=topic")).GetAwaiter().GetResult();
                          endpoint = x.GetSendEndpoint(new Uri("queue:validate-address-cable")).GetAwaiter().GetResult();
                      }
                      else if (x.Data.ApiKey == EApiKeyType.google)
                      {
                          endpoint = x.GetSendEndpoint(new Uri("queue:validate-address-google")).GetAwaiter().GetResult();
                      }
                      else
                      {
                          throw new EasyException(ErrorCodes.Container.Gateway.InvalidAddressValidator);
                      }

                      if (endpoint != null)
                      {
                          endpoint.Send<ValidateAddressRequest>(new
                          {
                              x.Instance.CorrelationId,
                              Index = i,
                              Address = a,

                              x.Data.Firstname,
                              x.Data.Surname,
                              x.Data.AcademicTitle,
                              x.Data.BirthDate,
                              x.Data.Gender,

                              x.Data.Market,
                              x.Data.RetailerId,
                              x.Data.TariffIdentifier,
                              x.Data.Type
                          }).GetAwaiter().GetResult();
                      }
                  }
              }).TransitionTo(this.PendingResponses));

            this.During(
                this.PendingResponses,
                this.When(this.ValidateAddressResponse)
                .Then(x =>
                {
                    x.Instance.AddressResponses.Add(x.Data.Index.ToString(), x.Data.Address);
                })
                .If(x => x.Instance.AddressesCount == x.Instance.AddressResponses.Count, v => v.TransitionTo(this.ResponsesRecieved)));

            this.During(
                this.ResponsesRecieved,
                this.When(this.ResponsesRecieved.Enter).Then(async x =>
                {
                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    await endpoint.Send<ValidateAddressesResponse>(
                        new
                        {
                            Addresses = x.Instance.AddressResponses.Values
                        }, r => r.RequestId = x.Instance.RequestId);
                })
                .Finalize());

            this.DuringAny(
                this.When(this.ValidateTimeout.Received)
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State PendingResponses { get; private set; }

        public State ResponsesRecieved { get; private set; }

        public Event<ValidateAddressesRequest> ValidateAddressesRequest { get; private set; }

        public Event<IValidateAddressResponse> ValidateAddressResponse { get; private set; }

        public Schedule<ValidateAddressesState, IExpiredValidate> ValidateTimeout { get; private set; }
    }
}
