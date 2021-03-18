namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using System;
    using System.Threading.Tasks;

    internal class OrderService : IOrderService
    {
        public Task<bool> MakeOrder(OperationContext context) => throw new NotImplementedException();
    }
}
