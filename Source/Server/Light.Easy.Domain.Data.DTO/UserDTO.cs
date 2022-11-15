namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System.Collections.Generic;

    public class UserDTO : BaseModelContext<string>, IContainsError
    {
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public IEnumerable<RoleDTO> Roles { get; set; }
    }
}
