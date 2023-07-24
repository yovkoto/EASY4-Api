namespace Light.Easy.Web.Vf.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class VfBrandService : IVfService
    {
        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException();
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();
        public Task<OrderDTO> InitiateAsync(OperationContext context) => throw new NotImplementedException();
    }
}
