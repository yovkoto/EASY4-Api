namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IBasketSupportCache
    {
        Task SetCachedData(List<MongoProductEntity> products);
    }
}