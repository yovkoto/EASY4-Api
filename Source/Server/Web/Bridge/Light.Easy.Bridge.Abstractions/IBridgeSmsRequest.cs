namespace Light.Easy.Bridge.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Bridge.Domain.Model;

    public interface IBridgeSmsRequest
    {
        List<Sms> Model { get; set; }
    }
}
