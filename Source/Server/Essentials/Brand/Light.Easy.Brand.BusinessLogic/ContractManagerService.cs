namespace Light.Easy.Brand.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using MassTransit;
    using System.Threading.Tasks;

    public class ContractManagerService : IContractManager
    {
        private readonly IBus bus;
        public ContractManagerService(IBus bus)
        {
            this.bus = bus;
        }

        public async Task Run<T>(T obj,string url)         
        {   
            var endpoint = await this.bus.GetSendEndpoint(new System.Uri(url));
            await endpoint.Send(obj);     
        }

    }
}
