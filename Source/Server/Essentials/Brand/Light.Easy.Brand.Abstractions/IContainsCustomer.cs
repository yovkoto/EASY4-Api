namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Brand.Domain;

    public interface IContainsCustomer
    {
        CustomerLogin login { get; set; }
    }
}
