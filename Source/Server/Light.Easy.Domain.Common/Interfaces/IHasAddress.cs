namespace Light.Easy.Domain.Common.Interfaces
{
    public interface IHasAddress
    {
        string Zip { get; set; }

        string City { get; set; }

        string Street { get; set; }

        string Nr { get; set; }

        string Nre { get; set; }
    }
}
