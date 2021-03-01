using Light.Easy.Domain.Common.Models;
using Light.Easy.Domain.Shared.Error;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Abstractions
{
    public interface IApiResponse<T> 
    {
        T data { get; set; }

        ApiError error { get; set; }

        bool ok { get; set; }
    }
}
