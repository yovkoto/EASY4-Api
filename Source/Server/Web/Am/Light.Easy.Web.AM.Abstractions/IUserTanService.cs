namespace Light.Easy.Web.AM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;

    public interface IUserTanService : IReadWriteService<TanDTO>
    {
        Task<TanDTO> CreateTan(TanDTO model);

        Task<TanDTO> ValidateTan(TanDTO model);

        Task<TanDTO> ValidateTanTyped(TanDTO model);

        string DecodeJWTUsername(string token);

        string GetToken();
    }
}
