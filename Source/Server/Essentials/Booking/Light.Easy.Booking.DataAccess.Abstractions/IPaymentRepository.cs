namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IPaymentRepository : IReadWriteRepository<Payment>
    {
    }
}
