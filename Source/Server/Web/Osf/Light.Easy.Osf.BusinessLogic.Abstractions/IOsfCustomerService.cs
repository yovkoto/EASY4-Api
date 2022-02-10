using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Osf.Domain.Customer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    public interface IOsfCustomerService
    {
        Task<CustomerResultModel> Load(string brand, OperationContext context);
    }
}
