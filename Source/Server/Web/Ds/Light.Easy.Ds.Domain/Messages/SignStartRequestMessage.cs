namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.Domain.Settings;
    using MassTransit;
    using Microsoft.Extensions.Options;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage : IAutoValidate
    {
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// The original orderId in the UI.
        /// </summary>
        [Required]
        public string OrderId { get; set; }

        public string Email { get; set; }

        public string Gender { get; set; }

        //[Required] <- g.p. 21/2/2024 comment required for firstname and lastname this is temp solution
        public string Firstname { get; set; }

        //[Required]
        public string Surname { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Brand { get; set; }

        public bool Consent { get; set; }

        public MessageData<string> FileCollection { get; set; } // base64 pdf as string the pdf for signing

        [Required]
        public string Callback { get; set; } // to return there the signed base64 pdf as Ok(new { SignedPdf = "asdada.."  });

        public ECreditDebitType CreditDebitType { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public DateTime CustomerBirthday { get; set; }

        public bool NoIdScanRequired { get; set; }

        public DsSettings DsSettings { get; set; }

        public bool ShouldPerformSecurityCheck { get; set; }

        public string Msisdn { get; set; }

        public string UniqueContractId { get; set; }

        public object GetTags(DocumentDTO file, Stampings stampings)
        {
            if (stampings == null)
            {
                throw new EasyException(ErrorCodes.Container.Ds.DsConfigurationError);
            }

            if (this.Brand == BrandKeys.Dsl)
            {
                var stampingTag = stampings.Dsl;

                if (this.BusinessCase == EBusinessCase.bookService)
                {
                    stampingTag = stampings.DslBookService;
                }

                if (this.Consent)
                {
                    return new object[] { stampingTag, stampings.DslConsent };
                }

                // prev: return this.GetTagsEpos();
                return new object[] { stampingTag };
            }
            else if (this.Brand == BrandKeys.Vodafone)
            {
                if (this.CreditDebitType == ECreditDebitType.prepaid)
                {
                    return new object[] { stampings.Vf };
                }

                if (this.Consent)
                {
                    return new object[] { stampings.Vf, stampings.VfConsent };
                }

                return new object[] { stampings.Vf };
            }
            else if (this.Brand == BrandKeys.VodafoneBusiness)
            {
                if (this.Consent)
                {
                    return new object[] { stampings.Vf, stampings.VfBusinessConsent };
                }

                return new object[] { stampings.Vf };
            }
            else if (this.Brand == BrandKeys.Cable || this.Brand == BrandKeys.Cable2 || this.Brand == BrandKeys.Unity)
            {
                if (file.Type == Easy.Domain.Common.Enums.EDocumentType.sepa)
                {
                    return new object[] { stampings.CableSepa };
                }
                else if (file.Name.ToLower().StartsWith("auftragtvkabel") && !file.Name.StartsWith("auftragtvkabelkip", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.CableTv, stampings.CableTvConsent };
                    }

                    return new object[] { stampings.CableTv };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.Cable1, stampings.Cable2, stampings.CableConsent };
                    }

                    return new object[] { stampings.Cable1, stampings.Cable2 };
                }
            }
            else if (this.Brand == BrandKeys.Otelo)
            {
                if (this.BusinessCase == EBusinessCase.vvltw || this.BusinessCase == EBusinessCase.vvl)
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.Otelo, stampings.OteloConsent };
                    }

                    return new object[] { stampings.Otelo };
                }
                else if (file.Name.ToLower().Contains("option"))
                {
                    return Array.Empty<object>();
                }
                else if (this.CreditDebitType == ECreditDebitType.prepaid)
                {
                    return Array.Empty<object>();
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.Otelo, stampings.OteloConsent };
                    }

                    return new object[] { stampings.Otelo };
                }
            }
            else if (this.Brand == BrandKeys.Tivano || this.Brand == BrandKeys.Dsl2)
            {
                if (file.Name.ToLower().Contains("portdefault"))
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.TivanoDsl2Porting1, stampings.TivanoDsl2Porting2, this.Brand == BrandKeys.Tivano ? stampings.TivanoConsent : stampings.Dsl2Consent };
                    }

                    return new object[] { stampings.TivanoDsl2Porting1, stampings.TivanoDsl2Porting2 };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { stampings.TivanoDsl2Activation1, stampings.TivanoDsl2Activation2, this.Brand == BrandKeys.Tivano ? stampings.TivanoConsent : stampings.Dsl2Consent };
                    }

                    return new object[] { stampings.TivanoDsl2Activation1, stampings.TivanoDsl2Activation2 };
                }
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Ds.BrandNotImplemented);
            }
        }

        public IEnumerable<string> GetTagsEpos(Stampings stampings)
        {
            if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.VodafoneBusiness || this.Brand == BrandKeys.Dsl)
            {
                yield return stampings.VfCustomerTag;
            }

            if (this.Consent)
            {
                yield return stampings.VfConsentTag;
            }
        }
    }
}