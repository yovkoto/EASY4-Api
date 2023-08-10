namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    [Serializable()]
    public class SubHandyResponse
    {
        [XmlElement(ElementName = "AuftragsId")]
        public string ContractId { get; set; }

        [XmlElement("Antwortstatus")]
        public Antwortstatus.Antwortstatus Status { get; set; }

        [XmlElement(ElementName = "VOId")]
        public string Void { get; set; }

        [XmlArray("SubsidyEligibilityStatuses")]
        [XmlArrayItem("SubsidyEligibilityStatus")]
        public List<SubsidyEligibilityStatus> Statuses { get; set; }

        public string Produkttyp { get; set; }

        [XmlElement("VFRufnummer")]
        public MobileNumber mobileNumber { get; set; }

        public string Kennwort { get; set; }

        public bool BEWTelefonischeBeratung { get; set; }

        public bool BEWBestandsUndVerbindungsDaten { get; set; }

        public SubHandyCustomerData Kundendaten { get; set; }

        [XmlArray("MoeglicheTarife")]
        [XmlArrayItem("MoeglicherTarif")]
        public List<MoeglicherTarif> Tarife { get; set; }

        public Dienste Dienste { get; set; }

        public HandyOderGratisDienstIstPflicht HandyOderGratisDienstIstPflicht { get; set; }

        public HappyFamily.HappyFamily HappyFamily { get; set; }

        [XmlArray("Artikelliste")]
        [XmlArrayItem("Artikel")]
        public List<Artikel> ArtikelListe { get; set; }

        public SiGoPla SiGoPla { get; set; }

        public Vertragsdaten Vertragsdaten { get; set; }

        public weitereVertragsdaten weitereVertragsdaten { get; set; }

        public KundenVerknuepfung KundenVerknuepfung { get; set; }

        public unbekannt unbekannt { get; set; }

        public string masteredInAO { get; set; }

        public AnswerInfo GetInfo() => new AnswerInfo()
        {
            status = EActivationRequestStatus.done,
            ContractId = this.ContractId,
            CustomerId = this.Kundendaten.Kundennummer,
            CustomerPassword = this.Kennwort,
            MobileNumber = this.mobileNumber.ToString(),
            Info = JsonConvert.SerializeObject(CustomerUi.CustomerUi.FromVodafone(this, (c) =>
            {
                c.contract.msisdn = this.mobileNumber.ToString();
            }))
        };

        public List<string> GetBookedServices()
        {
            if (this.Dienste == null || this.Dienste.DiensteList == null || this.Dienste.DiensteList.Dienste == null)
                return new List<string>();

            return this.Dienste.DiensteList.Dienste.Select(x => x.Code).ToList();
        }

        public CustomerProduct GetBookedProduct() => new CustomerProduct()
        {
            id = this.Vertragsdaten.Tarifoption,
            name = this.Vertragsdaten.AktuellerTarif,
            services = this.GetBookedServices()
        };

        private void CombineProdSubKeysIfNeeded(List<CustomerProduct> data, List<VodafoneProductSub> subs)
        {
            List<CustomerProduct> additional = new List<CustomerProduct>();

            foreach (var p in subs)
            {
                if (p.shouldCombineKeys != null && p.shouldCombineKeys == true)
                {
                    int index = data.FindIndex(x => x.id == p.id);

                    if (index > -1)
                        data[index].id = p.both;
                }
            }
        }

        private void ApplyVirtual(List<CustomerProduct> data, List<VodafoneProductSub> subs)
        {
            List<CustomerProduct> additional = new List<CustomerProduct>();

            foreach (var p in data)
            {
                var pp = VodafoneProductSub.Parse(p.id);

                var alls = subs.Where(x => x.id == pp.id && x.sub.StartsWith(pp.sub));

                foreach (var a in alls)
                {
                    additional.Add(new CustomerProduct()
                    {
                        id = string.Format("{0}{1}", pp.id, a.sub)
                    });
                }
            }

            data.AddRange(additional);

            data = data.Select(x => x.id)
                .Distinct()
                .Select(x => new CustomerProduct()
                {
                    id = x
                }).ToList();
        }

        public CustomerStatus GetStatus()
        {
            var cs = new CustomerStatus();

            if (this.SiGoPla != null)
            {
                cs.status = this.SiGoPla.AktuellerStatus == "S" ? ECustomerStatus.silver :
                    this.SiGoPla.AktuellerStatus == "G" ? ECustomerStatus.gold :
                        this.SiGoPla.AktuellerStatus == "P" ? ECustomerStatus.platinum : ECustomerStatus.undefined;

                cs.statusStart = this.SiGoPla.StatusbeginnDate.HasValue ? this.SiGoPla.StatusbeginnDate.Value : new DateTime(1900, 1, 1);
                cs.statusEnd = this.SiGoPla.StatusendeDate.HasValue ? this.SiGoPla.StatusendeDate.Value : new DateTime(1900, 1, 1);
            }

            return cs;
        }

        public List<CustomerAction> GetActions(Contract contract)
        {
            List<CustomerAction> res = new List<CustomerAction>();

            return res = this.Statuses.Select(x => new CustomerAction()
            {
                type = x.EligibilityType == ECustomerActionType.ART.ToString() ? ECustomerActionType.ART : ECustomerActionType.STD,
                name = x.EligibilityName,
                at = EActivationType.updateContract,
                bc = EBusinessCase.vvl, //vf is allways VVL
                active = x.EligibilityDate.HasValue ? x.EligibilityDate.Value.Date <= DateTime.Now.Date : false,
                possibleFrom = x.EligibilityDate.HasValue ? x.EligibilityDate.Value : new DateTime(1900, 1, 1),
                purchase = x.EligibilityStatus.Rot_ErwerbNichtMoeglich != null ? ECustomerActionPurchase.rot :
                    x.EligibilityStatus.Gelb_ErwerbMoeglichMitTarifwechsel != null ? ECustomerActionPurchase.gelb :
                    x.EligibilityStatus.ErwerbMitAddedRuntimeMoeglich != null ? ECustomerActionPurchase.addedRuntime : ECustomerActionPurchase.gruen
            }).ToList();
        }
    }
}
