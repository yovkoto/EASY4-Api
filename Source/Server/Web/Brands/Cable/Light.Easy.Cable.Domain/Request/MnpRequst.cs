namespace Light.Easy.Cable.Domain.Request
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MnpRequest : CableBaseRequest
    {
        public MnpRequest()
        {
            this.Url = $"/numberportingcarriers";
        }
    }
}
