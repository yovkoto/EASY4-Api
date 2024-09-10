namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.CompilerServices;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.Domain.Settings;
    using MassTransit;
    using Microsoft.Extensions.Options;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage(IOptions<DsSettings> settings) : IAutoValidate
    {
        private readonly Stampings stampings = settings.Value.Stampings;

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

        public object GetTags(DocumentDTO file)
        {
            if (this.Brand == BrandKeys.Dsl)
            {
                if (this.Consent)
                {
                    return new object[] { this.stampings.Dsl, this.stampings.DslConsent };
                }

                // prev: return this.GetTagsEpos();
                return new object[] { this.stampings.Dsl };
            }
            else if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.VodafoneBusiness)
            {
                if (this.Consent)
                {
                    return new object[] { this.stampings.Vf, this.stampings.VfConsent };
                }

                return new object[] { this.stampings.Vf };
            }
            else if (this.Brand == BrandKeys.Cable || this.Brand == BrandKeys.Cable2 || this.Brand == BrandKeys.Unity)
            {
                if (file.Type == Easy.Domain.Common.Enums.EDocumentType.sepa)
                {
                    return new object[] { this.stampings.CableSepa };
                }
                else if (file.Name.ToLower().StartsWith("auftragtvkabel")&& !file.Name.StartsWith("auftragtvkabelkip", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.CableTv, this.stampings.CableTvConsent };
                    }

                    return new object[] { this.stampings.CableTv };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.Cable1, this.stampings.Cable2, this.stampings.CableConsent };
                    }

                    return new object[] { this.stampings.Cable1, this.stampings.Cable2 };
                }
            }
            else if (this.Brand == BrandKeys.Otelo)
            {
                if (file.Name.ToLower().Contains("vvltw"))
                {
                    return new object[] { this.stampings.Otelo1, this.stampings.OteloConsent };
                }
                else if (file.Name.ToLower().Contains("vvl"))
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.Otelo1, this.stampings.OteloConsent };
                    }

                    return new object[] { this.stampings.Otelo1 };
                }
                else if (file.Name.ToLower().Contains("option"))
                {
                    return Array.Empty<object>();
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.Otelo1, this.stampings.Otelo2, this.stampings.OteloConsent };
                    }

                    return new object[] { this.stampings.Otelo1, this.stampings.Otelo2 };
                }
            }
            else if (this.Brand == BrandKeys.Tivano)
            {
                if (file.Name.ToLower().Contains("portdefault"))
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.TivanoPorting1, this.stampings.TivanoPorting2, this.stampings.TivanoConsent };
                    }

                    return new object[] { this.stampings.TivanoPorting1, this.stampings.TivanoPorting2 };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { this.stampings.TivanoActivation1, this.stampings.TivanoActivation2, this.stampings.TivanoConsent };
                    }

                    return new object[] { this.stampings.TivanoActivation1, this.stampings.TivanoActivation2 };
                }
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
                yield return this.stampings.VfCustomerTag;
            }

            if (this.Consent)
            {
                yield return this.stampings.VfConsentTag;
            }
        }
    }
}