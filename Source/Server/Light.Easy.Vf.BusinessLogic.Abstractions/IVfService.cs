namespace Light.Easy.Vf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System.Threading.Tasks;

    public interface IVfService
    {
        Task<EposRequestItem> GetModelAsync(EasyOperationService service);
    }
}
