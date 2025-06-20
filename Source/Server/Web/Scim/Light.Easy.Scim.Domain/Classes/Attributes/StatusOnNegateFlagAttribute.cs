using System;

namespace Light.Easy.Scim.Domain.Classes.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class StatusWhenChangedToFalseFlagAttribute : Attribute
    {
        public string StatusWhenChangedToFalsePropertyName { get; set; }

        public StatusWhenChangedToFalseFlagAttribute(string statusWhenChangedToFalsePropertyName)
        {
            this.StatusWhenChangedToFalsePropertyName = statusWhenChangedToFalsePropertyName;
        }
    }
}
