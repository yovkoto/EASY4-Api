using Light.Easy.Domain.Shared.Error;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Abstractions
{
    public interface IApiResponse<T> 
    {
        //T data { get; set; }

        EasyException error { get; set; }

        //void SetData(T data);
    }
}
