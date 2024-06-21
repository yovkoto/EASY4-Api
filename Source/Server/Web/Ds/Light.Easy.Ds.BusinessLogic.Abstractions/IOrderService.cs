namespace Light.Easy.Ds.BusinessLogic.Abstractions
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public interface IOrderService
    {
        Task<byte[]> Zip(Guid orderId);
    }
}
