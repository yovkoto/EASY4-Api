namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    public interface IOsfRequestModel
    {
        string correlationId { get; set; }

        string originator { get; set; }
    }
}
