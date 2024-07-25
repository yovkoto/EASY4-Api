namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public interface IMessageRepository : IReadWriteRepository<Message>
    {
        Task<MessageFilterResponse> Filter(MessageFilterCriteria model);
    }
}
