namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public interface IMessageService : IReadWriteService<MessageDTO>
    {
        Task<MessageFilterResponse> Filter(MessageFilterCriteria model);
    }
}
