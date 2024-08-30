namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.ServicePin;

    public interface IServicePinService
    {
        Task<ApiResponse> Can(OperationContext oc);
    }
}
