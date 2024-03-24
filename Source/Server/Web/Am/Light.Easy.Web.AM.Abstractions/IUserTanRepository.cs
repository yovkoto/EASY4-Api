namespace Light.Easy.Web.AM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;

    public interface IUserTanRepository : IReadWriteRepository<UserTan>
    {
        Task<UserTan> ValidateTan(TanDTO tan);

        Task<UserTan> ValidateTanTyped(TanDTO tan);
    }
}
