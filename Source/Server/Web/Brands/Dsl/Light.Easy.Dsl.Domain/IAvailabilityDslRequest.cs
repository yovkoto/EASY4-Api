namespace Light.Easy.Dsl.Domain
{
    public interface IAvailabilityDslRequest
    {
        string City { get; set; }

        string Zip { get; set; }

        string Street { get; set; }
    }
}
