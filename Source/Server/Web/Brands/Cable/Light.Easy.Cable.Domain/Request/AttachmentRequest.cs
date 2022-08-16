namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class AttachmentRequest : CableBaseRequest
    {
        public AttachmentRequest(OperationContext context)
        {
            var model = context.Model as Light.Easy.Cable.Domain.Model.Attachment;
            this.Operation = context;
            this.Url = $"/attachments/{model.id}";
        }
    }
}
