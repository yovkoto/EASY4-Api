using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Brand.Abstractions
{
    public interface ICustomerService
    {
        Task<ProcessDTO> LoginAsync(OperationContext context);
    }
}
