using System;

namespace Light.Easy.Scim.Domain.Classes.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class CanBeChangedViaPatchMethodAttribute : Attribute
    { }
}
