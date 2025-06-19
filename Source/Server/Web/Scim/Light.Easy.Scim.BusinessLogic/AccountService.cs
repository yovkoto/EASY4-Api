using System.Reflection;
using System.Threading.Tasks;
using System;
using Light.Easy.Scim.BusinessLogic.Abstractions;
using Light.Easy.Web.Scim.DataAccess;
using System.Runtime.Serialization;
using System.Linq;
using Light.Easy.Scim.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;
using Light.Easy.Scim.Domain.DataAccess;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
using System.Collections.Generic;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
using Light.Easy.Domain.Data.DTO;

public class AccountService : IAccountService
{
    private readonly ScimDbContext _context;

    public AccountService(ScimDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse> CreateAccountAsync(ScimAccountDto dto)
    {
        try
        {
            bool externalIdExists = await _context.Account
            .AnyAsync(a => a.EXTERNAL_ID == dto.ExternalId);

            if (externalIdExists)
            {
                return new ServiceResponse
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

            _context.Account.Add(entity);
            await _context.SaveChangesAsync();

            return new ServiceResponse
            {
                Success = true,
                CreatedId = entity.U_ID,
                CreatedName = entity.USER_ID
            };
        }
        catch (Exception ex)
        {
            // Log if needed, or rethrow custom exceptions
            return new ServiceResponse
            {
                Success = false,
                ErrorDetail = ex.Message,
                ExceptionType = ex.GetType().Name,
                StackTrace = ex.StackTrace
            };
        }
    }

    public async Task<ServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto)
    {
        try
        {
            var account = await _context.Account.FirstOrDefaultAsync(a => a.U_ID == uId);

            if (account == null)
                return new ServiceResponse
                {
                    Success = false,
                    ErrorDetail = $"Account with U_ID '{uId}' not found."
                };
            ValidateAccountStatusFlags(dto);
            var statusEnum = ResolveStatus(dto);

            // Update editable fields
            account.USER_ID = dto.UserName ?? account.USER_ID;
            account.FIRST_NAME = dto.FirstName ?? account.FIRST_NAME;
            account.LAST_NAME = dto.LastName ?? account.LAST_NAME;
            account.JOB_TITLE = dto.JobTitle ?? account.JOB_TITLE;
            account.USER_TYPE = dto.UserType ?? account.USER_TYPE;
            account.STATUS = GetEnumString(statusEnum);
            account.LOCKED = dto.Disabled ?? account.LOCKED;
            account.PASSWORD = dto.Password ?? account.PASSWORD;
            account.EMAIL = dto.Email ?? account.EMAIL;
            account.PhoneNumber = dto.PhoneNumber ?? account.PhoneNumber;
            account.MANAGER = dto.Manager ?? account.MANAGER;
            account.PARTNER_MANAGER = dto.PartnerManager ?? account.PARTNER_MANAGER;
            account.OU_SHORT = dto.OuShort ?? account.OU_SHORT;
            account.OU_LONG = dto.OuLong ?? account.OU_LONG;
            account.DIVISION = dto.Division ?? account.DIVISION;

            _context.Account.Update(account);
            await _context.SaveChangesAsync();

            return new ServiceResponse
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new ServiceResponse
            {
                Success = false,
                ErrorDetail = ex.Message,
                ExceptionType = ex.GetType().Name,
                StackTrace = ex.StackTrace
            };
        }
    }

    public async Task<List<GroupDto>> GetAllAccountsAsync()
    {
        var query = from account in _context.Account
                    join membership in _context.Membership on account.U_ID equals membership.M_U_ID
                    join accessRight in _context.AccessRight on membership.M_AR_ID equals accessRight.AR_ID
                    select new
                    {
                        Account = account,
                        GroupName = accessRight.AccessRightName
                    };

        var grouped = await query
            .GroupBy(x => x.Account)
            .Select(g => new GroupDto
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
            })
            .ToListAsync();

        return grouped;
    }

    public async Task<GroupDto> GetAccountByIdAsync(string uId)
    {
        var query = from account in _context.Account
                    where account.U_ID == uId
                    join membership in _context.Membership on account.U_ID equals membership.M_U_ID into memberships
                    from m in memberships.DefaultIfEmpty()
                    join accessRight in _context.AccessRight on m.M_AR_ID equals accessRight.AR_ID into rights
                    from r in rights.DefaultIfEmpty()
                    select new
                    {
                        Account = account,
                        GroupName = r != null ? r.AccessRightName : null
                    };

        var grouped = await query
            .GroupBy(x => x.Account)
            .Select(g => new GroupDto
            {
                U_ID = g.Key.U_ID,
                ExternalId = g.Key.EXTERNAL_ID,
                UserName = g.Key.USER_ID,
                FirstName = g.Key.FIRST_NAME,
                LastName = g.Key.FIRST_NAME,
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
                Groups = g.Select(x => x.GroupName).Where(name => name != null).Distinct().ToList()
            })
            .FirstOrDefaultAsync();

        return grouped;
    }



    private AccountStatuses ResolveStatus(ScimAccountDto dto)
    {
        if (dto.Disabled == true)
            return AccountStatuses.Disabled;

        if (dto.Deleted == true)
            return AccountStatuses.Deleted;
        
        if (dto.Active == true)
            return AccountStatuses.Active;

        return AccountStatuses.Disabled;
    }

    private string GetEnumString(AccountStatuses status)
    {
        return status
            .GetType()
            .GetMember(status.ToString())
            .First()
            .GetCustomAttribute<EnumMemberAttribute>()?
            .Value ?? status.ToString().ToLower();
    }
    private void ValidateAccountStatusFlags(ScimAccountDto dto)
    {
        var trueCount = new[] { dto.Active, dto.Disabled, dto.Deleted }.Count(f => f == true);
        if (trueCount != 1)
            throw new InvalidOperationException("Exactly one of Active, Disabled, or Deleted must be true.");
    }

}
