namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage
    {
        public const string VfCustomer = "$#Customer$";

        public const string VfConsent = "$Vertriebsorganisation";

        public Guid CorrelationId { get; set; }

        public string OrderId { get; set; }

        public string Email { get; set; }

        public string Gender { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public string Username { get; set; }

        public string Brand { get; set; }

        public bool Consent { get; set; }

        public MessageData<string> Pdf { get; set; } // base64 pdf as string the pdf for signing

        public string Callback { get; set; } // to return there the signed base64 pdf as Ok(new { SignedPdf = "asdada.."  });

        public IEnumerable<string> GetTags()
        {
            if (this.Brand == BrandKeys.Vodafone)
            {
                yield return VfCustomer;
            }

            if (this.Consent)
            {
                yield return VfConsent;
            }
        }
    }
}