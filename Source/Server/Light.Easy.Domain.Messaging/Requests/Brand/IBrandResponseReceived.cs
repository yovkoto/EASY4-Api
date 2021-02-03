namespace Light.Easy.Domain.Messaging.Requests.Brand
{
    using Light.Easy.Domain.Data.DTO;

    public interface IBrandResponseReceived : IBrand
    {
        BrandDTO Brand { get; }
    }
}
