namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Bridge.Domain.Model;
    using System.Collections.Generic;

    public interface IBridgeSmsRequest
    {
        List<Sms> Model { get; set; }
    }
}
