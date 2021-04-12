namespace Light.Easy.Unity.Domain
{
    public interface IAvailabilityUnityRequest
    {
        string City { get; set; }

        string Zip { get; set; }

        string Street { get; set; }

        string Brand { get; }

        string CallbackUrl { get; }
    }
}
