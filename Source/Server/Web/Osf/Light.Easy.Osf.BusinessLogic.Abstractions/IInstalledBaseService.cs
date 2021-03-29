namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.InstalledBaseModels;

    public interface IInstalledBaseService
    {
        Task<object> GetCustomers(InstalledBaseRequestModel model, string sharedUrl);
    }
}
