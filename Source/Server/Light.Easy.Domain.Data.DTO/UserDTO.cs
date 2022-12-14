namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class UserDTO : BaseModelSessionContext<Guid>, IContainsError
    {
        public string Username { get; set; }
        public string Password { get; set; }

        /// <summary>
        /// for the auto transfer from sql1
        /// </summary>
        public bool? PasswordPreserve { get; set; }

        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string Void { get; set; }
        public string Salutation { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Position { get; set; }
        public int PositionId { get; set; }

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

    public class UserDetails
    {
        public string Ip { get; set; }

        public string Browser { get; set; }
    }

    public class SessionDTO
    {
        public Guid Id { get; set; }

        [JsonIgnore]
        public Guid UserId { get; set; }
    }
}
