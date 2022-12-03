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
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Position { get; set; }

        public DateTime? PwChangedDate { get; set; }

        public PwTry PwTry { get; set; }

        public IEnumerable<string> Roles { get; set; }

        public int StatusId { get; set; }

        public int TypeId { get; set; }
    }

    public class PwTry
    {
        public int Count { get; set; }

        public int Blocked { get; set; }

        public DateTime? BlockedTo { get; set; }
    }
}
