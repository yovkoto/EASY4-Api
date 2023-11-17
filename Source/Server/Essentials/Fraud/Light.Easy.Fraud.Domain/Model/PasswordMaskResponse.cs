namespace Light.Easy.Fraud.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class PasswordMaskResponse
    {
        public string Mask { get; set; }

        public string MaskChar { get; set; }

        public string Token { get; set; }

        public Guid OperationId { get; set; }
    }
}
