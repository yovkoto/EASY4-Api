namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class User : BaseEntityCreatedChanged<Guid>
    {
        public string Username { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public int StatusId { get; set; }
        public virtual UserStatusType StatusType { get; set; }

        public int SalutationId { get; set; }
        public virtual SalutationType Salutation { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public int TypeId { get; set; }

        public string Void { get; set; }

        public int PositionId { get; set; }
        public virtual UserPositionType Position { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public DateTime? PwChangedDate { get; set; }

        public bool? IsSuperuser { get; set; }

        /// <summary>
        /// contains the count of unsuccessfull login attepmts
        /// </summary>
        public int PwTryCounter { get; set; }

        /// <summary>
        /// contains the time for which a user is blocked
        /// </summary>
        public int PwTryBlocked { get; set; }

        /// <summary>
        /// blocked until
        /// </summary>
        public DateTime? PwTryBlockedTime { get; set; }

        /// <summary>
        /// used for vf employees
        /// </summary>
        public string ControllerId { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        /// <summary>
        /// used for google authenticator
        /// </summary>
        public string TotpSecret { get; set; }

        public virtual ICollection<Session> Sessions { get; set; }

        public virtual ICollection<UserTan> UserTans { get; set; }

        public virtual ICollection<UserPasswordHistory> PasswordHistory { get; set; }

        [NotMapped]
        public EUserType Type { get { return (EUserType)this.TypeId; } set { this.TypeId = (int)value; } }

        [NotMapped]
        public EUserStatus Status { get { return (EUserStatus)this.StatusId; } set { this.StatusId = (int)value; } }
    }
}
