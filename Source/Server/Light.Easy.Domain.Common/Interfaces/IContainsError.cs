using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Error;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Interfaces
{
    public interface IContainsError
    {
        void AppendError(EasyException error);
    }

    public interface IBusObject
    {
        ERequestState state { get; set; }
    }
}
