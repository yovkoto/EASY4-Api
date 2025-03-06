namespace Light.Easy.Web.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Cache.Domain;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Vodafone;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Domain.Data;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            this.CreateMap<ELearning, ELearningDTO>();
            this.CreateMap<ELearningDTO, ELearning>();

            this.CreateMap<Account, Dealer>()
                .ForMember(des => des.AccountTypeId, opt => opt.MapFrom(src => src.AccountTypeId));
            this.CreateMap<BaseEntity<string>, Dealer>().
                ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id));

            this.CreateMap<PortalAccessRulesDTO, PortalAccessRules>()
                .ForMember(d => d.HourFrom, s => s.MapFrom(x => x.HourFrom))
                .ForMember(d => d.HourTo, s => s.MapFrom(x => x.HourTo))
                .ForMember(d => d.DateFrom, s => s.MapFrom(x => x.DateFrom))
                .ForMember(d => d.DateTo, s => s.MapFrom(x => x.DateTo))
                .ForMember(d => d.Type, s => s.MapFrom(x => x.Type));
            this.CreateMap<PortalAccessRules, PortalAccessRulesDTO>()
               .ForMember(d => d.HourFrom, s => s.MapFrom(x => x.HourFrom))
               .ForMember(d => d.HourTo, s => s.MapFrom(x => x.HourTo))
               .ForMember(d => d.DateFrom, s => s.MapFrom(x => x.DateFrom))
               .ForMember(d => d.DateTo, s => s.MapFrom(x => x.DateTo))
               .ForMember(d => d.Type, s => s.MapFrom(x => x.Type));

            this.CreateMap<PortalAccessRoles, PortalAccessRolesDTO>();
            this.CreateMap<PortalAccessRolesDTO, PortalAccessRoles>()
                .ForMember(d => d.PortalAccessRuleId, s => s.MapFrom(x => x.PortalAccessRuleId))
                .ForMember(d => d.RoleId, s => s.MapFrom(x => x.RoleId));

            this.CreateMap<VodafoneController, ControllerDTO>();
            this.CreateMap<ControllerDTO, VodafoneController>();

            this.CreateMap<UserTan, TanDTO>()
                .ForMember(d => d.Code, s => s.MapFrom(x => x.Tan))
                .ForMember(d => d.Id, s => s.Ignore());

            this.CreateMap<TanDTO, UserTan>();

            this.CreateMap<Role, RoleDTO>();
            this.CreateMap<RoleDTO, Role>();

            this.CreateMap<Account, AccountDTO>()
                .ForMember(d => d.RegionText, o => o.MapFrom(x => x.RegionType == null ? null : x.RegionType.Name))
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address()
                {
                    Street = s.Street,
                    Zip = s.Zip,
                    City = s.City,
                    Nr = s.Nr
                }));

            this.CreateMap<Account, AccountHierarchy>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
             .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level))
             .ReverseMap();

            this.CreateMap<Account, AccountStatusDTO>();

            this.CreateMap<Account, AccountFitLevel>();

            this.CreateMap<AccountEposConfig, AccountEposDTO>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address()
                {
                    Street = s.Street,
                    Zip = s.Zip,
                    City = s.City,
                    Nr = s.Nr
                }))
                .ForMember(d => d.Tel, o => o.MapFrom(s => new AccountNDC()
                {
                    Cc = s.Cc,
                    Ndc = s.Ndc,
                    Sn = s.Sn
                }));

            this.CreateMap<PortalAccessRules, LinqPortalAccessFilterModel>();

            this.CreateMap<AccountEposDTO, AccountEposConfig>()
                .ForMember(s => s.Street, d => d.MapFrom(x => x.Address == null ? null : x.Address.Street))
                .ForMember(s => s.Zip, d => d.MapFrom(x => x.Address == null ? null : x.Address.Zip))
                .ForMember(s => s.City, d => d.MapFrom(x => x.Address == null ? null : x.Address.City))
                .ForMember(s => s.Nr, d => d.MapFrom(x => x.Address == null ? null : x.Address.Nr))
                .ForMember(s => s.Ndc, d => d.MapFrom(x => x.Tel == null ? null : x.Tel.Ndc))
                .ForMember(s => s.Cc, d => d.MapFrom(x => x.Tel == null ? null : x.Tel.Cc))
                .ForMember(s => s.Sn, d => d.MapFrom(x => x.Tel == null ? null : x.Tel.Sn));

            this.CreateMap<Account, AccountFilterResult>()
                .ForMember(d => d.RegionText, o => o.MapFrom(x => x.RegionType == null ? null : x.RegionType.Name))
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address()
                {
                    Street = s.Street,
                    Zip = s.Zip,
                    City = s.City,
                    Nr = s.Nr
                }));

            this.CreateMap<AccountDTO, AccountAddressDTO>();

            // Used for easily cloning User objects
            this.CreateMap<User, User>();

            this.CreateMap<AccountDTO, Account>()
                .ForMember(s => s.Street, d => d.MapFrom(x => x.Address.Street))
                .ForMember(s => s.Zip, d => d.MapFrom(x => x.Address.Zip))
                .ForMember(s => s.City, d => d.MapFrom(x => x.Address.City))
                .ForMember(s => s.Nr, d => d.MapFrom(x => x.Address.Nr));

            this.CreateMap<AccountDTO, DealerDTO>()
                .ForMember(s => s.FraudRules, d => d.MapFrom(x => x.Properties == null ? 0 : x.Properties.FraudRules))
                .ForMember(s => s.ConfigRules, d => d.MapFrom(x => x.Properties == null ? 0 : x.Properties.ConfigRules));


            this.CreateMap<AccountDTO, DealerBooking>();
            this.CreateMap<AccountDTO, Domain.Shared.Models.Address>();

            this.CreateMap<AccountPropertiesDTO, AccountProperties>();
            this.CreateMap<AccountProperties, AccountPropertiesDTO>();
            this.CreateMap<AccountPropertiesDTO, DealerBooking>();

            this.CreateMap<Session, SessionDTO>();
            this.CreateMap<SessionDTO, Session>();

            this.CreateMap<RoleDTO, Membership>()
                .ForMember(dest => dest.Role, opts => opts.MapFrom(src => src));

            this.CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.TypeId == 2 ?
                    new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())
                    {
                        src.Position.Name
                    }
                    : new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())))

                // .ForMember(d => d.RoleDTOs, opts => opts.MapFrom(src => src.Memberships.Select(m => m.Role)))
                .ForMember(d => d.Password, o => o.Ignore())
                //.ForMember(d => d.StatusText, o => o.MapFrom(x => x.StatusType == null ? null : x.StatusType.Name))
                .ForMember(d => d.StatusText, o => o.MapFrom(x => ((EUserStatus)x.StatusId).ToString()))
                .ForMember(d => d.TypeText, o => o.MapFrom(x => x.UserType == null ? null : x.UserType.Name))
                .ForMember(d => d.PositionText, o => o.MapFrom(x => x.Position == null ? null : x.Position.Name))
                .ForMember(d => d.SalutationText, o => o.MapFrom(x => x.Salutation == null ? null : x.Salutation.Name))
                .ForMember(d => d.PwTry, o => o.MapFrom(x => new PwTry()
                {
                    Count = x.PwTryCounter,
                    Blocked = x.PwTryBlocked,
                    BlockedTo = x.PwTryBlockedTime
                }));

            this.CreateMap<User, UserEditDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.TypeId == 2 ?
                    new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())
                    {
                        src.Position.Name
                    }
                    : new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())))
                .ForMember(d => d.RoleDTOs, opts => opts.MapFrom(src => src.Memberships.Select(m => m.Role)))
                .ForMember(d => d.Password, o => o.Ignore())
                .ForMember(d => d.StatusText, o => o.MapFrom(x => x.StatusType == null ? null : x.StatusType.Name))
                .ForMember(d => d.TypeText, o => o.MapFrom(x => x.UserType == null ? null : x.UserType.Name))
                .ForMember(d => d.PositionText, o => o.MapFrom(x => x.Position == null ? null : x.Position.Name))
                .ForMember(d => d.SalutationText, o => o.MapFrom(x => x.Salutation == null ? null : x.Salutation.Name))
                .ForMember(d => d.PwTry, o => o.MapFrom(x => new PwTry()
                {
                    Count = x.PwTryCounter,
                    Blocked = x.PwTryBlocked,
                    BlockedTo = x.PwTryBlockedTime
                }));

            this.CreateMap<UserEditDTO, UserDTO>()
                .ForMember(d => d.Roles, o => o.MapFrom(src => src.RoleDTOs.Where(x => x.Selected).Select(x => x.Name).ToList()));

            this.CreateMap<UserDTO, UserEditDTO>();

            this.CreateMap<User, UserStatusDTO>();
            this.CreateMap<UserRequestResponse, UserEditDTO>()
                .ForMember(d => d.RoleDTOs, o => o.MapFrom(src => src.Roles));

            this.CreateMap<UserEditDTO, UserRequestResponse>()
                .ForMember(d => d.Roles, o => o.MapFrom(src => src.RoleDTOs));

            this.CreateMap<MessageDTO, Message>().ReverseMap();

            this.CreateMap<MessageStatusDTO, MessageStatus>().ReverseMap();

            this.CreateMap<GroupDTO, Group>().ReverseMap();

            this.CreateMap<Group, LinqGroupFilterModel>();

            this.CreateMap<GroupMembershipDTO, GroupMembership>().ReverseMap();

            this.CreateMap<UserDTO, User>();

            // .ForMember(dest => dest.Memberships, opts => opts.MapFrom(src => src.Roles));
            this.CreateMap<UserPatchDTO, User>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Changed, o => o.MapFrom(x => DateTime.Now))
                .ForMember(d => d.Password, o => o.Ignore())
                .ForMember(d => d.PositionId, o => o.Ignore())
                .ForMember(d => d.TypeId, o => o.Ignore())
                .ForMember(d => d.Void, o => o.Ignore())
                .ForMember(d => d.Memberships, o => o.Ignore());

            // 2023-01-24 sm status enabled for BO
            // .ForMember(d => d.StatusId, o => o.Ignore());
            this.CreateMap<User, UserPatchDTO>()
                .ForMember(d => d.Password, o => o.Ignore());

            this.CreateMap<User, UserResetPasswordDTO>();

            this.CreateMap<UserDTO, UserLoginDTO>();

            this.CreateMap<RoleRequest, RoleDTO>()
                .ForMember(d => d.Label, o => o.MapFrom(src => src.Text))
                .ForMember(d => d.Description, o => o.MapFrom(src => src.Value));

            this.CreateMap<RoleDTO, RoleRequest>()
                .ForMember(d => d.Text, o => o.MapFrom(src => src.Label))
                .ForMember(d => d.Value, o => o.MapFrom(src => src.Description));

            this.CreateMap<User, UserSimpleDTO>();
            this.CreateMap<UserDTO, UserSimpleDTO>();

            this.CreateMap<AccessIp, AccessIpDTO>();
            this.CreateMap<AccessIpDTO, AccessIp>();

            this.CreateMap<AccessToken, AccessTokenDTO>();
            this.CreateMap<AccessTokenDTO, AccessToken>();

            this.CreateMap<UserSubstitution, UserSubstitutionDTO>();
            this.CreateMap<UserSubstitutionDTO, UserSubstitution>();

            this.CreateMap<ProfilePatchDTO, User>();
        }
    }
}
