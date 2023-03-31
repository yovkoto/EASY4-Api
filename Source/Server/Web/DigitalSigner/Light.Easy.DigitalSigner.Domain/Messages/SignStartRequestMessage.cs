namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using MassTransit;
    using System;

    public class SignStartRequestMessage
    {
        public Guid CorrelationId { get; set; }
        public string OrderId { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string Username { get; set; }
        public MessageData<string> Pdf { get; set; } // base64 pdf as string the pdf for signing
        public string Callback { get; set; } // to return there the signed base64 pdf as Ok(new { SignedPdf = "asdada.."  });
    }
}