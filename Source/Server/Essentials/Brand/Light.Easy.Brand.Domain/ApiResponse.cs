using Light.Easy.Brand.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Domain
{
    public class ApiResponse : IApiResponse
    {
        public object data { get; set; }
    }
}
