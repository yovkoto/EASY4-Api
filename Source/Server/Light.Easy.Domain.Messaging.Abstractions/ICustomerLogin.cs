using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    public interface ICustomerLoginRequest
    {
        OperationContext context { get; set; }
    }

    public interface ICustomerLoginResponse
    {
    }
}
