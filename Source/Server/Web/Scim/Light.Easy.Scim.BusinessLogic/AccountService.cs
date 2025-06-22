using System.Threading.Tasks;
using System;
using Light.Easy.Scim.BusinessLogic.Abstractions;
using Light.Easy.Web.Scim.DataAccess;
using System.Linq;
using Light.Easy.Scim.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
using System.Collections.Generic;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
using Light.Easy.Scim.Domain.DataAccess.Entities;
using System.Runtime.CompilerServices;
using Light.Easy.Scim.BusinessLogic;
using Microsoft.Extensions.Logging;

public class AccountService : IAccountService
{
    private class AccountWithGroup
    {
        public ScimAccount Account { get; set; }
        public string GroupName { get; set; }
    }

    private readonly ScimDbContext context;
    private readonly ILogger<AccountService> logger;

    public AccountService(ScimDbContext context, ILogger<AccountService> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    private AccountStatuses ResolveStatus(ScimAccountDto dto)
    {
        // Default to the least priviliged non-deleted state (locked).
        var result = AccountStatuses.Disabled;

        if (dto.Disabled == true)
        {
            return AccountStatuses.Disabled;
        }

        if (dto.Deleted == true)
        {
            return AccountStatuses.Deleted;
        }

        if (dto.Active == true)
        {
            return AccountStatuses.Active;
        }

        return result;
    }

    private string GetEnumString(AccountStatuses status)
    {
        return status.ToString().ToLower();
    }

    private void ValidateAccountStatusFlags(ScimAccountDto dto)
    {
        var trueCount = new[] { dto.Active, dto.Disabled, dto.Deleted }.Count(f => f == true);

        if (trueCount != 1)
        {
            throw new InvalidOperationException("Exactly one of Active, Disabled, or Deleted must be true.");
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IQueryable<GetAccountResponse> BindToAccountResponse(IQueryable<AccountWithGroup> query)
    {
        var result = query
            .GroupBy(x => x.Account)
            .Select(g => new GetAccountResponse
            {
                U_ID = g.Key.U_ID,
                ExternalId = g.Key.EXTERNAL_ID,
                UserName = g.Key.USER_ID,
                FirstName = g.Key.FIRST_NAME,
                LastName = g.Key.LAST_NAME,
                JobTitle = g.Key.JOB_TITLE,
                UserType = g.Key.USER_TYPE,
                Active = g.Key.STATUS == GetEnumString(AccountStatuses.Active),
                Disabled = g.Key.STATUS == GetEnumString(AccountStatuses.Disabled),
                Deleted = g.Key.STATUS == GetEnumString(AccountStatuses.Deleted),
                Locked = g.Key.LOCKED,
                Password = g.Key.PASSWORD,
                Email = g.Key.EMAIL,
                PhoneNumber = g.Key.PhoneNumber,
                Manager = g.Key.MANAGER,
                PartnerManager = g.Key.PARTNER_MANAGER,
                OuShort = g.Key.OU_SHORT,
                OuLong = g.Key.OU_LONG,
                Division = g.Key.DIVISION,

                Groups = g.Select(x => x.GroupName).Distinct().ToList()
            });

        return result;
    }

    public async Task<GetAccountResponse> GetAccountByIdAsync(string uId)
    {
        var query = from account in context.Account
                    where account.U_ID == uId
                    join membership in context.Membership on account.U_ID equals membership.M_U_ID into memberships
                    from m in memberships.DefaultIfEmpty()
                    join accessRight in context.AccessRight on m.M_AR_ID equals accessRight.AR_ID into rights
                    from r in rights.DefaultIfEmpty()
                    select new AccountWithGroup
                    {
                        Account = account,
                        GroupName = r != null ? r.AccessRightName : null
                    };

        var binding = BindToAccountResponse(query);

        var result = await binding.FirstOrDefaultAsync();

        return result;
    }

    public async Task<List<GetAccountResponse>> GetAllAccountsAsync()
    {
        var query = from account in context.Account
                    join membership in context.Membership on account.U_ID equals membership.M_U_ID into memberships
                    from m in memberships.DefaultIfEmpty()
                    join accessRight in context.AccessRight on m.M_AR_ID equals accessRight.AR_ID into rights
                    from r in rights.DefaultIfEmpty()
                    select new AccountWithGroup
                    {
                        Account = account,
                        GroupName = r != null ? r.AccessRightName : null
                    };

        var binding = BindToAccountResponse(query);

        var result = await binding.ToListAsync();

        return result;
    }

    public async Task<ScimServiceResponse> CreateAccountAsync(ScimAccountDto dto)
    {
        try
        {
            bool externalIdExists = await context.Account
            .AnyAsync(a => a.EXTERNAL_ID == dto.ExternalId);

            if (externalIdExists)
            {
                return new ScimServiceResponse
                {
                    Success = false,
                    ErrorDetail = $"ExternalId '{dto.ExternalId}' is already in use.",
                    ExceptionType = "DuplicateExternalIdException"
                };
            }

            ValidateAccountStatusFlags(dto);
            var statusEnum = ResolveStatus(dto);

            var entity = new ScimAccount
            {
                U_ID = string.IsNullOrEmpty(dto.U_ID) ? Guid.NewGuid().ToString() : dto.U_ID,
                EXTERNAL_ID = dto.ExternalId,
                USER_ID = dto.UserName,
                FIRST_NAME = dto.FirstName,
                LAST_NAME = dto.LastName,
                JOB_TITLE = dto.JobTitle,
                USER_TYPE = dto.UserType,
                STATUS = GetEnumString(statusEnum),
                LOCKED = dto.Disabled ?? false,
                PASSWORD = dto.Password,
                EMAIL = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                MANAGER = dto.Manager,
                PARTNER_MANAGER = dto.PartnerManager,
                OU_SHORT = dto.OuShort,
                OU_LONG = dto.OuLong,
                DIVISION = dto.Division,
                Created = DateTime.UtcNow
            };

            context.Account.Add(entity);
            await context.SaveChangesAsync();

            return new ScimServiceResponse
            {
                Success = true,
                CreatedId = entity.U_ID,
                CreatedName = entity.USER_ID
            };
        }
        catch (Exception ex)
        {
            return ex.ToScimServiceResponse();
        }
    }

    private async Task<(ScimAccount, ScimServiceResponse)> TryGetScimAccount(string uId)
    {
        var account = await context
                                    .Account
                                    .Include(x => x.Memberships)
                                    .FirstOrDefaultAsync(x => x.U_ID == uId);

        ScimServiceResponse sr = null;

        if (account == null)
        {
            sr = new ScimServiceResponse
            {
                Success = false,
                ErrorDetail = $"Account with U_ID '{uId}' not found."
            };
        }

        return (account, sr);
    }

    public async Task<ScimServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto)
    {
        try
        {
            var (account, errorResponse) = await TryGetScimAccount(uId);

            if (errorResponse != null)
            {
                return errorResponse;
            }

            ValidateAccountStatusFlags(dto);
            var statusEnum = ResolveStatus(dto);

            // Update editable fields
            account.USER_ID = dto.UserName ?? account.USER_ID;
            account.FIRST_NAME = dto.FirstName ?? account.FIRST_NAME;
            account.LAST_NAME = dto.LastName ?? account.LAST_NAME;
            account.JOB_TITLE = dto.JobTitle ?? account.JOB_TITLE;
            account.USER_TYPE = dto.UserType ?? account.USER_TYPE;
            account.STATUS = GetEnumString(statusEnum);
            account.LOCKED = dto.Locked ?? account.LOCKED;
            account.PASSWORD = dto.Password ?? account.PASSWORD;
            account.EMAIL = dto.Email ?? account.EMAIL;
            account.PhoneNumber = dto.PhoneNumber ?? account.PhoneNumber;
            account.MANAGER = dto.Manager ?? account.MANAGER;
            account.PARTNER_MANAGER = dto.PartnerManager ?? account.PARTNER_MANAGER;
            account.OU_SHORT = dto.OuShort ?? account.OU_SHORT;
            account.OU_LONG = dto.OuLong ?? account.OU_LONG;
            account.DIVISION = dto.Division ?? account.DIVISION;

            context.Account.Update(account);
            await context.SaveChangesAsync();

            return ScimServiceResponse.OkResponse;
        }
        catch (Exception ex)
        {
            return ex.ToScimServiceResponse();
        }
    }

    public async Task<ScimServiceResponse> AddAccessRight(string uId, string accessRightName)
    {
        try
        {
            var (retrievedAccount, errorResponse) = await TryGetScimAccount(uId);

            if (errorResponse != null)
            {
                return errorResponse;
            }

            //Retrieve the access right, create it if it's not found.
            var accessRight = await context.AccessRight.FirstOrDefaultAsync(x => x.AccessRightName == accessRightName);

            var setAccessRight = false;

            if (accessRight == null)
            {
                accessRight = new AccessRight()
                {
                    AR_ID = Guid.NewGuid().ToString(),
                    AccessRightName = accessRightName
                };

                logger.LogInformation($"Will create a new access right: {accessRightName}");

                context.AccessRight.Add(accessRight);

                await context.SaveChangesAsync();

                setAccessRight = true;
            }
            else
            {
                // if the account has the access right, don't duplicate it.

                var currentAccessRightsQuery = from membership in context.Membership
                                               where membership.M_U_ID == uId
                                               where accessRight.AccessRightName == accessRightName
                                               join accessRights in context.AccessRight on membership.M_AR_ID equals accessRight.AR_ID into rights
                                               from r in rights.DefaultIfEmpty()
                                               select r;

                setAccessRight = await currentAccessRightsQuery.FirstOrDefaultAsync() == null;
            }

            if (setAccessRight)
            {
                var newMembership = new Membership()
                {
                    M_U_ID = retrievedAccount.U_ID,
                    M_AR_ID = accessRight.AR_ID,
                    AccountId = retrievedAccount.Id,
                    AccessRightId = accessRight.Id
                };

                context.Membership.Add(newMembership);
                await context.SaveChangesAsync();
            }

            return ScimServiceResponse.OkResponse;
        }
        catch (Exception ex)
        {
            return ex.ToScimServiceResponse();
        }
    }

    public async Task<ScimServiceResponse> RemoveAccessRight(string uId, string accessRightName)
    {
        try
        {
            var (retrievedAccount, errorResponse) = await TryGetScimAccount(uId);

            if (errorResponse != null)
            {
                return errorResponse;
            }

            var accessRight = await context.AccessRight.FirstOrDefaultAsync(x => x.AccessRightName == accessRightName);

            if (accessRight != null)
            {
                var memberships = retrievedAccount.Memberships.Where(x => x.AccessRightId == accessRight.Id);

                if (memberships.Any())
                {
                    foreach (var membership in memberships)
                    {
                        retrievedAccount.Memberships.Remove(membership);
                    }
                }

                await context.SaveChangesAsync();
            }

            return ScimServiceResponse.OkResponse;
        }
        catch (Exception ex)
        {
            return ex.ToScimServiceResponse();
        }
    }
}
