namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using System.Threading.Tasks;

    public interface IUserTanService : IReadWriteService<TanDTO>
    {
        Task<TanDTO> CreateTan(TanDTO model);

        Task<TanDTO> ValidateTan(TanDTO model);

        Task<TanDTO> ValidateTanTyped(TanDTO model);

        string DecodeJWTUsername(string token);

        string GetToken();
    }
}
