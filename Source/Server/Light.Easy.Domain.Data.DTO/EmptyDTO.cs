namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    /// <summary>
    /// this object will be used as default reposne for apis returning 204
    /// </summary>
    public class EmptyDTO : BaseModelContext<object>, IContainsError
    {
    }
}
