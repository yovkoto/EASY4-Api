using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Store.DataAccess.Abstractions
{
    public interface IStoreService
    {
        Task<OperationResponse> InitProcess(ProcessDTO process);
    }
}
