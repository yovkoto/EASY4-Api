namespace Light.Easy.Domain.Messaging.Requests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Automatonymous;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;

    public class BusRequest : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public int CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public object Target { get; set; }
    }

    public class PortfolioBusRequest : BusRequest, SagaStateMachineInstance, IBusOperation, MassTransit.Saga.ISagaVersion
    {
        public Dictionary<string, BrandDTO> Brands { get; set; } = new Dictionary<string, BrandDTO>();

        public PortfolioBusRequest()
            : base()
        {
            this.CorrelationId = Guid.NewGuid();

            foreach (var s in "vf;otelo;cable;dsl;unity".Split(';'))
            {
                this.Brands.Add(s, new BrandDTO());
            }
        }

        public void ApplyState(object response)
        {
            var b = response as BrandDTO;

            if (!this.Brands.ContainsKey(b.Id))
            {
                this.Brands.Add(b.Id, b);
            }
            else
            {
                this.Brands[b.Id] = b;
            }
        }

        public void Finish()
        {
            this.Brands.Select(x => x.Value)
                .ToList()
                .ForEach(x => x.State = x.State == Common.Enums.ERequestState.done | x.State == Common.Enums.ERequestState.failed ? x.State : Common.Enums.ERequestState.timeout);
        }

        /// <summary>
        /// Will be true if the process is complete, regardels to the state of the separate responses
        /// </summary>
        public bool Complete
        {
            get
            {
                return this.Brands.Where(x => x.Value.State == Domain.Common.Enums.ERequestState.running).Count() == 3;
            }
        }

        public PortfolioBusResponse GetResult()
        {
            return new PortfolioBusResponse()
            {
                Brands = this.Brands.Select(x => x.Value).ToList()
            };
        }

        public static async Task<BusToken> Start(
            IBus bus,
            EasyMicroserviceOperation operation)
        {
            var p = new PortfolioBusRequest();

            await bus.Publish<INotifyListener>(new
            {
                ListenerId = p.CorrelationId
            });

            await bus.Publish<IPortfolioRequest>(
                new
                {
                    ListenerId = p.CorrelationId
                }, x =>
                {
                    x.Headers.Set(Constants.Security.Token, "Bearer " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));
                });

            return new BusToken() { Id = p.CorrelationId };
        }
    }

    public class PortfolioBusResponse
    {
        public EasyException Error { get; set; }

        public IEnumerable<BrandDTO> Brands { get; set; }
    }

    public class BusToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
