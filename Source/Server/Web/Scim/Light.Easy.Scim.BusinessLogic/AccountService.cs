using System.Reflection;
using Light.Easy.Scim.Domain;
using System.Threading.Tasks;
using System;
using Light.Easy.Scim.BusinessLogic.Abstractions;
using Light.Easy.Scim.Domain.DTO;
using Light.Easy.Web.Scim.DataAccess;
using Light.Easy.Scim.Domain.enums;
using System.Runtime.Serialization;
using System.Linq;

public class AccountService : IAccountService
{
    private readonly ScimDbContext _context;

    public AccountService(ScimDbContext context)
    {
        _context = context;
    }

    public async Task CreateAccountAsync(AccountTableDto dto)
    {
        var statusEnum = ResolveStatus(dto); // Get enum
        var entity = new AccountTable
        {
            U_ID = Guid.NewGuid().ToString(),
            EXTERNAL_ID = dto.ExternalId,
            USER_ID = dto.UserName,
            FIRST_NAME = dto.FirstName,
            LAST_NAME = dto.LastName,
            USER_TYPE = dto.UserType,
            STATUS = GetEnumString(statusEnum),
            PASSWORD = dto.Password,
            EMAIL = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Created = DateTime.UtcNow
        };

        _context.AccountTable.Add(entity);
        await _context.SaveChangesAsync();
    }

    private AccountStatus ResolveStatus(AccountTableDto dto)
    {
        var trueFlags = new[] { dto.Active, dto.Disabled, dto.Deleted }.Count(f => f == true);
        if (trueFlags > 1)
            throw new InvalidOperationException("Only one of Active, Disabled, or Deleted can be true.");

        if (dto.Disabled == true)
            return AccountStatus.Disabled;

        if (dto.Deleted == true)
            return AccountStatus.Deleted;
        
        if (dto.Active == true)
            return AccountStatus.Active;

        return AccountStatus.Disabled;
    }

    private string GetEnumString(AccountStatus status)
    {
        return status
            .GetType()
            .GetMember(status.ToString())
            .First()
            .GetCustomAttribute<EnumMemberAttribute>()?
            .Value ?? status.ToString().ToLower();
    }

}
