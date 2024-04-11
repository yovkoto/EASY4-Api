namespace Light.Easy.Vf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Model;
    using System.Threading.Tasks;

    public interface ICustomerService
    {
        public Task<AuthToken> GetToken(OperationContext context, bool forceNew);
        public Task<ProcessDTO> GetCustomerAsync(OperationContext operation);
    }
}
