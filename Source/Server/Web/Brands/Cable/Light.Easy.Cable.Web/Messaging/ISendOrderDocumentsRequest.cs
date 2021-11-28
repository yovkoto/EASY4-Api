namespace Light.Easy.Cable.Web.Messaging
{
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;

    public interface ISendOrderDocumentsRequest
    {
        OperationContext Model { get; set; } // maybe OrderBase
    }
}
