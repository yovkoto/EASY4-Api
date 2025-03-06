namespace Light.Easy.Web.AM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Domain;
    using static Light.Easy.Domain.Common.Constants;

    public interface IElearningService : IReadWriteService<ELearning>
    {
        Task<ELearning> HandleActivationCode(User user, string username, string activationCode);
        Task<ELearning> GetByActivationCode(string activationCode);
    }
}
