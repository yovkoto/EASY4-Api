namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;

    public interface IUserTanRepository : IReadWriteRepository<UserTan>
    {
        Task<UserTan> ValidateTan(TanDTO tan);

        Task<UserTan> ValidateTanTyped(TanDTO tan);
    }
}
