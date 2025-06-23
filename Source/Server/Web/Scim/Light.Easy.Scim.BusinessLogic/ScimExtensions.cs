using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Light.Easy.Scim.Domain.Classes.DTO.Own;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
using Light.Easy.Scim.Domain.DataAccess.Entities;
using Light.Easy.Scim.Domain.Enumerations;

namespace Light.Easy.Scim.BusinessLogic
{

    public static class ScimExtensions
    {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ScimServiceResponse ToScimServiceResponse(this Exception ex)
        {
            return new ScimServiceResponse
            {
                Success = false,
                ErrorDetail = ex.Message,
                ExceptionType = ex.GetType().Name,
                StackTrace = ex.StackTrace
            };
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetEnumString(this AccountStatuses status)
        {
            return status.ToString().ToLower();
        }

        public static ScimAccountDto FromEntity(this ScimAccount scimAccount)
        {
            var result =
                new ScimAccountDto
                {
                    U_ID = scimAccount.U_ID,
                    ExternalId = scimAccount.EXTERNAL_ID,
                    UserName = scimAccount.USER_ID,
                    FirstName = scimAccount.FIRST_NAME,
                    LastName = scimAccount.LAST_NAME,
                    MiddleName = scimAccount.MIDDLE_NAME,
                    JobTitle = scimAccount.JOB_TITLE,
                    UserType = scimAccount.USER_TYPE,
                    Active = scimAccount.STATUS == GetEnumString(AccountStatuses.Active),
                    Disabled = scimAccount.STATUS == GetEnumString(AccountStatuses.Disabled),
                    Deleted = scimAccount.STATUS == GetEnumString(AccountStatuses.Deleted),
                    Locked = scimAccount.LOCKED,
                    Password = scimAccount.PASSWORD,
                    Email = scimAccount.EMAIL,
                    PhoneNumber = scimAccount.PhoneNumber,
                    Manager = scimAccount.MANAGER,
                    PartnerManager = scimAccount.PARTNER_MANAGER,
                    OuShort = scimAccount.OU_SHORT,
                    OuLong = scimAccount.OU_LONG,
                    Division = scimAccount.DIVISION,
                    Organization = scimAccount.ORGANIZATION,
                    Department = scimAccount.DEPARTMENT,

                    Groups = scimAccount.Memberships.Select(x => x.AccessRight.AccessRightName).ToList()
                };

            return result;
        }
    }
}
