namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface IHttpHelperService
    {
        Task<string> GenerateQueryParameters(object model);
    }
}
