namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Newtonsoft.Json;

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
            Info = JsonConvert.SerializeObject(CustomerUi.FromVodafone(this, (c) =>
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

        public bool VVLmitVFhardwareCheck()
        {
            bool canBeBooked = false;
            using (var db = new DbRawEntities())
            {
                var p = VodafoneProductSub.Parse(this.Vertragsdaten.Tarifoption);

                var result = db.ActivationProducts.Where(x => x.Key == p.id).FirstOrDefault();
                if (result != null) // no join with pr family because we have old gen tariffs
                {
                    var familyInfo = db.ProductFamilies.Where(x => x.Id == result.FamilyId).FirstOrDefault();
                    if (familyInfo != null)
                        canBeBooked = familyInfo.vvlVFHardwareAllowed;
                }
            }
            return canBeBooked;
        }

        /// <summary>
        /// Will return a list with possible target products. If necessary will filter them by the epm_product_target
        /// </summary>
        /// <returns></returns>
        public List<CustomerProduct> GetBookableProducts(Contract contract)
        {
            List<CustomerProduct> res = new List<CustomerProduct>();
            VodafoneProductSub ps = VodafoneProductSub.Parse(this.Vertragsdaten.Tarifoption);
            bool needsActviationType = false;

            using (var db = new DbRawEntities())
            {
                var subs = db.ActivationProductSubs
                    .Include("Product")
                    .Include("Sub")
                    .Where(x => x.Product.BrandId == 1)
                    .Select(x => new VodafoneProductSub()
                    {
                        id = x.Product.Key,
                        sub = x.Sub.Key,
                        shouldCombineKeys = x.CombineProdSubKeys
                    }).ToList();

                var tar = db.ProductTargets.Where(x => x.SourceProduct == ps.id)
                    .ToList()
                    .Where(x => x.BusinessCase == EBusinessCase.vvl)
                    .Select(x => x.TargetProduct)
                    .ToList();

                res = this.Tarife.Select(x => new CustomerProduct()
                {
                    id = x.Tarif
                }).ToList();

                if (tar.Count > 0)
                {
                    List<CustomerProduct> filtered = new List<CustomerProduct>();
                    foreach (var p in res)
                    {
                        var pt = VodafoneProductSub.Parse(p.id);

                        if (tar.Contains(pt.id) || tar.Contains(p.id))
                        {
                            filtered.Add(p);
                            needsActviationType = true;
                        }
                    }

                    res = filtered;
                }

                if (needsActviationType)
                    foreach (var a in contract.actions)
                        a.at = EActivationType.prolongationRed;

                this.CombineProdSubKeysIfNeeded(res, subs);
            }

            return res;
        }

        private void CombineProdSubKeysIfNeeded(List<CustomerProduct> data, List<VodafoneProductSub> subs)
        {
            List<CustomerProduct> additional = new List<CustomerProduct>();

            foreach (VodafonProductSub p in subs)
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

                cs.statusStart = this.SiGoPla.StatusbeginnDate.HasValue ? this.SiGoPla.StatusbeginnDate.Value : Defaults.FirstDate;
                cs.statusEnd = this.SiGoPla.StatusendeDate.HasValue ? this.SiGoPla.StatusendeDate.Value : Defaults.FirstDate;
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
                at = EActivationType.existingCustomer,
                bc = EBusinessCase.vvl, //vf is allways VVL
                active = x.EligibilityDate.HasValue ? x.EligibilityDate.Value.Date <= DateTime.Now.Date : false,
                possibleFrom = x.EligibilityDate.HasValue ? x.EligibilityDate.Value : Defaults.FirstDate,
                purchase = x.EligibilityStatus.Rot_ErwerbNichtMoeglich != null ? ECustomerActionPurchase.rot :
                    x.EligibilityStatus.Gelb_ErwerbMoeglichMitTarifwechsel != null ? ECustomerActionPurchase.gelb :
                    x.EligibilityStatus.ErwerbMitAddedRuntimeMoeglich != null ? ECustomerActionPurchase.addedRuntime : ECustomerActionPurchase.gruen
            }).ToList();
        }

        public List<CustomerNba> GetNba(CustomerUi customer,
            string eposContractId)
        {
            List<CustomerNba> res = new List<CustomerNba>();

            using (var db = new DbRawEntities())
            {
                //in order to check if the dealer has rights to use the nba
                //we need to get to the dealer, at this place the only way is to load the process and get the username
                var request = db.ActivationRequests
                    .Join(db.ActivationOrders, r => r.orderId, o => o.id, (r, o) => new { R = r, O = o })
                    .Join(db.ActivationProcesses, r => r.O.processId, p => p.Id, (r, p) => new { r.R, r.O, P = p })
                    .Where(x => x.R.request == eposContractId)
                    .FirstOrDefault();

                Log.Info("Try get nba for " + eposContractId);

                //should not happen
                if (request == null)
                    throw new TrustlightException(Errors.App.RequestNotFound, Light.Trustlight.Resources.Validation.GeenralErrorTryAgain);

                var bookable = customer.contract.bookableProducts.Select(x => x.id)
                    .ToList();

                var msisdn = customer.contract.msisdn.ToGermanMsisdn();

                var user = db.VfNbaChurner.Where(x => x.Msisdn == msisdn)
                    .ToList()
                    .Where(x => x.Changed.Date >= DateTime.Now.Date.AddDays(-14)) //no churner after 14 days
                    .FirstOrDefault();

                customer.contract.churner = user == null ? false : true;

                // if VVL is not availavble in general
                // or no bookable products provided
                //      then no further nba-actions  will be delivered to the frontend
                if (customer.contract.actions == null || customer.contract.actions.Count == 0 || customer.contract.bookableProducts == null || customer.contract.bookableProducts.Count == 0)
                    return res;

                //check NbaAllowed if not so return empty
                var voID = VodafoneId.Parse(request.P.username);

                var acc = db.Accounts.Where(x => x.InternalId == voID.VoId).FirstOrDefault();

                if (acc == null || acc.NbaAllowed != Common.ENbaAllowed.allowed)
                    return res;

                var dbProducts = db.ActivationProducts
                    .Join(db.ActivationBrands, p => p.BrandId, b => b.Id, (p, b) => new { P = p, B = b })
                    .Where(x => x.B.Key == BrandKeys.Vodafone)
                    .Select(x => x.P)
                    .ToList();

                var products = dbProducts.Select(x => x.Key).ToList();

                var blockedResult = db.VVLblacklists.Where(x => x.key == customer.contract.bookedProduct.id).FirstOrDefault();

                customer.contract.vvlWithCurrentTarifIsBlocked = blockedResult == null ? false : true;

                var subs = db.ActivationSubs
                    .Join(db.ActivationBrands, p => p.BrandId, b => b.Id, (p, b) => new { P = p, B = b })
                    .Where(x => x.B.Key == BrandKeys.Vodafone)
                    .Select(x => x.P.Key)
                    .ToList();

                var nba = user != null && user.Churn ?
                        db.VfNbas
                            .Where(x => x.Source == customer.contract.bookedProduct.id && x.Churn == true && x.Active)
                            .ToList() :
                        db.VfNbas
                            .Where(x => x.Source == customer.contract.bookedProduct.id && x.Churn == false && x.Active)
                            .ToList();

                foreach (var n in nba)
                {
                    //invalid nba
                    if (n.Category == ENbaCategory.undefined)
                        continue;

                    var sp = VodafoneProductSub.Parse(n.Source);
                    var tp = VodafoneProductSub.Parse(n.Target);

                    var tariffCodeWithoutHardware = products.Contains(n.Target); //since in our system the products r inserted without their sub this should work
                    var EPMConnectionAlreadyChecked = false;

                    if (tariffCodeWithoutHardware)
                    {
                        var prEPM = dbProducts.Where(x => x.Key == n.Target).FirstOrDefault();
                        if (prEPM != null)
                        {
                            var prSubEPM = db.ActivationProductSubs.Where(x => x.ProductId == prEPM.Id).FirstOrDefault();
                            if (prSubEPM != null)
                            {
                                var sub = db.ActivationSubs.FirstOrDefault(x => x.Id == prSubEPM.SubId);
                                if (sub != null)
                                {
                                    tp.id = n.Target;
                                    tp.sub = sub.Key;
                                    EPMConnectionAlreadyChecked = true;
                                }
                            }
                        }
                    }

                    if (products.Contains(tp.id) && subs.Contains(tp.sub))
                    {
                        //not bookable
                        if (!bookable.Contains(tp.both))
                            continue;

                        var prod = dbProducts.Where(x => x.Key == tp.id).FirstOrDefault();

                        if (prod.AgeValidation != null && prod.AgeValidation.Contains("-"))
                            if (!AgeValidation.InRange(prod.AgeValidation, customer.birthday))
                                continue;

                        ActivationSub sub = null;
                        ActivationProductSub doesEPMknowsThisCombo = null;

                        if (!EPMConnectionAlreadyChecked)
                        {
                            sub = db.ActivationSubs.FirstOrDefault(x => x.Key == tp.sub);
                            doesEPMknowsThisCombo = db.ActivationProductSubs.Where(x => x.ProductId == prod.Id && x.SubId == sub.Id).FirstOrDefault();
                        }

                        if (doesEPMknowsThisCombo != null || EPMConnectionAlreadyChecked)
                        {
                            res.Add(new CustomerNba()
                            {
                                at = (int)EActivationType.existingCustomer,
                                nbaId = n.Id,
                                bc = EBusinessCase.vvl,
                                product = tp.id,
                                sub = tp.sub,
                                title = n.Title,
                                uiHint = n.UIHint,
                                category = n.Category,
                                services = db.VfNbaSocs.Where(x => x.NbaId == n.Id).Select(x => x.SOC).ToList()
                            });
                        }
                    }
                }
            }

            customer.contract.nba = res;

            return res;
        }
    }
}
