namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;

    public interface IElearningService : IReadWriteService<ELearning>
    {
        Task<ELearning> HandleActivationCode(User user, string username, string activationCode);

        Task<ELearning> GetByActivationCode(string activationCode);

        Task ImportElearning(string content, string fileName);

    }
}
