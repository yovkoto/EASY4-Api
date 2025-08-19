// THE .CS FILE IS AUTO-GENERATED. DO NOT CHANGE IT!
// Edit the .TT file & right-click on it -> "Run Custom Tool" in Visual Studio for changes to take effect. (CTRL+S might also work sometimes.)

using Light.Easy.Scim.Domain.Classes;
using Light.Easy.Scim.Domain.DataAccess.Entities;
using System;

public enum AccountProperties
{
    Password,
    Active,
    Locked,
    Deleted,
}

public class PropertySetter
{
    private readonly ScimAccount dto;

    public PropertySetter(ScimAccount dto)
    {
        this.dto = dto;
    }
    
    public void SetProperty(PropertyValue pv)
    {
        var name = pv.Name;
        var value = pv.Value;

        if (!Enum.TryParse(name, true, out AccountProperties property))
        {
            throw new ArgumentException($"Replace {name}: operation not allowed.");
        }

        switch (property)
        {
            //case AccountProperties.Password:
            //    dto.PASSWORD = value;
            //    break;

            //case AccountProperties.Active:
            //    dto.ACTIVE  = string.IsNullOrWhiteSpace(value) ? false : Convert.ToBoolean(value);
            //    break;

            //case AccountProperties.Locked:
            //    dto.LOCKED  = string.IsNullOrWhiteSpace(value) ? false : Convert.ToBoolean(value);
            //    break;

            //case AccountProperties.Deleted:
            //    dto.DELETED  = string.IsNullOrWhiteSpace(value) ? false : Convert.ToBoolean(value);
            //    break;

        }
    }
}