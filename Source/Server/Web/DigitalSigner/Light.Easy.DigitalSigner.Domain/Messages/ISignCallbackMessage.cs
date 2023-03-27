namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    using System;

    public interface ISignCallbackMessage
    {
        string ExternalOderId { get; set; }
        string Ref { get; set; }
    }
}
