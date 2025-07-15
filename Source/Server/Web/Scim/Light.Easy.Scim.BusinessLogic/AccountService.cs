using Light.Easy.Scim.BusinessLogic;
using Light.Easy.Scim.BusinessLogic.Abstractions;
using Light.Easy.Scim.Domain.Classes.DTO.Own;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
using Light.Easy.Scim.Domain.DataAccess.Entities;
using Light.Easy.Scim.Domain.Enumerations;
using Light.Easy.Scim.Domain.Exceptions;
using Light.Easy.Web.Scim.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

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

    private AccountStatuses ResolveStatus(UpdateAccountRequest dto)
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


    private void ValidateAccountStatusFlags(UpdateAccountRequest dto)
    {
        var trueCount = new[] { dto.Active, dto.Disabled, dto.Deleted }.Count(f => f == true);

        if (trueCount != 1)
        {
            throw new InvalidOperationException("Exactly one of Active, Disabled, or Deleted must be true.");
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IIncludableQueryable<ScimAccount, AccessRight> BaseSelectAccountPredicate()
    {
        return context
                        .Account
                        .Include(x => x.Memberships)
                        .ThenInclude(x => x.AccessRight);
    }

    public async Task<GetAccountDto> GetAccountByIdAsync(string uId)
    {
        var result = await BaseSelectAccountPredicate().Where(x => x.U_ID == uId).FirstOrDefaultAsync();

        if (result == null)
        {
            throw new NotFoundException("Account not found.");
        }

        return result.FromEntity();
    }

    public async Task<List<GetAccountDto>> GetAllAccountsAsync()
    {
        var allEntities = await BaseSelectAccountPredicate().ToListAsync();

        var result = allEntities.ConvertAll(x => x.FromEntity());

        return result;
    }

    public async Task<ScimServiceResponse> CreateAccountAsync(CreateAccountRequest dto)
    {

        bool externalIdExists = await context.Account
        .AnyAsync(a => a.EXTERNAL_ID == dto.ExternalId);

        if (externalIdExists)
        {
            throw new DuplicateException($"ExternalId '{dto.ExternalId}' is already in use.");
        }

        ValidateAccountStatusFlags(dto);
        var statusEnum = ResolveStatus(dto);

        var entity = new ScimAccount
        {
            U_ID = Guid.NewGuid().ToString(),
            EXTERNAL_ID = dto.ExternalId,
            USER_ID = dto.UserName,
            FIRST_NAME = dto.FirstName,
            LAST_NAME = dto.LastName,
            MIDDLE_NAME = dto.MiddleName,
            JOB_TITLE = dto.JobTitle,
            USER_TYPE = dto.UserType,
            STATUS = statusEnum.GetEnumString(),
            LOCKED = dto.Disabled ?? false,
            PASSWORD = dto.Password,
            EMAIL = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            MANAGER = dto.Manager,
            PARTNER_MANAGER = dto.PartnerManager,
            OU_SHORT = dto.OuShort,
            OU_LONG = dto.OuLong,
            DIVISION = dto.Division,
            ORGANIZATION = dto.Organization,
            DEPARTMENT = dto.Department,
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

    private async Task<ScimAccount> GetScimAccountByUId(string uId)
    {
        var account = await BaseSelectAccountPredicate().FirstOrDefaultAsync(x => x.U_ID == uId);

        if (account == null)
        {
            throw new NotFoundException($"Account with Id '{uId}' not found.");
        }

        return account;
    }

    public async Task<ScimServiceResponse> UpdateAccountAsync(string uId, UpdateAccountRequest dto)
    {
        var account = await GetScimAccountByUId(uId);

        ValidateAccountStatusFlags(dto);
        var statusEnum = ResolveStatus(dto);

        // Update editable fields
        account.USER_ID = dto.UserName ?? account.USER_ID;
        account.FIRST_NAME = dto.FirstName ?? account.FIRST_NAME;
        account.LAST_NAME = dto.LastName ?? account.LAST_NAME;
        account.MIDDLE_NAME = dto.MiddleName ?? account.MIDDLE_NAME;
        account.JOB_TITLE = dto.JobTitle ?? account.JOB_TITLE;
        account.USER_TYPE = dto.UserType ?? account.USER_TYPE;
        account.STATUS = statusEnum.GetEnumString();
        account.LOCKED = dto.Locked ?? account.LOCKED;
        account.EMAIL = dto.Email ?? account.EMAIL;
        account.PhoneNumber = dto.PhoneNumber ?? account.PhoneNumber;
        account.MANAGER = dto.Manager ?? account.MANAGER;
        account.PARTNER_MANAGER = dto.PartnerManager ?? account.PARTNER_MANAGER;
        account.OU_SHORT = dto.OuShort ?? account.OU_SHORT;
        account.OU_LONG = dto.OuLong ?? account.OU_LONG;
        account.DIVISION = dto.Division ?? account.DIVISION;
        account.ORGANIZATION = dto.Organization ?? account.ORGANIZATION;
        account.DEPARTMENT = dto.Department ?? account.DEPARTMENT;

        context.Account.Update(account);
        await context.SaveChangesAsync();

        return ScimServiceResponse.OkResponse;
    }

    public async Task<ScimServiceResponse> GrantAccessRight(string uId, string accessRightName)
    {
        var retrievedAccount = await GetScimAccountByUId(uId);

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

            setAccessRight = true;
        }
        else
        {
            // if the account has the access right, don't duplicate it.             
            setAccessRight = !retrievedAccount.Memberships.Any(x => x.AccessRightId == accessRight.Id);
        }

        if (setAccessRight)
        {
            var newMembership = new Membership()
            {
                M_U_ID = retrievedAccount.U_ID,
                M_AR_ID = accessRight.AR_ID,
                Account = retrievedAccount,
                AccessRight = accessRight
            };

            retrievedAccount.Memberships.Add(newMembership);
            await context.SaveChangesAsync();
        }

        return ScimServiceResponse.OkResponse;
    }

    public async Task<ScimServiceResponse> RevokeAccessRight(string uId, string accessRightName)
    {

        var retrievedAccount = await GetScimAccountByUId(uId);

        var memberships = retrievedAccount
                                            .Memberships
                                            .Where(
                                                    x =>
                                                    string.Equals(
                                                                    x.AccessRight.AccessRightName,
                                                                    accessRightName,
                                                                    StringComparison.InvariantCultureIgnoreCase
                                                                    )
                                                    );

        if (memberships.Any())
        {
            foreach (var membership in memberships)
            {
                retrievedAccount.Memberships.Remove(membership);
            }

            await context.SaveChangesAsync();
        }
        else
        {
            throw new NotFoundException($"Can not revoke right: {accessRightName}, Id {uId} doesn't have it.");
        }

        return ScimServiceResponse.OkResponse;
    }

    public async Task<ScimServiceResponse> DeleteAccountAsync(string uId)
    {
        var strategy = context.Database.CreateExecutionStrategy();

        ScimServiceResponse result = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            var exists = await context.Account.AnyAsync(a => a.U_ID == uId);
            if (!exists)
            {
                throw new NotFoundException($"Can not delete: Account with Id '{uId}' not found.");
            }

            await context.Membership
                .Where(m => m.M_U_ID == uId)
                .ExecuteDeleteAsync();

            await context.Account
                .Where(a => a.U_ID == uId)
                .ExecuteDeleteAsync();

            await transaction.CommitAsync();

            result = new ScimServiceResponse
            {
                Success = true,
                CreatedId = uId
            };
        });

        return result!;
    }
}
