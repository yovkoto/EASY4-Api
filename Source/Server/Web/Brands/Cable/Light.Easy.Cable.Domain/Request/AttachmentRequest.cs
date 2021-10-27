namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Text;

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
