// THE .CS FILE IS AUTO-GENERATED. DO NOT CHANGE IT!
// Edit the .TT file & right-click on it -> "Run Custom Tool" in Visual Studio for changes to take effect. (CTRL+S might also work sometimes.)

// Actually... DO NOT EDIT EITHER IF POSSIBLE.

using Light.Easy.Scim.Domain.Classes;
using Light.Easy.Scim.Domain.DTO;
using System;

public enum AccountProperties
{
    ExternalId,
    UserName,
    FirstName,
    LastName,
    UserType,
    Active,
    Disabled,
    Deleted,
    Password,
    Email,
    PhoneNumber,
}

public class PropertySetter
{
    private readonly AccountTableDto dto;

    public PropertySetter(AccountTableDto dto)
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

            case AccountProperties.UserType:
                dto.UserType = value;
                break;

            case AccountProperties.Active:
                dto.Active = (bool?)(string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value));
                break;

            case AccountProperties.Disabled:
                dto.Disabled = (bool?)(string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value));
                break;

            case AccountProperties.Deleted:
                dto.Deleted = (bool?)(string.IsNullOrWhiteSpace(value) ? null : Convert.ToBoolean(value));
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

        }
    }
}