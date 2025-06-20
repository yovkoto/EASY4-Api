// THE .CS FILE IS AUTO-GENERATED. DO NOT CHANGE IT!
// Edit the .TT file & right-click on it -> "Run Custom Tool" in Visual Studio for changes to take effect. (CTRL+S might also work sometimes.)

// Actually... DO NOT EDIT EITHER IF POSSIBLE.

using Light.Easy.Scim.Domain.Classes;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
using System;

public enum AccountProperties
{
    U_ID,
    ExternalId,
    UserName,
    FirstName,
    LastName,
    JobTitle,
    UserType,
    Active,
    Disabled,
    Deleted,
    Locked,
    Password,
    Email,
    PhoneNumber,
    Manager,
    PartnerManager,
    OuShort,
    OuLong,
    Division,
}

public class PropertySetter
{
    private readonly ScimAccountDto dto;

    public PropertySetter(ScimAccountDto dto)
    {
        this.dto = dto;
    }

    public void SetProperty(PropertyValue pv)
    {
        var name = pv.Name;
        var value = pv.Value;

        if (!Enum.TryParse(name, true, out AccountProperties property))
        {
            throw new ArgumentException($"{name} is not a valid property of Account.");
        }

        switch (property)
        {
            case AccountProperties.U_ID:
                dto.U_ID = value;
                break;

            case AccountProperties.ExternalId:
                dto.ExternalId = value;
                break;

            case AccountProperties.UserName:
                dto.UserName = value;
                break;

            case AccountProperties.FirstName:
                dto.FirstName = value;
                break;

            case AccountProperties.LastName:
                dto.LastName = value;
                break;

            case AccountProperties.JobTitle:
                dto.JobTitle = value;
                break;

            case AccountProperties.UserType:
                dto.UserType = value;
                break;

            case AccountProperties.Active:
                dto.Active = string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value);
                break;

            case AccountProperties.Disabled:
                dto.Disabled = string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value);
                break;

            case AccountProperties.Deleted:
                dto.Deleted = string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value);
                break;

            case AccountProperties.Locked:
                dto.Locked = string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value);
                break;

            case AccountProperties.Password:
                dto.Password = value;
                break;

            case AccountProperties.Email:
                dto.Email = value;
                break;

            case AccountProperties.PhoneNumber:
                dto.PhoneNumber = value;
                break;

            case AccountProperties.Manager:
                dto.Manager = value;
                break;

            case AccountProperties.PartnerManager:
                dto.PartnerManager = value;
                break;

            case AccountProperties.OuShort:
                dto.OuShort = value;
                break;

            case AccountProperties.OuLong:
                dto.OuLong = value;
                break;

            case AccountProperties.Division:
                dto.Division = value;
                break;

        }
    }
}