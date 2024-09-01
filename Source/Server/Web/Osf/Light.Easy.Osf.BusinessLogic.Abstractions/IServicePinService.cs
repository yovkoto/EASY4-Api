namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.ServicePin;

    public interface IServicePinService
    {
        Task<CanResponse> Can(OperationContext oc);

        Task<ServicePinMask> Initiate(OperationContext oc);

        Task<ValidateResponse> Validate(OperationContext oc);
    }
}
