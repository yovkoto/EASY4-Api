namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public enum EEmailNotificationType
    {
        Undefined = 0,
        PasswordChange = 1,
        UserBlock = 2,
        UserDelete = 4
    }
}
