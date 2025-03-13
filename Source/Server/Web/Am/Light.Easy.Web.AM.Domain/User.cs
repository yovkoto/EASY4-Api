namespace Light.Easy.Web.Am.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils.Password;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Web.AM.Domain;
    using Newtonsoft.Json;

    public class User : BaseEntityCreatedChanged<Guid>, ILogHistory, IMongoLogEntity
    {
        public class Penalty
        {
            public int Counter { get; set; }

            public int Duration { get; set; }

            public DateTime BlockedTo { get; set; }
        }

        public string Username { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthdate { get; set; }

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

        public virtual UserType UserType { get; set; }

        public string Void { get; set; }

        public Guid? ManagerId { get; set; }

        public int PositionId { get; set; }

        public virtual UserPositionType Position { get; set; }

        // public virtual AccountFilterType AccountFilterType { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public DateTime? PwChangedDate { get; set; }

        public DateTime? UnlockDate { get; set; }

        public bool? IsSuperuser { get; set; }

        /// <summary>
        /// contains the count of unsuccessfull login attepmts.
        /// </summary>
        public int PwTryCounter { get; set; }

        /// <summary>
        /// contains the time for which a user is blocked.
        /// </summary>
        public int PwTryBlocked { get; set; }

        /// <summary>
        /// blocked until.
        /// </summary>
        public DateTime? PwTryBlockedTime { get; set; }

        /// <summary>
        /// used for vf employees.
        /// </summary>
        public string ControllerId { get; set; }

        /// <summary>
        /// Json object of type <see cref="UserConfig"/>.
        /// </summary>
        public string Config { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        /// <summary>
        /// used for google authenticator.
        /// </summary>
        public string TotpSecret { get; set; }

        public virtual AccessToken AccessToken { get; set; }

        public virtual ICollection<Session> Sessions { get; set; }

        public virtual ICollection<UserTan> UserTans { get; set; }

        public virtual ICollection<UserPasswordHistory> PasswordHistory { get; set; }

        public virtual ICollection<AccessIp> AccessIps { get; set; }

        [InverseProperty("Source")]
        public virtual ICollection<UserSubstitution> UserSubstitutionSources { get; set; }

        [InverseProperty("Target")]
        public virtual ICollection<UserSubstitution> UserSubstitutionTargets { get; set; }

        [NotMapped]
        public string EntityData { get; set; }

        [NotMapped]
        public DateTime Timestamp { get; set; }

        [NotMapped]
        public UserConfig UserConfig
        {
            get
            {
                UserConfig target = new UserConfig();

                JsonHelper.TryDeserialize<UserConfig>(this.Config, out target);

                return target;
            }
        }

        public Penalty GetPenalty()
        {
            if (PasswordPenalties.Penalties.ContainsKey(this.PwTryCounter))
            {
                return new Penalty()
                {
                    Counter = this.PwTryCounter,
                    Duration = this.PwTryBlocked,
                    BlockedTo = this.PwTryBlockedTime ?? DateTime.MaxValue
                };
            }

            return null;
        }

        public void ResetPenalty()
        {
            this.PwTryCounter = 0;
            this.PwTryBlocked = 0;
            this.PwTryBlockedTime = null;
        }

        [NotMapped]
        public EUserType Type
        {
            get { return (EUserType)this.TypeId; }
            set { this.TypeId = (int)value; }
        }

        [NotMapped]
        public EUserStatus Status
        {
            get { return (EUserStatus)this.StatusId; }
            set { this.StatusId = (int)value; }
        }
    }
}
