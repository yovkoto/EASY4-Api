namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.CompilerServices;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class SignStartRequestMessage : IAutoValidate
    {
        public class OteloStamping1
        {
            public int OffsetPosX { get; set; } = 0;

            public int OffsetPosY { get; set; } = -120;

            public string Tag { get; set; } = "Name und ladungsfähige Anschrift des Anbieters:";
        }

        public class OteloStamping2
        {
            public int OffsetPosX { get; set; } = 0;

            public int OffsetPosY { get; set; } = -60;

            public string Tag { get; set; } = "Unterschrift des Kontoinhabers";
        }

        public class OteloStampingConsent
        {
            public int OffsetPosX { get; set; } = 25;

            public int OffsetPosY { get; set; } = -100;

            public string Tag { get; set; } = "ich willige ein";
        }

        public class DslStamping
        {
            public int OffsetPosX { get; set; } = -20;

            public int OffsetPosY { get; set; } = -40;

            public string Tag { get; set; } = VfCustomer;
        }

        public class DslStampingConsent
        {
            public int OffsetPosX { get; set; } = -20;

            public int OffsetPosY { get; set; } = -40;

            public string Tag { get; set; } = VfConsent;
        }

        public class VfStamping
        {
            public int OffsetPosX { get; set; } = -40;

            public int OffsetPosY { get; set; } = -40;

            public string Tag { get; set; } = VfCustomer;
        }

        public class VfStampingConsent
        {
            public int OffsetPosX { get; set; } = -40;

            public int OffsetPosY { get; set; } = -40;

            public string Tag { get; set; } = VfConsent;
        }

        public class CableStamping1
        {
            public int OffsetPosX { get; set; } = 65;

            public int OffsetPosY { get; set; } = -80;

            public string Tag { get; set; } = "Die Portierung eines 10er-Rufnummernblocks";
        }

        public class CableStamping2
        {
            public int OffsetPosX { get; set; } = 30;

            public int OffsetPosY { get; set; } = -80;

            public string Tag { get; set; } = "Hiermit erteile ich den Auftrag zu vorgenannten Konditionen";
        }

        public class CableStampingConsent
        {
            public int OffsetPosX { get; set; } = 75;

            public int OffsetPosY { get; set; } = -80;

            public string Tag { get; set; } = "Ich kann meine Einwilligung jederzeit ganz oder teilweise mit Wirkung für die Zukunft widerrufen";
        }

        public class CableStampingTv
        {
            public int OffsetPosX { get; set; } = 50;

            public int OffsetPosY { get; set; } = -65;

            public string Tag { get; set; } = "Hiermit erteile ich den Auftrag zu vorgenannten Konditionen";
        }

        public class CableStampingTvConsent
        {
            public int OffsetPosX { get; set; } = 70;

            public int OffsetPosY { get; set; } = -85;

            public string Tag { get; set; } = "Ich kann meine Einwilligung jederzeit ganz oder teilweise mit Wirkung für die Zukunft widerrufen";
        }

        public class CableStampingSepa
        {
            public int OffsetPosX { get; set; } = 65;

            public int OffsetPosY { get; set; } = -45;

            public string Tag { get; set; } = "Unterschrift Kontoinhaber";
        }

        public class TivanoPortingStamping1
        {
            public int OffsetPosX { get; set; } = -40;

            public int OffsetPosY { get; set; } = -60;

            public string Tag { get; set; } = "Anschluss-/Kontoinhaber:";
        }

        public class TivanoPortingStamping2
        {
            public int OffsetPosX { get; set; } = 80;

            public int OffsetPosY { get; set; } = -20;

            public string Tag { get; set; } = "Unterschrift des Kontoinhabers";
        }

        public class TivanoActivationStamping1
        {
            public int OffsetPosX { get; set; } = 0;

            public int OffsetPosY { get; set; } = -60;

            public string Tag { get; set; } = "Unterschrift Kunde/Kontoinhaber";
        }

        public class TivanoActivationStamping2
        {
            public int OffsetPosX { get; set; } = 60;

            public int OffsetPosY { get; set; } = -20;

            public string Tag { get; set; } = "Unterschrift des Kontoinhabers";
        }

        public class TivanoStampingConsent
        {
            public int OffsetPosX { get; set; } = 0;

            public int OffsetPosY { get; set; } = -60;

            public string Tag { get; set; } = "Unterschrift Beratungseinwilligung";
        }

        public const string VfCustomer = "$#Customer#$";

        public const string VfConsent = "$#Vertriebsorganisation";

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
                    return new object[] { new DslStamping(), new DslStampingConsent() };
                }

                // prev: return this.GetTagsEpos();
                return new object[] { new DslStamping() };
            }
            else if (this.Brand == BrandKeys.Vodafone || this.Brand == BrandKeys.VodafoneBusiness)
            {
                if (this.Consent)
                {
                    return new object[] { new VfStamping(), new VfStampingConsent() };
                }

                return new object[] { new VfStamping() };
            }
            else if (this.Brand == BrandKeys.Cable || this.Brand == BrandKeys.Cable2 || this.Brand == BrandKeys.Unity)
            {
                if (file.Type == Easy.Domain.Common.Enums.EDocumentType.sepa)
                {
                    return new object[] { new CableStampingSepa() };
                }
                else if (file.Name.StartsWith("auftragtvkabel", StringComparison.CurrentCultureIgnoreCase) && !file.Name.StartsWith("auftragtvkabelkip", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (this.Consent)
                    {
                        return new object[] { new CableStampingTv(), new CableStampingTvConsent() };
                    }

                    return new object[] { new CableStampingTv() };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { new CableStamping1(), new CableStamping2(), new CableStampingConsent() };
                    }

                    return new object[] { new CableStamping1(), new CableStamping2() };
                }
            }
            else if (this.Brand == BrandKeys.Otelo)
            {
                if (file.Name.Contains("vvltw", StringComparison.CurrentCultureIgnoreCase))
                {
                    return new object[] { new OteloStamping1() };
                }
                else if (file.Name.Contains("vvl", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (this.Consent)
                    {
                        return new object[] { new OteloStamping1(), new OteloStampingConsent() };
                    }

                    return new object[] { new OteloStamping1() };
                }
                else if (file.Name.Contains("option", StringComparison.CurrentCultureIgnoreCase))
                {
                    return Array.Empty<object>();
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { new OteloStamping1(), new OteloStamping2(), new OteloStampingConsent(), };
                    }

                    return new object[] { new OteloStamping1(), new OteloStamping2() };
                }
            }
            else if (this.Brand == BrandKeys.Tivano)
            {
                if (file.Name.Contains("portdefault", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (this.Consent)
                    {
                        return new object[] { new TivanoPortingStamping1(), new TivanoPortingStamping2(), new TivanoStampingConsent() };
                    }

                    return new object[] { new TivanoPortingStamping1(), new TivanoPortingStamping2() };
                }
                else
                {
                    if (this.Consent)
                    {
                        return new object[] { new TivanoActivationStamping1(), new TivanoActivationStamping2(), new TivanoStampingConsent() };
                    }

                    return new object[] { new TivanoActivationStamping1(), new TivanoActivationStamping2() };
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
                yield return VfCustomer;
            }

            if (this.Consent)
            {
                yield return VfConsent;
            }
        }
    }
}