namespace Light.Easy.Bridge.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Bridge.Domain.Model;

    public interface IBridgeEmailRequest
    {
        List<Email> Model { get; set; }
    }
}
