namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Services.Mapping;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage : IAutoValidate
    {
        public const string VfCustomer = "$#Customer#$";

        public const string VfConsent = "$#Vertriebsorganisation";

        public Guid CorrelationId { get; set; }

        [Required]
        public string OrderId { get; set; }

        public string Email { get; set; }

        public string Gender { get; set; }

        [Required]
        public string Firstname { get; set; }

        [Required]
        public string Surname { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Brand { get; set; }

        public bool Consent { get; set; }

        public MessageData<string> Pdf { get; set; } // base64 pdf as string the pdf for signing

        [Required]
        public string Callback { get; set; } // to return there the signed base64 pdf as Ok(new { SignedPdf = "asdada.."  });

        public IEnumerable<string> GetTags()
        {
            if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.Dsl)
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