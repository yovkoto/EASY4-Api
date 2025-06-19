using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ExactlyOneTrueAttribute : ValidationAttribute
{
    private readonly string[] _propertyNames;

    public ExactlyOneTrueAttribute(params string[] propertyNames)
    {
        _propertyNames = propertyNames;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var type = value.GetType();
        var values = _propertyNames
            .Select(p => type.GetProperty(p)?.GetValue(value) as bool?)
            .ToArray();

        var trueCount = values.Count(v => v == true);

        if (trueCount == 1)
            return ValidationResult.Success;

        return new ValidationResult($"Exactly one of the properties ({string.Join(", ", _propertyNames)}) must be true.");
    }
}
