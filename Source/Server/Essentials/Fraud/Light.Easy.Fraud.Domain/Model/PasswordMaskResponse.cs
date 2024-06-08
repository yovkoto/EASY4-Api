namespace Light.Easy.Fraud.Domain.Model
{
    using System;

    public class PasswordMaskResponse
    {
        public string Mask { get; set; }

        public string MaskChar { get; set; }

        public string Token { get; set; }

        public Guid OperationId { get; set; }

        public object Data { get; set; }  
    }
}
