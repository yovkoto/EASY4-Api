namespace Light.Easy.Web.AM.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;

    public interface IUserService : IReadWriteService<UserDTO>
    {
        Task AppendDealer(IHasDealer target);

        Task<UserLoginDTO> Login(UserLoginRequest model);

        Task<string> LoginDirect(UserLoginRequest model, string applicationKey, string ip);

        Task<SessionDTO> LoginComplete(Guid sessionId);

        Task<SessionDTO> Logout(Guid sessionId);

        Task<User> GetByUsername(string username);

        Task<IEnumerable<UserDTO>> GetByType(int typeId);

        Task<IEnumerable<UserDTO>> GetByVoid(string @void);

        Task<bool> Exists(Guid id);

        Task<UserLoginDTO> ChangePassword(UserChangePasswordRequest model, User entity = null, bool detailsNeeded = true);

        Task<UserLoginDTO> ChangeOwnPassword(UserChangePasswordRequest model);

        Task<UserDTO> ChangeStatus(UserChangeStatusRequest model);

        Task<bool> PasswordIsRepeated(string password);

        Task SetPenalties(User user);

        Task ActivateUser(UserActivationRequest model, string callerVoid = null);

        Task DeactivateUser(UserDeactivationRequest model, string callerVoid = null);

        Task<User> Add(string _void, UserRequiredFieldsRequest model);

        Task AssignToRole(User user, string role);

        Task UnassignFromRole(User user, string role);

        bool IsAllowedToAddAccounts(EasyPrincipal user);

        bool IsAllowedToAddUser(EasyPrincipal user, string toVoid);

        Task<UserStatusDTO> PatchStatus(string username, int statusId);

        Task PatchRoles(string username, IEnumerable<string> roles);

        Task<UserDTO> Patch(UserPatchDTO user);

        Task<UserDTO> PatchPassword(UserPatchDTO model);

        Task<UserResetPasswordDTO> ResetPassword(string username);

        Task<bool> UsernameReserved(string username);

        Task<UserStatusDTO> Exists(string username);

        Task ResetUser(UserResetDTO model, EUserStatus status);

        Task ResetUser(string username, EUserStatus status);

        Task ActivateSendMail(User user, EUserStatus status, Action<User> apply);

        Task<UserStatusDTO> ActivateSendMail(string username, EUserStatus status);

        Task<UserDTO> LoginAs(Guid sessionId, string requestVoidx, string targetVoidx);

        Task<IEnumerable<UserDTO>> GetTargets(Guid sessionId, string needle = "");

        Task<UserFilterResponse> Filter(IPrincipal principal, UserFilterCriteria model);

        Task<IEnumerable<ListBase<int>>> GetPositions();

        Task<IEnumerable<ListBase<int>>> GetStatuses();

        Task<IEnumerable<ListBase<int>>> GetUserTypes();

        Task<IEnumerable<ListBase<int>>> GetSalutations();

        Task<IEnumerable<ListBase<string>>> GetRoles();

        Task<IEnumerable<ListBaseDescFlag<Guid>>> GetRoles(ERoleRight right);

        Task<IEnumerable<ListBase<string>>> GetRegions();

        Task<IEnumerable<ListBase<int>>> GetOrderStatuses();

        Task<IEnumerable<T>> GetCast<T>()
            where T : class;

        Task RemoveByUsername(string username);

        Task RemoveSoftByUsername(string username);

        Task<IEnumerable<RoleDTO>> GetUsersSelectableRoles(UserDTO user);

        Task<UserDTO> ApplyProperties(PropertyMapperModel model);

        Task<Guid> GetIdByUsername(string username);

        Task<LinqFilterResponse> LinqFilter(IPrincipal principal, UserFilterCriteria model);

        Task ApplyGdpr();

        Task<Guid> GetUserIdBySessionId(Guid sessionId);

        Task MaskInformationForOldUsers();

        bool CheckPenalties(User user);

        Task<int> UpdateUserUnlockDateByEmail(string email, DateTime timestamp);

        Task SendEmailNotifications(Dictionary<EEmailNotificationType, IEnumerable<string>> sentEmailNotifications);
    }
}
