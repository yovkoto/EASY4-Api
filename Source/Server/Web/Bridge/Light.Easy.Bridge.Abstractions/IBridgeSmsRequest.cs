namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Bridge.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IBridgeSmsRequest
    {
        List<Sms> Messages { get; set; }
    }
}
