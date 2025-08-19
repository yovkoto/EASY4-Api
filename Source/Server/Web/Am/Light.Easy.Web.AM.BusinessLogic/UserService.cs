namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Utils.Password;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Domain.Email;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;
    using Light.Easy.Web.Log.Domain.Models;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Shop.Domain.Types;

    public class UserService : IUserService
    {
        private readonly IUserRepository mainRepository;
        private readonly IAccountService accountService;
        private readonly ISessionService sessionService;
        private readonly IRoleRepository roleRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly IBus bus;
        private readonly ILogger<UserService> logger;
        private readonly IAccessIpService ipService;
        private readonly IApplicationTypeRepository typeRepository;
        private readonly IGroupMembershipService groupMembershipService;

        public UserService(
            IUserRepository userRepository,
            IAccountService accountService,
            ISessionService sessionService,
            IRoleRepository roleRepository,
            IMembershipRepository membershipRepository,
            IBus bus,
            ILogger<UserService> logger,
            IAccessIpService ipService,
            IApplicationTypeRepository typeRepository,
            IGroupMembershipService groupMembershipService)
        {
            this.mainRepository = userRepository;
            this.accountService = accountService;
            this.sessionService = sessionService;
            this.roleRepository = roleRepository;
            this.membershipRepository = membershipRepository;
            this.bus = bus;
            this.logger = logger;
            this.ipService = ipService;
            this.typeRepository = typeRepository;
            this.groupMembershipService = groupMembershipService;
        }

        public async Task<UserDTO> Add(UserDTO model)
        {
            var userEntity = MappingProfile.MapperInstance.Map<User>(model);

            if (!model.PasswordPreserve.HasValue || !model.PasswordPreserve.Value)
            {
                userEntity.Password = PasswordManager.GenerateHash();
            }

            if (userEntity.PositionId == (int)EUserPosition.undefined)
            {
                userEntity.PositionId = (int)EUserPosition.na;
            }

            if (model.TypeId == (int)EUserType.vodafone)
            {
                // vf needs a controller id
                // v.g. 20230511 we have decided we will allow null ui and be
                // if (string.IsNullOrEmpty(model.ControllerId))
                //    throw new EasyException(ErrorCodes.Container.Am.ControllerIdMissing);

                // vf needs manager id
                if (!model.ManagerId.HasValue)
                {
                    throw new EasyException(ErrorCodes.Container.Am.ManagerNotSet);
                }
            }
            else if (model.TypeId == (int)EUserType.dealer)
            {
                // void should be valid - e.g. numeric 8
                if (!VodafoneUsername.IsValidVoid(model.Void))
                {
                    throw new EasyException(ErrorCodes.Container.Am.VoidNotValid);
                }

                // void should be present
                if (!await this.accountService.Exists(model.Void))
                {
                    throw new EasyException(ErrorCodes.Container.Am.VoidDoesNotExists);
                }

                userEntity.Username = await this.GetNextUsername(model.Void);
            }

            // default status
            if (userEntity.Status == EUserStatus.undefined)
            {
                userEntity.Status = EUserStatus.@new;
            }

            if (model.TypeId == (int)EUserType.vodafone || model.TypeId == (int)EUserType.admin)
            {
                if (await this.UsernameReserved(model.Username))
                {
                    throw new EasyException(ErrorCodes.Container.Am.UsernameExists);
                }
            }

            // v.g. skipped since 20230418
            // if (model.Roles == null || model.Roles.Count() == 0)
            // {
            //    // 2023-04-10 sm => vf user can have position only
            //    if(model.TypeId != (int)EUserType.vodafone)
            //        throw new EasyException(ErrorCodes.Container.Am.RolesNotSet);
            // }

            userEntity.Created = DateTime.Now;
            userEntity.UnlockDate = DateTime.Now;

            var user = await this.mainRepository.Add(userEntity);

            await this.membershipRepository.AddRolesToUser(user.Id, model.Roles);

            if (model.AutoActivate == true)
            {
                await this.ActivateSendMail(user.Username, EUserStatus.@new);
            }

            return MappingProfile.MapperInstance.Map<UserDTO>(user);
        }

        public async Task<IEnumerable<UserDTO>> AddRange(IEnumerable<UserDTO> models)
        {
            var userEntities = MappingProfile.MapperInstance.Map<IEnumerable<UserDTO>, IEnumerable<User>>(models);

            var users = await this.mainRepository.AddRange(userEntities);

            return models;
        }

        public async Task<IEnumerable<UserDTO>> GetByVoid(string @void) => await this.mainRepository.Query().Where(x => x.Void == @void && x.StatusId != (int)EUserStatus.inactive)
            .Include(x => x.Memberships)
            .ThenInclude(m => m.Role)
            .Select(x => MappingProfile.MapperInstance.Map<UserDTO>(x))
            .ToListAsync();

        public async Task<UserLoginDTO> ChangeOwnPassword(UserChangePasswordRequest model)
        {
            var entity = await this.GetByUsername(model.Username);

            if (!PasswordManager.ValidatePassword(model.Password, entity.Password))
            {
                throw new EasyException(ErrorCodes.Container.Am.PasswordWrong);
            }

            var clone = MappingProfile.MapperInstance.Map<User>(entity);

            var userDTO = await this.ChangePassword(model, entity, false);

            await this.mainRepository.SaveUserPasswordHistory(clone);

            return userDTO;
        }

        public async Task<UserDTO> ApplyProperties(PropertyMapperModel model)
        {
            var a = await this.GetByUsername(model.Id.ToString());

            a.ApplyPropertyModel(model);

            await this.mainRepository.Update(a);

            return MappingProfile.MapperInstance.Map<UserDTO>(a);
        }

        public async Task<UserLoginDTO> ChangePassword(
            UserChangePasswordRequest model,
            User entity = null,
            bool detailsNeeded = true)
        {
            Guid sessionId = Guid.Empty;

            if (model.Details == null && detailsNeeded)
            {
                throw new EasyException(ErrorCodes.Container.Am.DetailsMissing);
            }

            if (model.PasswordNew != model.PasswordRepeat)
            {
                throw new EasyException(ErrorCodes.Container.Am.PasswordsDoNotMatch);
            }

            if (await this.PasswordIsRepeated(model.PasswordNew))
            {
                throw new EasyException(ErrorCodes.Container.Am.PasswordIsRepeated);
            }

            entity ??= await this.GetByUsername(model.Username);

            if (entity.Status != EUserStatus.@new
                && entity.Status != EUserStatus.active
                && entity.Status != EUserStatus.resetPassword
                && entity.Status != EUserStatus.passwordExpired)
            {
                throw new EasyException(ErrorCodes.Container.Am.ChangePasswordForbidden);
            }

            if (entity.Status == EUserStatus.resetPassword)
            {
                if (!PasswordManager.ValidatePassword(model.Password, entity.Password))
                {
                    this.logger.LogInformation("Model: " + JsonConvert.SerializeObject(model));
                    throw new EasyException(ErrorCodes.Container.Am.OldPasswordMissmatch);
                }

                var sess = await this.sessionService.Start(new SessionDTO() { UserId = entity.Id }, (e) =>
                {
                    e.ClientBrowser = model.Details.Browser;
                    e.ClientIp = model.Details.Ip;
                });

                sessionId = sess.Id;
            }

            entity.Password = PasswordManager.CreateHash(model.PasswordNew);
            entity.PwChangedDate = DateTime.Now;
            entity.Status = EUserStatus.active;

            await this.mainRepository.Update(entity);

            var dto = MappingProfile.MapperInstance.Map<UserDTO>(entity);

            var res = MappingProfile.MapperInstance.Map<UserLoginDTO>(dto);

            if (entity.Type == Easy.Domain.Common.Enums.EUserType.dealer)
            {
                res.Dealer = await this.accountService.GetDealer(entity.Void);
            }

            res.SessionId = sessionId;

            return res;
        }

        public async Task<UserDTO> ChangeStatus(UserChangeStatusRequest model)
        {
            var entity = await this.GetByUsername(model.Username);
            entity.StatusId = model.StatusId;
            await this.mainRepository.Update(entity);
            return MappingProfile.MapperInstance.Map<UserDTO>(entity);
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<bool> Exists(Guid id) =>
            await this.mainRepository.Query().AsNoTracking().AnyAsync(x => x.Id == id);

        public async Task<IEnumerable<UserDTO>> Get()
        {
            var users = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<User>, IEnumerable<UserDTO>>(users);
        }

        public async Task<IEnumerable<UserDTO>> GetByType(int typeId) =>
            MappingProfile.MapperInstance.Map<IEnumerable<User>, IEnumerable<UserDTO>>(await this.mainRepository.Query().Where(x => x.TypeId == typeId).ToListAsync());

        public async Task<UserDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var keys = keyValues
                .Where(x => x != null)
                .Select(x => Guid.Parse(x.ToString()))
                .ToList();

            var user = await this.mainRepository.Query()
                .Include(u => u.Position)
                .Include(u => u.Memberships)
                    .ThenInclude(m => m.Role)
                .FirstOrDefaultAsync(u => keys.Contains(u.Id));

            if (user == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            return MappingProfile.MapperInstance.Map<UserDTO>(user);
        }

        public async Task<User> GetByUsername(string username)
        {
            var user = await this.mainRepository.Query()
                .Include(u => u.Position)
                .Include(u => u.Salutation)
                .Include(u => u.Memberships)
                    .ThenInclude(m => m.Role)
                .FirstOrDefaultAsync(x => x.Username == username);

            return user ?? throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
        }

        public async Task<User> GetById(Guid id)
        {
            var user = await this.mainRepository.Query()
                .Include(u => u.Position)
                .Include(u => u.Salutation)
                .Include(u => u.Memberships)
                    .ThenInclude(m => m.Role)
                .FirstOrDefaultAsync(x => x.Id == id);

            return user ?? throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
        }

        public bool IsAllowedToAddAccounts(EasyPrincipal user)
            => user.IsInRole(Roles.PortalAdministrator);

        public bool IsAllowedToAddUser(EasyPrincipal user, string toVoid)
            => user.IsInRole(Roles.PortalAdministrator) || (user.IsInRole(Roles.UserManager) && user.VoId == toVoid);

        public async Task Remove(UserDTO model)
        {
            var user = MappingProfile.MapperInstance.Map<User>(model);
            await this.mainRepository.Remove(user);
        }

        public async Task RemoveByUsername(string username)
        {
            var user = await this.GetByUsername(username);
            await this.RemoveByKey(user.Id);
        }

        public async Task RemoveSoftByUsername(string username)
        {
            UserDTO userDTO = new UserDTO();
            userDTO.Username = username;
            var dateDeleted = DateTime.Now;
            userDTO.Firstname = "Gelöscht am: " + dateDeleted.ToString(Defaults.DateUI);
            userDTO.Surname = "Gelöscht am: " + dateDeleted.ToString(Defaults.DateUI);
            userDTO.Mobile = "Gelöscht am: " + dateDeleted.ToString(Defaults.DateUI);
            userDTO.Email = "Gelöscht am: " + dateDeleted.ToString(Defaults.DateUI);
            userDTO.StatusId = (int)EUserStatus.inactive;

            await this.Update(userDTO);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var user = await this.mainRepository.GetByKey(keyValues);

            if (user == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            await this.mainRepository.Remove(user);
        }

        public async Task Update(UserDTO model)
        {
            var originalUser = string.IsNullOrEmpty(model.Username) ?
                await this.GetById(model.Id) : await this.GetByUsername(model.Username);

            if (originalUser == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            var newUser = MappingProfile.MapperInstance.Map<User>(model);

            // preserve some important fields that are not managed by e3.ui
            if (newUser.Status == EUserStatus.undefined)
            {
                newUser.Status = originalUser.Status;
            }

            foreach (var role in model.Roles ??= new List<string>())
            {
                if (role == Roles.TemoShopManager)
                {
                    await this.AssignToRole(originalUser, Roles.Temo.Dealer);
                }
                else
                {
                    await this.AssignToRole(originalUser, role);
                }
            }

            var toremove = originalUser.Memberships.Where(x => Roles.SelectableRoles.Contains(x.Role.Name)).Select(x => x.Role.Name).Where(x => !model.Roles.Contains(x)).ToList();

            foreach (var r in toremove)
            {
                if (r == Roles.TemoShopManager)
                {
                    await this.UnassignFromRole(originalUser, Roles.Temo.Dealer);
                }
                else
                {
                    await this.UnassignFromRole(originalUser, r);
                }
            }

            await this.mainRepository.Update(originalUser, newUser, typeof(UserRequestResponse));
        }

        /// <summary>
        /// This method will be temporarylly in the code since we need to sync between e3 and e4
        /// if Roles = null then no changes will be made to the membership otherweise the new will
        /// be applied
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<UserDTO> Patch(UserPatchDTO model)
        {
            var u = await this.GetByUsername(model.Username);

            MappingProfile.MapperInstance.Map<UserPatchDTO, User>(model, u);

            if (string.IsNullOrEmpty(model.Password))
            {
            }

            await this.mainRepository.Update(u);

            if (model.Roles != null)
            {
                await this.membershipRepository.Clear(u.Id);

                await this.membershipRepository.AddRolesToUser(u.Id, model.Roles);
            }

            if (model.StatusId == (int)EUserStatus.@new)
            {
                await this.ActivateSendMail(model.Username, EUserStatus.@new);
            }

            return MappingProfile.MapperInstance.Map<User, UserDTO>(u);
        }

        public async Task<UserDTO> PatchPassword(UserPatchDTO model)
        {
            var u = await this.GetByUsername(model.Username);

            if (string.IsNullOrEmpty(model.Password))
            {
                throw new EasyException(ErrorCodes.Container.Am.PasswordEmpty);
            }

            u.Password = PasswordManager.CreateHash(model.Password);
            u.PwChangedDate = DateTime.Now;

            await this.mainRepository.Update(u);

            return MappingProfile.MapperInstance.Map<User, UserDTO>(u);
        }

        public async Task<int> UpdateUserUnlockDateByEmail(string email, DateTime timestamp)
        {
            var users = await this.mainRepository.Query()
                .Where(x => x.Email == email)
                .ToListAsync();

            if (!users.Any())
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            foreach (var user in users)
            {
                user.UnlockDate = timestamp;  // Update UnlockDate for each user
            }

            await this.mainRepository.UpdateRange(users);  // Save all updates at once

            return users.Count;  // Return number of updated rows
        }

        public async Task PatchRoles(string username, IEnumerable<string> roles)
        {
            var u = await this.GetByUsername(username);

            var toremove = u.Memberships.Select(x => x.Role.Name).Where(x => !roles.Contains(x)).ToList();

            var toadd = roles.Where(x => !u.Memberships.Select(x => x.Role.Name).Contains(x)).ToList();

            foreach (var r in toremove)
            {
                await this.UnassignFromRole(u, r);
            }

            foreach (var r in toadd)
            {
                await this.AssignToRole(u, r);
            }
        }

        public async Task<UserStatusDTO> PatchStatus(string username, int statusId)
        {
            var u = await this.GetByUsername(username);

            u.StatusId = statusId;
            u.Changed = DateTime.Now;

            await this.mainRepository.Update(u);

            return MappingProfile.MapperInstance.Map<User, UserStatusDTO>(u);
        }

        public async Task<bool> UsernameReserved(string username) => (await this.mainRepository.Query().Where(x => x.Username == username).Select(x => x.Username).ToListAsync()).Count() > 0;

        public async Task<UserStatusDTO> Exists(string username) => MappingProfile.MapperInstance.Map<User, UserStatusDTO>(await this.GetByUsername(username));

        public async Task<UserResetPasswordDTO> ResetPassword(string username)
        {
            var u = await this.GetByUsername(username);

            if (u.Status != EUserStatus.inactive && u.Status != EUserStatus.blockedManual && u.Status != EUserStatus.blockedFraud)
            {
                // set some necesserry fields
                u.Changed = DateTime.Now;
                u.Password = Defaults.DefaultPassword;
                u.Status = EUserStatus.resetPassword;

                await this.mainRepository.Update(u);
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Am.UserStatusError);
            }

            // 2023-03-06 sm disabeld, first TAN
            // await this.ActivateSendMail(u, EUserStatus.resetPassword);
            return MappingProfile.MapperInstance.Map<User, UserResetPasswordDTO>(u);
        }

        public async Task<string> LoginDirect(UserLoginRequest model, string applicationKey, string ip)
        {
            // No need for null check because GetByUserName will throw EasyException if user does not exist
            var user = await this.GetByUsername(model.Username);

            var accessIp = await this.ipService.GetByIp(ip);

            if (accessIp.UserId != user.Id)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserDoesNotMatchIp, "User does not match the ip address");
            }

            var applicationType = await this.typeRepository
                .Query()
                .FirstOrDefaultAsync(a => a.Key == applicationKey)
                ?? throw new EasyException(ErrorCodes.Container.Am.ApplicationTypeNotFound, "Application type was not found");

            if (accessIp.ApplicationId != applicationType.Id)
            {
                throw new EasyException(ErrorCodes.Container.Am.AppTypeDoesNotMatchIp, "Application type does not match the one in ip");
            }

            await this.ExecutePreLoginChecks(user, model.Password);

            var dealer = await this.accountService.GetDealer(user.Void);
            if (dealer == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.DealerNotFound);
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, user.Username),
                new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                new Claim(EasyClaimTypes.Dealer.Void, dealer.Void),
                new Claim(EasyClaimTypes.Dealer.Vpkn, dealer.Vpkn),
                new Claim(EasyClaimTypes.Dealer.FnVoid, dealer.Fnvoid),
            };

            foreach (var role in user.Memberships.Select(x => x.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }

            var principal = EasyPrincipal.GetNew(claims);

            return EasyPrincipal.GetToken(principal);
        }

        // todo: (sm 2023-01-01) -> operationContext
        public async Task<UserLoginDTO> Login(UserLoginRequest model)
        {
            var user = await this.GetByUsername(model.Username);

            if (model.Details == null)
            {
                throw new Exception(ErrorCodes.Container.Am.DetailsMissing);
            }

            await this.ExecutePreLoginChecks(user, model.Password);

            if (user.PwChangedDate.HasValue && (DateTime.Now.Date - user.PwChangedDate.Value.Date).TotalDays > Defaults.PasswordLifeTime)
            {
                user.Status = EUserStatus.passwordExpired;
            }

            var res = MappingProfile.MapperInstance.Map<UserLoginDTO>(MappingProfile.MapperInstance.Map<UserDTO>(user));

            await this.mainRepository.Update(user);

            if (user.Type == Easy.Domain.Common.Enums.EUserType.dealer)
            {
                res.Dealer = await this.accountService.GetDealer(res.Void);
                this.ApplyFraud(res);
            }

            // if vodafone = 2, or admin = 3 fetch groups by username, since VBusers don't have voids
            var groups = await this.groupMembershipService.GetByVoid(user.Type == Easy.Domain.Common.Enums.EUserType.dealer ? res.Void : res.Username);

            if (groups.Any())
            {
                res.VoidGroups = string.Join(";", groups.Select(x => x.GroupId));
                res.VoidGroups += ";" + ((int)EUserGroupType.Broadcast).ToString();
            }
            else
            {
                res.VoidGroups = ((int)EUserGroupType.Broadcast).ToString();
            }

            var sess = await this.sessionService.Start(new SessionDTO() { UserId = user.Id }, (e) =>
            {
                e.ClientBrowser = model.Details.Browser;
                e.ClientIp = model.Details.Ip;
            });

            res.SessionId = sess.Id;
            res.IsSuperuser = user.IsSuperuser;

            return res;
        }

        public async Task<SessionDTO> LoginComplete(Guid sessionId) => await this.sessionService.Complete(sessionId);

        public async Task<SessionDTO> Logout(Guid sessionId) => await this.sessionService.Finish(sessionId);

        public async Task AppendDealer(IHasDealer target)
        {
            target.Dealer = await this.accountService.GetDealer(target.GetVoid());
        }

        public async Task SetPenalties(User user)
        {
            user.PwTryCounter++;

            if (PasswordPenalties.Penalties.ContainsKey(user.PwTryCounter))
            {
                user.PwTryBlocked = (int)PasswordPenalties.Penalties[user.PwTryCounter].TotalSeconds;

                user.PwTryBlockedTime = DateTime.Now + PasswordPenalties.Penalties[user.PwTryCounter];
            }
            else if (user.PwTryCounter >= 8)
            {
                if (user.Status == EUserStatus.blockedPw)
                {
                    return;
                }

                user.Status = EUserStatus.blockedPw;
            }

            await this.mainRepository.Update(user);
        }

        public bool CheckPenalties(User user)
        {
            if (user.PwTryBlockedTime.HasValue)
            {
                if (user.PwTryBlockedTime.Value > DateTime.Now)
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<bool> PasswordIsRepeated(string password) =>
            await this.mainRepository.PasswordIsRepeated(PasswordManager.CreateHash(password));

        public async Task ActivateUser(UserActivationRequest model, string callerVoid = null)
        {
            if (callerVoid != null && callerVoid != model.Void)
            {
                throw new EasyException(ErrorCodes.Container.Am.ModifyUsersInVoidForbidden);
            }

            var user = model.Username != null ? await this.GetByUsername(model.Username) : await this.Add(model.Void, model.UserInfo);

            if (user.Status == EUserStatus.@new || user.Status == EUserStatus.undefined)
            {
                await this.ActivateSendMail(user, EUserStatus.active);
            }

            else if (user.Status == EUserStatus.active)
            {
                return;
            }

            else
            {
                user.Status = EUserStatus.active;
                await this.AssignToRole(user, Roles.E3User);
            }

            await this.mainRepository.Update(user);
        }

        public async Task DeactivateUser(UserDeactivationRequest model, string callerVoid = null)
        {
            if (callerVoid != null && callerVoid != model.Void)
            {
                throw new EasyException(ErrorCodes.Container.Am.ModifyUsersInVoidForbidden);
            }

            var user = await this.GetByUsername(model.Username);
            if (user.Status == EUserStatus.blockedManual)
            {
                return;
            }

            user.Status = EUserStatus.blockedManual;

            await this.UnassignFromRole(user, Roles.E3User);
            await this.mainRepository.Update(user);
        }

        // Unassignes user from a role but does not save changes in the database. Use in combination with db.SaveChanges
        public async Task UnassignFromRole(User user, string role)
        {
            var membership = user.Memberships
                .FirstOrDefault(m => m.Role.Name == role);

            if (membership != null)
            {
                user.Memberships.Remove(membership);
                await this.membershipRepository.Remove(membership);
            }
        }

        // Assignes user to a role but does not save changes in the database. Use in combination with db.SaveChanges
        public async Task AssignToRole(User user, string role)
        {
            var guid = Guid.NewGuid();

            Role roleEntity = null;

            if (Guid.TryParse(role, out guid))
            {
                roleEntity = await this.roleRepository
                        .Query()
                        .FirstOrDefaultAsync(r => r.Id == guid);
            }
            else
            {
                var a = await this.roleRepository
                        .Query().ToListAsync();
                roleEntity = await this.roleRepository
                        .Query()
                        .FirstOrDefaultAsync(r => r.Name == role);

                if (roleEntity == null)
                {
                    // 2023-04-12 sm -> maybe positions so continue without exception
                    return;
                }
            }

            var alreadyAssignedToRole = user.Memberships.Any(m => m.RoleId == roleEntity.Id);

            if (!alreadyAssignedToRole)
            {
                await this.membershipRepository.Add(new Membership
                {
                    UserId = user.Id,
                    RoleId = roleEntity.Id,
                });
            }
        }

        public async Task<UserStatusDTO> ActivateSendMail(string username, EUserStatus status)
        {
            var user = await this.GetByUsername(username);

            await this.ActivateSendMail(user, status);

            return MappingProfile.MapperInstance.Map<User, UserStatusDTO>(user);
        }

        public async Task ActivateSendMail(
            User user,
            EUserStatus status,
            Action<User> apply = null)
        {
            var password = PasswordManager.GeneratePassword();

            user.Password = PasswordManager.CreateHash(password);
            user.Status = status;
            user.Changed = user.PwChangedDate = DateTime.Now;

            apply?.Invoke(user);

            var e3RoleAssigned = await this.membershipRepository
                .Query()
                .Include(m => m.Role)
                .AnyAsync(m => m.UserId == user.Id && m.Role.Name == Roles.E3User);

            if (!e3RoleAssigned)
            {
                await this.AssignToRole(user, Roles.E3User);
            }

            await this.mainRepository.Update(user);

            var bridge = this.bus.CreateRequestClient<IBridgeEmailRequest>();

            try
            {
                using var request = bridge.Create(new
                {
                    Model = new List<Bridge.Domain.Model.Email>
                    {
                        new Bridge.Domain.Model.Email
                        {
                            Properties = new Dictionary<string, string>
                            {
                                { "Firstname", user.Firstname ?? Constants.General.NA },
                                { "Surname", user.Surname ?? Constants.General.NA },
                                { "Username", user.Username ?? Constants.General.NA },
                                { "Password", password },
                                { "Link", Links.Prod }
                            },
                            Template = status == EUserStatus.resetPassword ? TemplateNames.ResetPassword : TemplateNames.Welcome,
                            Target = user.Email
                        }
                    }
                });

                // todo: (sm 2022-01-01)-> validate response
                var response = await request.GetResponse<IBridgeResponse>();
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Container.Am.ActivationMailFailed, e);
            }
        }

        public async Task ResetUser(UserResetDTO model, EUserStatus status)
        {
            var u = await this.GetByUsername(model.Username);

            await this.ActivateSendMail(u, status, (u) =>
            {
                if (!string.IsNullOrEmpty(model.Email))
                {
                    u.Email = model.Email;
                }

                if (!string.IsNullOrEmpty(model.Mobile))
                {
                    u.Mobile = model.Mobile;
                }
            });
        }

        /*
            await this.GetByUsername(model.Username)
                .ContinueWith(x => this.ActivateSendMail(x.Result, status, (u) => {
                    if (!string.IsNullOrEmpty(model.Email))
                    {
                        u.Email = model.Email;
                    }
                    if (!string.IsNullOrEmpty(model.Mobile))
                    {
                        u.Email = model.Mobile;
                    }
                }));
        */
        public async Task ResetUser(string username, EUserStatus status) =>
            await this.GetByUsername(username)
                .ContinueWith(x => this.ActivateSendMail(x.Result, status));

        public async Task<User> Add(string @void, UserRequiredFieldsRequest model)
        {
            if (model == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.ModelNotProvided);
            }

            var nextUsername = await this.GetNextUsername(@void);

            return await this.mainRepository.AddFirstLogin(nextUsername, @void, model.FirstName, model.Email, model.Mobile);
        }

        public async Task<string> GetNextUsername(string @void)
        {
            var username = await this.mainRepository
                .Query()
                .Where(u => u.Void == @void)
                .OrderByDescending(x => x.Username)
                .Select(u => u.Username)
                .FirstOrDefaultAsync();

            return VodafoneUsername.Parse(username == null ? @void : username).Next();
        }

        public async Task<UserDTO> LoginAs(Guid sessionId, string requestUsername, string targetUsername)
        {
            var session = await this.sessionService.GetByKeyAsSession(sessionId);

            var requestUser = await this.mainRepository.Query()
                .Where(u => u.Id == session.UserId && u.Username == requestUsername)
                .FirstOrDefaultAsync();

            if (requestUser == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            if (requestUser.IsSuperuser == null || requestUser.IsSuperuser == false)
            {
                throw new EasyException(ErrorCodes.Container.Am.SuperUserActionsForbidden);
            }

            var targetUser = await this.GetByUsername(targetUsername);

            session.UserIdAs = targetUser.Id;
            await this.sessionService.Update(session);

            return MappingProfile.MapperInstance.Map<UserDTO>(targetUser);
        }

        public async Task<IEnumerable<UserDTO>> GetTargets(Guid sessionId, string needle = null)
        {
            var session = await this.sessionService.GetByKey(sessionId);

            var requestUser = await this.mainRepository.Query()
                .Where(u => u.Id == session.UserId)
                .FirstOrDefaultAsync();

            if (requestUser == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            if (requestUser.IsSuperuser == null || requestUser.IsSuperuser == false)
            {
                throw new EasyException(ErrorCodes.Container.Am.SuperUserActionsForbidden);
            }

            IEnumerable<User> users = new List<User>();

            if (requestUser.Type == EUserType.admin)
            {
                users = await this.FilterTargetsByNeedle(needle ?? string.Empty);
            }
            else if (requestUser.Type == EUserType.dealer)
            {
                users = await this.FilterTargetsByAccountLevel(requestUser.Void);
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Am.SuperUserActionsForbidden);
            }

            return MappingProfile.MapperInstance.Map<IEnumerable<User>, IEnumerable<UserDTO>>(users);
        }

        private async Task<IEnumerable<User>> FilterTargetsByNeedle(string needle)
        {
            var timeBorder = DateTime.Now - TimeSpan.FromDays(Defaults.PasswordLifeTime);

            return await this.mainRepository.Query()
                       .Where(u => u.Username.Contains(needle) &&
                            u.StatusId == (int)EUserStatus.active &&
                            u.PwChangedDate != null &&
                            u.PwChangedDate.Value > timeBorder)
                       .Include(u => u.Position)
                       .Include(u => u.Memberships)
                       .ToListAsync();
        }

        private async Task<IEnumerable<User>> FilterTargetsByAccountLevel(string userVoid)
        {
            var accountLevel = await this.accountService.GetAccountLevel(userVoid);
            var filteredVoids = this.accountService.FilterByLevel(accountLevel).Select(a => a.Id);
            var timeBorder = DateTime.Now - TimeSpan.FromDays(Defaults.PasswordLifeTime);

            return await this.mainRepository.Query()
                        .Where(u => filteredVoids.Contains(u.Void) &&
                            u.StatusId == (int)EUserStatus.active &&
                            u.PwChangedDate != null &&
                            u.PwChangedDate.Value > timeBorder)
                        .Include(u => u.Position)
                        .Include(u => u.Memberships)
                        .ToListAsync();
        }

        public async Task<UserFilterResponse> Filter(IPrincipal principal, UserFilterCriteria model) => await this.mainRepository
            .Filter(principal, model)
            .ContinueWith(x => this.PrepareFilterData(x.Result).Result);

        private void ApplyFraud(UserLoginDTO user)
        {
            var rules = (EFraudRules)user.Dealer.FraudRules;

            if (user.UserConfig != null)
            {
                // 2024-02-14 sm: overwrite account settings.
                if (user.UserConfig.FraudRules.HasValue)
                {
                    rules = (EFraudRules)user.UserConfig.FraudRules;
                }

                // 2024-02-27 sm: overwrite account settings.
                if (user.UserConfig.DigitalSignAllowed.HasValue)
                {
                    user.Dealer.Account.Properties.DigitalSignAllowed = user.UserConfig.DigitalSignAllowed.Value;
                }
            }

            if (user.Roles != null && user.Roles.Contains(Roles.Admin.EasyCustomerLogin))
            {
                rules |= EFraudRules.Skip;
            }

            // not set manually over fraudRules
            if (user.Dealer.Account.Properties.TanAuthExCustomer
                && !rules.HasFlag(EFraudRules.Skip)
                && !rules.HasFlag(EFraudRules.MtanOtelo)
                && !rules.HasFlag(EFraudRules.MtanVodafone)
                && !rules.HasFlag(EFraudRules.MtanVodafoneBusiness))
            {
                rules |= EFraudRules.MtanOtelo;
                rules |= EFraudRules.MtanVodafone;
                rules |= EFraudRules.MtanVodafoneBusiness;
            }

            // not set manually over fraudRules
            if (user.Dealer.Account.Properties.CustomerLoginNoPass
                && !rules.HasFlag(EFraudRules.Skip)
                && !rules.HasFlag(EFraudRules.Vf)
                && !rules.HasFlag(EFraudRules.Vfb)
                && !rules.HasFlag(EFraudRules.Otelo))
            {
                rules |= EFraudRules.Vf;
                rules |= EFraudRules.Vfb;
                rules |= EFraudRules.Otelo;
            }

            user.Dealer.FraudRules = (int)rules;

            this.logger.LogInformation($"Fraud rules for {user.Username} - {user.Dealer.FraudRules}");
        }

        private async Task<UserFilterResponse> PrepareFilterData(UserFilterResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            var u = await this.mainRepository.Query()
                .AsNoTracking()
                .Include(u => u.Position)
                .Include(u => u.UserType)
                .Include(u => u.StatusType)
                .Include(u => u.Salutation)
                .Include(u => u.Memberships)
                    .ThenInclude(m => m.Role)
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            model.Users = u
                .Select(x => MappingProfile.MapperInstance.Map<User, UserDTO>(x))
                .ToList();

            // append status code for acount
            model.Users.ForEach(x =>
            {
                x.Mobile = MsisdnHelper.ToGermanMsisdn(x.Mobile);

                if (x.TypeId == (int)EUserType.dealer)
                {
                    x.Account = new AccountDTO()
                    {
                        StatusCode = model.TempSet.Where(y => y.Id == x.Id).First().StatusCode
                    };
                }
            });

            return model;
        }

        public async Task<IEnumerable<RoleDTO>> GetUsersSelectableRoles(UserDTO user)
        {
            var roles = await this.roleRepository
                .Query()
                .AsNoTracking()
                .Where(r => Roles.SelectableRoles.Contains(r.Name))
                .Select(r => MappingProfile.MapperInstance.Map<RoleDTO>(r))
                .ToListAsync();

            roles.ForEach(r => r.Selected = user.Roles.Any(ur => ur == r.Name));

            return roles;
        }

        public async Task<IEnumerable<ListBase<string>>> GetRoles() => (await this.mainRepository.GetTypes<Role>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBaseDescFlag<Guid>>> GetRoles(ERoleRight right)
        {
            var all = await this.mainRepository.GetTypes<Role>();

            all = all.Where(x => (right & x.Rights) == right).ToList();

            return all.Select(x => x.ToListAm()).ToList();
        }

        public async Task<IEnumerable<ListBase<string>>> GetRegions() => (await this.mainRepository.GetTypes<AccountRegionType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBase<int>>> GetPositions() => (await this.mainRepository.GetTypes<UserPositionType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBase<int>>> GetStatuses() => (await this.mainRepository.GetTypes<UserStatusType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBase<int>>> GetUserTypes() => (await this.mainRepository.GetTypes<UserType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBase<int>>> GetSalutations() => (await this.mainRepository.GetTypes<SalutationType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<ListBase<int>>> GetOrderStatuses() => (await this.mainRepository.GetTypes<OrderStatusType>()).Select(x => x.ToListBase()).ToList();

        public async Task<IEnumerable<T>> GetCast<T>()
            where T : class
            => MappingProfile.MapperInstance.Map<IEnumerable<User>, IEnumerable<T>>(await this.mainRepository.Get());

        public async Task<Guid> GetIdByUsername(string username)
        {
            var user = await this.mainRepository
                .Query()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound, "User was not found");
            }

            return user.Id;
        }

        public async Task<LinqFilterResponse> LinqFilter(IPrincipal principal, UserFilterCriteria model)
        {
            return await this.mainRepository.LinqFilter(principal, model);
        }

        public async Task ApplyGdpr()
        {
            await this.mainRepository.ApplyGdpr();
        }

        public async Task<Guid> GetUserIdBySessionId(Guid sessionId)
        {
            var session = await this.sessionService.GetByKey(sessionId);
            return session.UserId;
        }

        private async Task ExecutePreLoginChecks(User user, string password)
        {
            if (!await this.mainRepository.IsPortalAccessRulesFollowed(user))
            {
                throw new EasyException(ErrorCodes.Container.Am.PortalNotInWorkingHours);
            }

            if (user.Status == EUserStatus.blockedPw)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserBlockedPassword);
            }

            if (user.Status == EUserStatus.blockedFraud)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserBlockedFraud);
            }

            // 2024-04-17 sm: user penalty still active.
            if (!this.CheckPenalties(user))
            {
                throw EasyException.WithSupport(ErrorCodes.Container.Am.UserHasPenalty, user.GetPenalty());
            }

            // new users and active are allowed
            if (user.Status != EUserStatus.active
                && user.Status != EUserStatus.@new
                && user.Status != EUserStatus.passwordExpired)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserStatusError);
            }

            if (!PasswordManager.ValidatePassword(password, user.Password))
            {
                await this.SetPenalties(user);

                throw EasyException.WithSupport(ErrorCodes.Container.Am.PasswordWrong, user.GetPenalty());
            }

            if (user.Memberships == null || user.Memberships.Count() == 0)
            {
                throw new Exception(ErrorCodes.Container.Am.NoRolesAssigned);
            }

            user.LastLoginDate = DateTime.Now;

            user.ResetPenalty();
        }

        // update records in the [am].[User] table that LastLoginDate > 3 Months
        // this will be called by a k8s cronjob
        public async Task MaskInformationForOldUsers()
        {
            string deletedAt = $"Gelöscht am: {DateTime.Now.ToString(Defaults.DateUI)}";
            DateTime threeMonthsAgo = DateTime.Today.AddMonths(-3);

            List<User> usersOlderThanThreeMonths = this.mainRepository.Query()
                .Where(x => x.LastLoginDate < threeMonthsAgo && !x.Email.StartsWith("Gelöscht am"))
                .ToList();

            foreach (User user in usersOlderThanThreeMonths)
            {
                user.Firstname = deletedAt;
                user.Surname = deletedAt;
                user.Email = deletedAt;
                user.Mobile = deletedAt;

                user.Status = EUserStatus.inactive;

                this.logger.LogInformation($"Preparing to update user with Id {user.Id}");
            }

            try
            {
                await this.mainRepository.UpdateRange(usersOlderThanThreeMonths);
                this.logger.LogInformation($"Successfully updated {usersOlderThanThreeMonths.Count} users.");
            }
            catch (Exception e)
            {
                this.logger.LogError($"Failed to update users with exception: {e}");
                throw;
            }
        }

        public async Task SendEmailNotifications(Dictionary<EEmailNotificationType, IEnumerable<string>> sentEmailNotifications)
        {
            var users = new List<User>();
            foreach (var type in Enum.GetValues(typeof(EEmailNotificationType)))
            {
                // Skipping undefined and delete values
                if ((EEmailNotificationType)type == EEmailNotificationType.Undefined || (EEmailNotificationType)type == EEmailNotificationType.UserDelete)
                {
                    continue;
                }

                var query = this.GetUsersByNotificationType((EEmailNotificationType)type);

                if (sentEmailNotifications.TryGetValue((EEmailNotificationType)type, out var sentList))
                {
                    query = query.Where(x => !sentList.Contains(x.Email));
                }

                users = query
                    .AsEnumerable()
                    .Where(user => user.Status == EUserStatus.active && user.LastLoginDate.HasValue)
                    .Where(user => !user.Email.StartsWith("Gelöscht"))
                    .ToList();

                if (users.Count > 0)
                {
                    var emailTitle = string.Empty;
                    var emailType = EEmailType.Layout;

                    foreach (var user in users)
                    {
                        emailType = (EEmailNotificationType)type switch
                        {
                            EEmailNotificationType.PasswordChange => EEmailType.Password7Days,
                            EEmailNotificationType.UserBlock => EEmailType.BlockInactiveUserReminder,
                            // We omit this case until further discusion is made
                            //EEmailNotificationType.UserDelete => EEmailType.DeleteUser
                        };

                        emailTitle = (EEmailNotificationType)type switch
                        {
                            EEmailNotificationType.PasswordChange => "Dein Kennwort läuft ab",
                            EEmailNotificationType.UserBlock => "Dein Zugang wird gesperrt",
                            //EEmailNotificationType.UserDelete => EEmailType.DeleteUser
                        };

                        SendEmailRequest emailRequest = new SendEmailRequest()
                        {
                            EmailType = emailType,
                            To = user.Email,
                            Properties = new Dictionary<string, dynamic>
                        {
                            { "Firstname", user.Firstname },
                            { "Username", user.Username },
                            { "title", emailTitle },

                        },
                        };

                        try
                        {
                            // Sending email via masstransit
                            await this.bus.Publish(new EmailSenderMessageRequest
                            {
                                EmailRequest = emailRequest
                            });

                            var emailNotificationLogModel = new EmailNotificationModel()
                            {
                                Creator = Constants.Users.UserSystem,
                                Email = user.Email,
                                Subject = (EEmailType)type switch
                                {
                                    EEmailType.Password7Days => "vf-EASY - Kennwort läuft ab!",
                                    EEmailType.DeleteUser => "vf-EASY - Zugang wird gelöscht!",
                                    EEmailType.ResetPassword => "vf-EASY",
                                    _ => "vf-EASY"
                                },
                                Type = (EEmailNotificationType)type
                            };

                            // Logging into DB
                            await this.bus.Publish(emailNotificationLogModel);
                        }
                        catch (Exception e)
                        {
                            this.logger.LogError(e.ToDetailedString());
                            this.logger.LogError(JsonConvert.SerializeObject(emailRequest));

                            throw;
                        }
                    }
                }
            }
        }

        public IQueryable<User> GetUsersByNotificationType(EEmailNotificationType type)
        {
            var query = this.mainRepository.Query();

            switch (type)
            {
                // User password expires after 7 days
                case EEmailNotificationType.PasswordChange:
                    query = query.Where(x => EF.Functions.DateDiffDay(x.PwChangedDate, DateTime.Today.AddDays(-23)) == 0);
                    break;

                // User will be blocked after 5 days
                case EEmailNotificationType.UserBlock:
                    query = query.Where(x => EF.Functions.DateDiffDay(x.LastLoginDate, DateTime.Today.AddDays(-85)) == 0);
                    break;

                // User is deleted after being inactive for more than 90 days in the past year
                case EEmailNotificationType.UserDelete:
                    query = query.Where(x => x.LastLoginDate.Value.Date <= DateTime.Today.AddDays(-90).Date && x.LastLoginDate.Value.Date > DateTime.Today.AddDays(-365).Date);
                    break;
            }

            return query;
        }
    }
}
