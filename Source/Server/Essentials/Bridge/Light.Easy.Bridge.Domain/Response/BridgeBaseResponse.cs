namespace Light.Easy.Bridge.Domain.Response
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BridgeBaseResponse : ApiResponse<object>
    {
        public ApiError Error { get; set; }

        public bool Ok { get; set; }
    }
}
