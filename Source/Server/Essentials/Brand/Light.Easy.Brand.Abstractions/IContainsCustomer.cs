namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Shared.Models;

    public interface IContainsCustomer
    {
        CustomerLogin login { get; set; }
    }
}
