namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Threading.Tasks;

    public interface ICustomerRepository : IReadWriteRepository<Customer, int>
    {
        Task<Customer> GetByProccesId(Guid processId);
    }
}