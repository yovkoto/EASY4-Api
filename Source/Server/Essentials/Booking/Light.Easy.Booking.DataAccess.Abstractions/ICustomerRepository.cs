namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface ICustomerRepository : IReadWriteRepository<Customer>
    {
        Task<Customer> GetByProccesId(Guid processId);
    }
}