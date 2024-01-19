namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using System.Linq;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage : IAutoValidate
    {
        public class OteloStamping
        {
            public int OffsetPosX { get; set; } = 0;

            public int OffsetPosY { get; set; } = -60;

            public string Tag { get; set; } = "X _______________________________________";
        }

        public class CableStamping
        {
            public int OffsetPosX { get; set; } = 65;

            public int OffsetPosY { get; set; } = -45;

            public string Tag { get; set; } = "Unterschrift Auftraggeber";
        }

        public class CableStampingSepa
        {
            public int OffsetPosX { get; set; } = 65;

            public int OffsetPosY { get; set; } = -45;

            public string Tag { get; set; } = "Unterschrift Kontoinhaber";
        }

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

        public MessageData<string> FileCollection { get; set; } // base64 pdf as string the pdf for signing

        [Required]
        public string Callback { get; set; } // to return there the signed base64 pdf as Ok(new { SignedPdf = "asdada.."  });

        public object GetTags(IList<DocumentDTO> files)
        {
            if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.VodafoneBusiness || this.Brand == BrandKeys.Dsl)
            {
                return this.GetTagsEpos();
            }
            else if (this.Brand == BrandKeys.Cable || this.Brand == BrandKeys.Cable2)
            {
                // if the set of documents contains Sepa mandat then we should include an additional stamping
                if (files.Where(x => x.Type == Easy.Domain.Common.Enums.EDocumentType.sepa).Count() > 0)
                {
                    return new object[] { new CableStamping(), new CableStampingSepa() };
                }
                else
                {
                    return new object[] { new CableStamping() };
                }
            }
            else if (this.Brand == BrandKeys.Otelo)
            {
                return new object[] { new OteloStamping() };
                // return new object[]
                // {
                //    new
                //    {
                //        OffsetPosX = 0,
                //        OffsetPosY = -60,
                //        Tag = "X _______________________________________"
                //    }
                // };
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Ds.BrandNotImplemented);
            }
        }

        public IEnumerable<string> GetTagsEpos()
        {
            if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.VodafoneBusiness || this.Brand == BrandKeys.Dsl)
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