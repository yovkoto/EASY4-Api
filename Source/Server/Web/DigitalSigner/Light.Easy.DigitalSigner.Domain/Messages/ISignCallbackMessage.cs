namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    public interface ISignCallbackMessage
    {
        string ExternalOderId { get; set; }
        string Ref { get; set; }
    }
}
