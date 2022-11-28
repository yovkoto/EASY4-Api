namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;

    public class UserDTO : BaseModelContext<Guid>, IContainsError
    {
        public string Username { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string Void { get; set; }
        public string Salutation { get; set; }

        public string Position { get; set; }

        public IEnumerable<string> Roles { get; set; }
    }
}
