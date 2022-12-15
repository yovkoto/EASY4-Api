namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using Automatonymous;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Domain.Address;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using MassTransit.Saga;
    using System;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public class ValidateAddressesState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }
        public Guid CorrelationId { get; set; }
        public int CurrentState { get; set; }

        public Uri ResponseAddress { get; set; }

        public Guid? RequestId { get; set; }

        public int AddressesCount { get; set; }
        public SortedList<int, AddressResponse> AddressResponses { get; set; }
    }

    public class ValidateAddressesStateMachine : MassTransitStateMachine<ValidateAddressesState>
    {
        public ValidateAddressesStateMachine()
        {
            InstanceState(x => x.CurrentState, PendingResponses, ResponsesRecieved);

            Event(() => ValidateAddressesRequest, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));
            Event(() => ValidateAddressResponse);

            Initially(
              When(ValidateAddressesRequest).Then(x =>
              {
                  x.Instance.AddressResponses = new SortedList<int, AddressResponse>(x.Data.Addresses.Count);
                  x.Instance.AddressesCount = x.Data.Addresses.Count;
              })
              .Then(x =>
              {
                  if (!x.TryGetPayload(out SagaConsumeContext<ValidateAddressesState, ValidateAddressesRequest> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Instance.RequestId = payload.RequestId;
                  x.Instance.ResponseAddress = payload.ResponseAddress;
              })
              .ThenAsync(async x =>
              {
                  for (int i = 0; i < x.Data.Addresses.Count; i++)
                  {
                      ISendEndpoint endpoint = null;

                      var a = x.Data.Addresses[i];

                      if (a.Brand == BrandKeys.Otelo || x.Data.ApiKey == EApiKeyType.magma)
                      {
                          endpoint = await x.GetSendEndpoint(new Uri("queue:validate-address-otelo"));
                      }
                      else if (x.Data.ApiKey == EApiKeyType.tivano || x.Data.ApiKey == EApiKeyType.papi)
                      {
                          endpoint = await x.GetSendEndpoint(new Uri("queue:validate-address-cable"));
                      }
                      else if (x.Data.ApiKey == EApiKeyType.google)
                      {
                          endpoint = await x.GetSendEndpoint(new Uri("queue:validate-address-google"));
                      }
                      else
                      {
                          throw new EasyException(ErrorCodes.Container.Gateway.InvalidAddressValidator);
                      }

                      if (endpoint != null)
                      {
                          await endpoint.Send<ValidateAddressRequest>(new
                          {
                              x.Instance.CorrelationId,
                              Index = i,
                              Address = a,

                              Firstname = x.Data.Firstname,
                              Surname = x.Data.Surname,
                              AcademicTitle = x.Data.AcademicTitle,
                              BirthDate = x.Data.BirthDate,
                              Gender = x.Data.Gender,

                              Market = x.Data.Market,
                              RetailerId = x.Data.RetailerId,
                              TariffIdentifier = x.Data.TariffIdentifier,
                              Type = x.Data.Type
                          });
                      }
                  }
              })
              .TransitionTo(PendingResponses));

            During(PendingResponses,
                When(ValidateAddressResponse)
                .Then(x =>
                {
                    x.Instance.AddressResponses.Add(x.Data.Index, x.Data.Address);
                })
                .If(x => x.Instance.AddressesCount == x.Instance.AddressResponses.Count, v => v.TransitionTo(ResponsesRecieved)));

            During(ResponsesRecieved,
                When(ResponsesRecieved.Enter).Then(async x =>
                {
                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    await endpoint.Send<ValidateAddressesResponse>(new
                    {
                        Addresses = x.Instance.AddressResponses.Values
                    }, r => r.RequestId = x.Instance.RequestId);
                })
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State PendingResponses { get; private set; }
        public State ResponsesRecieved { get; private set; }

        public Event<ValidateAddressesRequest> ValidateAddressesRequest { get; private set; }
        public Event<IValidateAddressResponse> ValidateAddressResponse { get; private set; }
    }
}
