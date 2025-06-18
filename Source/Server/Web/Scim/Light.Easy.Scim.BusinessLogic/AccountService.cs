using System.Reflection;
using Light.Easy.Scim.Domain;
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
            ValidateAccountStatusFlags(dto);
            var statusEnum = ResolveStatus(dto);

            var entity = new ScimAccount
            {
                U_ID = Guid.NewGuid().ToString(),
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

            _context.AccountTable.Add(entity);
            await _context.SaveChangesAsync();

            return new ServiceResponse
            {
                Success = true,
                CreatedId = entity.USER_ID // or entity.U_ID depending on what "id" should be
            };
        }
        catch (Exception ex)
        {
            // Log if needed, or rethrow custom exceptions
            return new ServiceResponse
            {
                Success = false,
                ErrorDetail = ex.Message // Customize this with better error handling
            };
        }
    }

    public async Task<ServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto)
    {
        try
        {
            var account = await _context.AccountTable.FirstOrDefaultAsync(a => a.U_ID == uId);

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

            _context.AccountTable.Update(account);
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
                ErrorDetail = ex.Message
            };
        }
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
