namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    using System;

    public interface ISignCallbackMessage
    {
        string Ref { get; set; }
    }
}
