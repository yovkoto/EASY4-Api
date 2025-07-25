namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;

    public class UserResetDTO
    {
        [Required]
        public string Username { get; set; }

        public string Mobile { get; set; }

        public string Email { get; set; }
    }

    public class UserPatchDTO : UserDTO
    {
        public new string Password { get; set; }

        public new string Void { get; set; }

        public new IEnumerable<string> Roles { get; set; }
    }

    public class ProfilePatchDTO
    {
        public int SaluttionId { get; set; }

        public DateTime? Birthdate { get; set; }

        public string Username { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public string Mobile { get; set; }

        public string Email { get; set; }
    }

    public class UserStatusDTO : BaseModelSessionContext<string>, IContainsError
    {
        public string Username { get; set; }

        public int StatusId { get; set; }

        public int TypeId { get; set; }
    }

    public class UserResetPasswordDTO : UserStatusDTO
    {
        // public string Password { get; set; }
        public string Mobile { get; set; }

        public string EMail { get; set; }
    }

    public class UserSimpleDTO
    {
        public Guid Id { get; set; }

        public string Username { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public int SalutationId { get; set; }

        public int PositionId { get; set; }

        public int TypeId { get; set; }

        public int StatusId { get; set; }
    }

    public class UserListDTO : EasyList<UserDTO>, IContainsError
    {
        public IEnumerable<UserDTO> Users { get; set; }

        public IEnumerable<UserDTO> Data
        {
            get
            {
                return this.Users;
            }
        }
    }

    public class UserEditDTO : UserDTO
    {
        public IEnumerable<RoleDTO> RoleDTOs { get; set; }
    }

    public class UserIdDTO
    {
        public Guid Id { get; set; }
    }

    public class UserDTO : BaseModelSessionContext<Guid>, IContainsError
    {
        public DateTime? Birthdate { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        /// <summary>
        /// for the auto transfer from sql1.
        /// </summary>
        public bool? PasswordPreserve { get; set; }

        [Required]
        public string Firstname { get; set; }

        [Required]
        public string Surname { get; set; }

        public string Void { get; set; }

        [Range(1, 3, ErrorMessage = "The value of the SalutationId field must be 1, 2 or 3")]
        public int SalutationId { get; set; }

        public string SalutationText { get; set; }

        [Required]
        public string Email { get; set; }

        [NotMapped]
        public string VoidGroups { get; set; }

        [Required]
        [ValidateMsisdn(Type = EMsisdnValidationType.All)]
        public string Mobile { get; set; }

        public string PositionText { get; set; }

        public int PositionId { get; set; }

        public DateTime? PwChangedDate { get; set; }

        [JsonProperty("createdDate")]
        public override DateTime Created { get; set; }

        public DateTime? UnlockDate { get; set; }

        [JsonProperty("DaysTillUserBlocked")]
        public int? DaysTillUserBlocked { get; set; }

        public bool? IsSuperuser { get; set; }

        public int PwLifetime
        {
            get
            {
                var c = Math.Abs((int)(DateTime.Now.Date - (this.PwChangedDate ?? new DateTime())).TotalDays);

                return c > Defaults.PasswordLifeTime ? 0 : Defaults.PasswordLifeTime - c;
            }
        }

        public PwTry PwTry { get; set; }

        [Required]
        public IEnumerable<string> Roles { get; set; }

        public int StatusId { get; set; }

        public string StatusText { get; set; }

        [Range(1, 3, ErrorMessage = "The value of the TypeId field must be 1, 2 or 3")]
        public int TypeId { get; set; }

        public string TypeText { get; set; }

        /// <summary>
        /// 2023-01-25 sm used for adding new users over BO
        /// </summary>
        public string ControllerId { get; set; }

        /// <summary>
        /// 2023-01-25 sm used for adding new users over BO
        /// </summary>
        public Guid? ManagerId { get; set; }

        /// <summary>
        /// used for backoffice AZ,AK - userFilter
        /// </summary>
        public AccountDTO Account { get; set; }

        /// <summary>
        /// if true an email will be send upon add
        /// </summary>
        public bool? AutoActivate { get; set; }

        public UserConfig UserConfig { get; set; }
    }

    /// <summary>
    /// This class will hold personal configuration for a user. Eg. FraudRules which are currently per Account.
    /// </summary>
    public class UserConfig
    {
        public int? FraudRules { get; set; }

        public int? DigitalSignAllowed { get; set; }
    }

    public class UserRequestResponse : BaseModelSessionContext<Guid>, IContainsError
    {
        public string Firstname { get; set; }

        public string Surname { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        [ValidateMsisdn(Type = EMsisdnValidationType.All)]
        public string Mobile { get; set; }

        public DateTime? Birthdate { get; set; }

        public string Void { get; set; }

        // public string PortalStatus { get; set; }
        public int SalutationId { get; set; }

        public int StatusId { get; set; }

        // public int PositionId { get; set; }
        public short? NewsletterId { get; set; }

        public int TypeId { get; set; }

        public bool? AutoActivate { get; set; }

        public IEnumerable<RoleRequest> Roles { get; set; }
    }

    public interface IHasDealer
    {
        DealerDTO Dealer { get; set; }

        string GetVoid();
    }

    public class DealerDTO : BaseModelSessionContext<string>, IContainsError, IKeyable<string>
    {
        public string Void { get; set; }

        public int Level { get; set; }

        public string Key
        {
            get { return this.Void; }
            set { this.Void = value; }
        }

        public string RmsId { get; set; }

        public string Vpkn { get; set; }

        public string Fnvoid { get; set; }

        public string UnitySalesId { get; set; }

        public string StatusCode { get; set; }

        public int FraudRules { get; set; }

        public int ConfigRules { get; set; }

        public DealerBooking Booking { get; set; }

        public Address Address { get; set; }

        [JsonIgnore]
        public AccountDTO Account { get; set; }

        public string VoidGroups { get; set; }
    }

    public class DealerBooking
    {
        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookCallya { get; set; }

        public bool BookBusiness { get; set; }

        public bool VfVvlHardware { get; set; }

        public bool NbaAllowed { get; set; }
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
