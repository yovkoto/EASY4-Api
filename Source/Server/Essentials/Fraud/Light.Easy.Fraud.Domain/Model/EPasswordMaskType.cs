namespace Light.Easy.Fraud.Domain.Model
{
    using System;

    [Flags]
    public enum EPasswordMaskType
    {
        Undefined = 0,
        Password = 1,
        ServicePin = 2
    }
}
