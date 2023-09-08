namespace Light.Easy.Domain.Shared.Attributes
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Text;

    public class NotEmptyAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return false;
            }

            if (value.GetType() == typeof(Guid) && Guid.Parse(value.ToString()) == Guid.Empty)
            {
                return false;
            }
            else if (value.GetType() == typeof(Guid?) && Guid.Parse(value.ToString()) == Guid.Empty)
            {
                return false;
            }
            else if (value.GetType() == typeof(DateTime) && DateTime.Parse(value.ToString()) == DateTime.MinValue)
            {
                return false;
            }
            else if (value.GetType() == typeof(DateTime?) && DateTime.Parse(value.ToString()) == DateTime.MinValue)
            {
                return false;
            }
            else if (value.GetType().BaseType == typeof(Enum) && ((int)value) == 0)
            {
                return false;
            }
            else if (value.GetType() == typeof(string))
            {
                return value.ToString().Length == 0;
            }

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"Value should be non empty {name}";
        }
    }
}
