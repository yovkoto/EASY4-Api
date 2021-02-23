using Light.Easy.Brand.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Domain
{
    public class ApiResponse<T> //: IApiResponse<T>
    {
        public T data { get; set; }
    }
}
