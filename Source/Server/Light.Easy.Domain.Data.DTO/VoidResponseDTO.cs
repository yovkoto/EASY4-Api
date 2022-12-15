namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class VoidResponseDTO : BaseModelSessionContext<string>, IContainsError
    {
    }
}
