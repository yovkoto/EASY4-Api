using Automatonymous;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Messaging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using MassTransit;
using System.Threading.Tasks;
using Light.Easy.Domain.Messaging.Delivery;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Error;

namespace Light.Easy.Domain.Messaging.Requests
{
    public class BusRequest : SagaStateMachineInstance
    {
        public int CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public object Target { get; set; }
    }

    public class PortfolioBusRequest : BusRequest, SagaStateMachineInstance, IBusOperation
    {
        private readonly IBus bus;

        public Dictionary<string, BrandDTO> Brands { get; set; } = new Dictionary<string, BrandDTO>();

        public PortfolioBusRequest() : base()
        {
            this.CorrelationId = Guid.NewGuid();

            foreach (var s in "vf;otelo;kabel;dsl;unity".Split(';'))
            {
                this.Brands.Add(s, new BrandDTO());
            }
        }

        public void ApplyState(object response)
        {
            var b = response as BrandDTO;

            Console.WriteLine("Applying state for " + b.Id + " with " + b.Products.Count + " products");

            if (!this.Brands.ContainsKey(b.Id))
                this.Brands.Add(b.Id, b);
            else 
                this.Brands[b.Id] = b;
        }

        public void Finish()
        {
            this.Brands.Select(x => x.Value)
                .ToList()
                .ForEach(x => x.state = ( x.state == Common.Enums.ERequestState.done | x.state == Common.Enums.ERequestState.failed ? x.state : Common.Enums.ERequestState.timeout ));
        }

        /// <summary>
        /// Will be true if the process is complete, regardels to the state of the separate responses
        /// </summary>
        public bool Complete
        {
            get
            {
                return this.Brands.Where(x => x.Value.state == Domain.Common.Enums.ERequestState.running).Count() == 3;
            }
        }

        public PortfolioBusResponse GetResult() {
            return new PortfolioBusResponse()
            {
                brands = this.Brands.Select(x=>x.Value).ToList()
            };
        }

        public static async Task<BusToken> Start(IBus bus,
            EasyMicroserviceOperation operation)
        {
            var p = new PortfolioBusRequest();
            
            await bus.Publish<INotifyListener>(new
            {
                ListenerId = p.CorrelationId
            });

            await bus.Publish<IPortfolioRequest>(new
            {
                ListenerId = p.CorrelationId
            }, x => {
                x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(operation.principal));
            });

            return new BusToken() { id = p.CorrelationId };
        }
    }

    public class PortfolioBusResponse { 
        public EasyException error { get; set; }
        public IEnumerable<BrandDTO> brands { get; set; }
    }

    public class BusToken
    {
        public Guid id { get; set; } = Guid.NewGuid();
    }
}
