namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Bridge.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IBridgeEmailRequest
    {
        List<Email> Model { get; set; }
    }
}
