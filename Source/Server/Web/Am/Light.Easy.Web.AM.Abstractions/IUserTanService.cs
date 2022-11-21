namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IUserTanService : IReadWriteService<TanDTO>
    {
        Task<TanDTO> CreateTan(TanDTO model);

        Task<TanDTO> ValidateTan(TanDTO model);
    }
}
