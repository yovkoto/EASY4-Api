using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    /// <summary>
    /// this object will be used as default reposne for apis returning 204
    /// </summary>
    public class EmptyDTO : BaseModelContext<object>, IContainsError
    {
    }
}
