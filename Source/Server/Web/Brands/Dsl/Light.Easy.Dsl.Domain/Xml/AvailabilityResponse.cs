namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml.Serialization;
    using Light.Easy.Dsl.Domain.Extensions;

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class AvailabilityDslC
    {
        [XmlElement("dslAvailability")]
        public AvailabilityResponseC availability { get; set; }
    }

    [Serializable]
    [XmlRoot("dslAvailability")]
    public class AvailabilityResponseC : AvailabiltyData { }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class AvailabilityResponse // : ResponseItem, IAutoParsed // <AvailabilityResponse, AvailabiltyData>
    {
        [XmlElement("dslAvailability")]
        public List<AvailabiltyData> dslAvailability { get; set; }

        //public List<object> GetListData(string input)
        //{
        //    var a = input.Deserialize<AvailabilityResponse>();
        //    this.dslAvailability = a.dslAvailability;
        //    return this.dslAvailability.Select(x => (object)x).ToList();
        //}

        //public void ParseSingle(ArchiveItem item, object what)
        //{
        //    ArchiveItem i = item.Clone<ArchiveItem>();

        //    if (i.Type == EArchiveItemType.error)
        //        ParseError(i, what);
        //    else
        //        ParseSuccess(i, what);

        //    item.children.Add(i);

        //    // this.ParseSingle(item, data as AvailabiltyData);
        //}

        //void ParseError(ArchiveItem item, object what)
        //{
        //    var xml = item.Data.Deserialize<AvailabilityResponseError>();

        //    if (xml != null)
        //    {
        //        // Todo: generate an error and implement
        //        item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = null,
        //            Id = null,
        //            Info = xml.error.errorText
        //        });
        //    }
        //}

        //void ParseSuccess(ArchiveItem item, object what)
        //{
        //    AvailabiltyData data = (AvailabiltyData)what;

        //    item.InResponseTo = data.orderId.text + ".xml";

        //    if (data.responseStatus != null && data.responseStatus.error != null)
        //    {
        //        item.Type = EArchiveItemType.validationError;

        //        item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId.text,
        //            Id = data.orderId.responseId,
        //            ErrorCode = Errors.Api.EndpointError,
        //            Info = "Prüfung Fehlgeschalgen " + data.responseStatus.error.errorText,
        //            Binary = item.BinaryName
        //        });

        //        return;
        //    }

        //    if (data.responseStatus.texts != null && data.responseStatus.texts.Count > 0)
        //    {
        //        if (data.responseStatus.dslAvailabilityCheckResult == null || data.responseStatus.dslAvailabilityCheckResult.available == null)
        //        {
        //            item.Type = EArchiveItemType.validationError;

        //            item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //            {
        //                ResponseId = data.orderId.text,
        //                Id = data.orderId.responseId,
        //                ErrorCode = Errors.Api.EndpointError,
        //                Info = "Prüfung Fehlgeschalgen " + data.responseStatus.texts[0],
        //                Binary = item.BinaryName
        //            });

        //            return;
        //        }
        //        else
        //        {
        //            var msg = data.responseStatus.texts.Where(x => x.IndexOf("Die Verfügbarkeitsprüfung") >= 0).ToList();

        //            if (msg.Count > 0)
        //            {
        //                item.Type = EArchiveItemType.success;

        //                item.Message = JsonConvert.SerializeObject(new AvailabilityResponseJson()
        //                {
        //                    products = new List<AvailabilityPackageInfo>(),
        //                    availabilityMessages = new List<StatusItem>() {
        //                        new StatusItem() { title = "Vodafone DSL", status = EComponentState.negative, description = string.Join(",",msg) },
        //                        new StatusItem() { title = "Vodafone Kabel", status = EComponentState.check },
        //                    },
        //                    warning = string.Join(",", msg)
        //                });
        //            }
        //        }
        //        item.Message = JsonConvert.SerializeObject(data.GetInfo()); // v.g. none of the above conditionals return anything so eventually we return nada and we can not reach the last item.message
        //        return;
        //    }

        //    item.Message = JsonConvert.SerializeObject(data.GetInfo());
        //}
    }

    public class AvailabilityPackageInfo
    {
        public AvailabilityPackageInfo() { }

        public AvailabilityPackageInfo(string id)
        {
            this.productId = id;

            Regex regex = new Regex("PK_INTP_DSL([0-9]{1,6})_1016");
            Match match = regex.Match(id);

            if (match.Success)
            {
                // Console.WriteLine("Found Match for {0}", match.Value);
                // Console.WriteLine("ID was {0}", match.Groups[1].Value);
                this.speed = int.Parse(match.Groups[1].Value);
            }

            this.speedText = string.Format(Constants.Texts.DslSpeedUi, this.speed);
        }

        public string productId { get; set; }

        public List<string> connectionTypes { get; set; }

        public string asb { get; set; }

        public string areaCode { get; set; }

        public string offeredAccessTechnology { get; set; }

        public string bandwidth { get; set; }

        public bool hasComfort { get; set; }

        public string speedText { get; set; }

        public int speed { get; set; }
    }

    /// <summary>
    /// Class used to be stored in the info field of an archive item/request.
    /// </summary>
    public class AvailabilityResponseJson
    {
        public List<AvailabilityPackageInfo> products { get; set; }

        public List<StatusItem> availabilityMessages { get; set; }

        public string warning { get; set; }

        public string hint { get; set; }

        public string areaCode { get; set; }
    }

    public class StatusItem
    {
        public string title { get; set; }

        public string description { get; set; }

        public EComponentState status { get; set; }
    }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class AvailabilityResponseError
    {
        public AvailabilityResponseErrorInner error { get; set; }
    }

    [Serializable]
    public class AvailabilityResponseErrorInner
    {
        public string errorText { get; set; }

        public AvailabilityRequest requests { get; set; }
    }

    [Serializable]
    public class ResponseOrder
    {
        [XmlAttribute]
        public string responseId { get; set; }

        [XmlText]
        public string text { get; set; }
    }

    [Serializable]
    public class AvailabiltyData
    {
        public ResponseOrder orderId { get; set; }

        public ResponseStatus responseStatus { get; set; }

        public string voId { get; set; }

        public AvailabilityAddress dslCustomerAddress { get; set; }

        public CustomerHasArcorLine customerHasArcorLine { get; set; }

        // [XmlArray("availablePackages")]
        // [XmlArrayItem("package")]
        [XmlIgnore]
        public List<AvailabilityPackage> packages { get { return this.availablePackages.allPackages; } }

        [XmlIgnore]
        public List<AvailabilityMessage> availabilityMessage { get { return this.availablePackages.availabilityMessages; } }

        public AvailablePackages availablePackages { get; set; }

        // public AvailabilityResponseJson GetInfo()
        // {
        //     AvailabilityResponseJson m = new AvailabilityResponseJson();
        //     var packs = this.GetPackages(this.packages);
        //     m.products = packs
        //             .Select(x => new AvailabilityPackageInfo(x.packageId)
        //             {
        //                 connectionTypes = x.bandwidthItems.First().connectionTypes.Select(y => y.connectionType).ToList(),
        //                 offeredAccessTechnology = x.bandwidthItems.First().accessTechnology,
        //                 asb = this.availablePackages.asb,
        //                 areaCode = this.availablePackages.areaCode,
        //                 bandwidth = x.bandwidthItems.First().bandwidth,
        //                 hasComfort = x.bandwidthItems.First().HasComfort,
        //             }).ToList();
        //     // g.p. -> EPS-946
        //     if (this.availablePackages != null)
        //     {
        //         m.areaCode = this.availablePackages.areaCode;
        //     }
        //     if (this.availabilityMessage != null)
        //     {
        //         m.availabilityMessages = this.availabilityMessage.Select(x => this.GetStatusItemFromMessage(x)).ToList();
        //     }
        //     m.warning = this.responseStatus != null && this.responseStatus.texts != null ? string.Join(";", this.responseStatus.texts) : null;
        //     if (this.responseStatus != null && this.responseStatus.texts != null && this.responseStatus.texts.Count > 0) // v.g. --> https://lightds.atlassian.net/browse/EO-700
        //     {
        //         if (this.responseStatus.texts[0].StartsWith("Die Verfügbarkeitsprüfung konnte nicht durchgeführt werden"))
        //         {
        //             m.hint = "Die DSL Verfügbarkeitsabfrage steht an dieser Adresse zurzeit nicht zur Verfügung. Bitte versuche es zu einem späteren Zeitpunkt erneut.";
        //             // StatusItem si = new StatusItem()
        //             // {
        //             //    title = "Vodafone DSL",
        //             //    description = "",
        //             //    status = EComponentState.negative
        //             // };
        //             // m.availabilityMessages.Add(si);
        //             m.products = new List<AvailabilityPackageInfo>();
        //             // v.g. explanation-----
        //             // for this address -> 06567 Bad Frankenhausen Kyffhäuser Str. 32, epos has a mistake that WE are trying to cover
        //             //  availability says dsl is available and there are products, upon booking however  it breaks 
        //             // there are no  availabilityMessages so no info what is actually available neither dsl nor kabel(since dsl have the possibility to wipe out kable avail)
        //             // the negative status will be changed in the UI so we dont hardcode availabilityMessages
        //             // https://lightds.atlassian.net/browse/EO-1115
        //         }
        //     }
        //     return m;
        // }

        StatusItem GetStatusItemFromMessage(AvailabilityMessage msg)
        {
            StatusItem si = new StatusItem()
            {
                title = msg.item,
                description = msg.message.StripHTML()
                .StripHTML()
            };

            if (msg.message.Contains("variable-green"))
            {
                si.status = EComponentState.Positive;
            }
            else if (msg.message.Contains("variable-yellow"))
            {
                si.status = EComponentState.Neutral;
            }
            else
            {
                si.status = EComponentState.Negative;
            }

            return si;
        }

        /// <summary>
        /// This function will filter the available packages for the ui according 
        /// to the prios rules
        /// 1. comfort
        /// 2. regio.
        /// </summary>
        /// <param name="packages"></param>
        /// <returns></returns>
        // List<AvailabilityPackage> GetPackages(List<AvailabilityPackage> packagesInput)
        // {
        //     List<AvailabilityPackage> res = new List<AvailabilityPackage>();
        //     // todo: move this DB call globally
        //     using (var db = new DbRawEntities())
        //     {
        //         var keys = db.ActivationProducts
        //             .Join(db.ActivationBrands, p => p.BrandId, b => b.Id, (p, b) => new { P = p, B = b })
        //             .Where(x => x.B.Key == "dsl")
        //             .Select(x => x.P.Key)
        //             .ToList();
        //         /* 2020-01-14 sm tal/nontal deaktiviert 
        //         //filter only local products tal/nontal pk_phone_16 fall
        //         List<AvailabilityPackage> packages = packagesInput.Where(x=>keys.Contains(x.packageId)).ToList();
        //         //if tal only tal in UI
        //         if (packagesInput.Where(x => x.HasTal && keys.Contains(x.packageId)).Count() > 0)
        //             packages = packagesInput.Where(x => x.HasTal && keys.Contains(x.packageId)).ToList();
        //         */
        //         var prods = packages.Where(x => keys.Contains(x.packageId)).ToList();
        //         var dist = prods.Select(x => x.packageId).Distinct().ToList();
        //         foreach (var k in dist)
        //         {
        //             // bool  regio = prods.Where(x => x.packageId == k && x.bandwidthItems.First().HasRegio).Count() > 0;
        //             bool noregio = prods.Where(x => x.packageId == k && !x.bandwidthItems.First().HasRegio).Count() > 0;
        //             AvailabilityPackage pack = null;
        //             if (noregio)
        //             {
        //                 pack = prods.Where(x => x.packageId == k && !x.bandwidthItems.First().HasRegio).FirstOrDefault();
        //             }
        //             else
        //             {
        //                 pack = prods.Where(x => x.packageId == k && x.bandwidthItems.First().HasRegio).FirstOrDefault();
        //             }
        //             res.Add(pack);
        //         }
        //     }
        //     return res;
        // }
    }

    [Serializable]
    public class AvailablePackages
    {
        [XmlElement("package")]
        public List<AvailabilityPackage> allPackages { get; set; }

        [XmlElement("availabilityMessages")]
        public List<AvailabilityMessage> availabilityMessages { get; set; }

        // [XmlElement("radioAvailability")]
        public RadioAvailability radioAvailability { get; set; }

        public string areaCode { get; set; }

        public string asb { get; set; }

        public HvtInformation hvtInformation { get; set; }

        public int maxLTEBandwidthAvailable { get; set; }
    }

    [Serializable]
    public class HvtInformation
    {
        public string cableType { get; set; }

        public string hvtTnb { get; set; }

        public string hvtRegion { get; set; }

        public string hvtPostcode { get; set; }

        public string hvtCity { get; set; }

        public string hvtStreet { get; set; }

        [XmlArray("additionalInformation")]
        [XmlArrayItem("keyValue")]
        public List<KeyValue> additionalInformations { get; set; }

    }

    [Serializable]
    public class KeyValue
    {
        public string key { get; set; }

        public string value { get; set; }
    }

    [Serializable]
    public class RadioAvailability
    {
        public umtsRadio umtsRadio { get; set; }

        public lteRadio lteRadio { get; set; }
    }

    [Serializable]
    public class umtsRadio
    {
        [XmlElement("bandwidthItem")]
        public List<RadioBandWidthItem> bandwidthItem { get; set; }
    }

    [Serializable]
    public class lteRadio
    {
        [XmlElement("bandwidthItem")]
        public List<RadioBandWidthItem> bandwidthItem { get; set; }
    }

    [Serializable]
    public class RadioBandWidthItem
    {
        public int bandwidth { get; set; }

        public indoorOutdoor indoorOutdoor { get; set; }
    }

    [Serializable]
    public class indoorOutdoor
    {
        public indoor indoor { get; set; }

        public indoor outdoor { get; set; }
    }

    [Serializable]
    public class indoor { }

    [Serializable]
    public class outdoor { }

    [Serializable]
    public class AvailabilityMessage
    {
        public string item { get; set; }

        public string message { get; set; }
    }

    [Serializable]
    public class AvailabilityPackage
    {
        public string packageId { get; set; }

        [XmlArray("bandwidthList")]
        [XmlArrayItem("bandwidthItem")]
        public List<BandwidthItem> bandwidthItems { get; set; }

        [XmlIgnore]
        public bool HasTal
        {
            get
            {
                if (bandwidthItems != null)
                {
                    foreach (var b in bandwidthItems)
                    {
                        if (b.talOrNonTal != null && b.talOrNonTal.tal != null)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        [XmlIgnore]
        public List<BandwidthItem> bandwidthItemsTal
        {
            get
            {
                return this.bandwidthItems.Where(x => x.talOrNonTal.tal != null).ToList();
            }
        }
    }

    [Serializable]
    public class BandwidthList
    {
        public BandwidthItem bandwidthItem { get; set; }
    }

    [Serializable]
    public class BandwidthItem
    {
        public string technology { get; set; }

        public string accessTechnology { get; set; }

        public string isNGN { get; set; }

        public string bandwidth { get; set; }

        public talOrNonTal talOrNonTal { get; set; }

        [XmlArray("connectionTypes")]
        [XmlArrayItem("connectionType")]
        public List<ConnectionType> connectionTypes { get; set; }

        public bool vectoringIndicator { get; set; }

        public bool unicastIndicator { get; set; }

        public bool layer2Indicator { get; set; }

        public bool presalesIndicator { get; set; }

        [XmlIgnore]
        public bool HasRegio
        {
            get
            {
                if (connectionTypes != null)
                {
                    foreach (var v in connectionTypes)
                    {
                        if (v.connectionType.ToLower().EndsWith("_regio"))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        [XmlIgnore]
        public bool HasComfort
        {
            get
            {
                if (connectionTypes != null)
                {
                    foreach (var v in connectionTypes)
                    {
                        if (v.connectionType.ToLower().StartsWith("comfort"))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }
    }

    [Serializable]
    public class ConnectionType
    {
        public string connectionType { get; set; }

        public TvCenter tvCenter { get; set; }
    }

    [Serializable]
    public class TvCenter
    {
        public string tvCenterProduct { get; set; }

        [XmlElement("tvCenterOptions")]
        public List<TvCenterOption> tvCenterOptions { get; set; }
    }

    [Serializable]
    public class TvCenterOption
    {
        public string tvCenterOptionKey { get; set; }

        public bool tvCenterOptionValue { get; set; }
    }

    [Serializable]
    public class talOrNonTal
    {
        public nonTal nonTal { get; set; }

        public nonTal tal { get; set; }
    }

    [Serializable]
    public class nonTal { }

    [Serializable]
    public class tal { }

    [Serializable]
    public class ResponseStatus
    {
        public Error error { get; set; }

        public DslAvailabilityCheckResult dslAvailabilityCheckResult { get; set; }

        public ExistingCustomerCheckResult existingCustomerCheckResult { get; set; }

        public RadioAvailabilityCheckResult radioAvailabilityCheckResult { get; set; }

        [XmlArray("backendHint")]
        [XmlArrayItem("hintText")]
        public List<string> texts { get; set; }
    }

    [Serializable]
    public class DslAvailabilityCheckResult : AvailabiliyProductStatus
    {
        public BandwidthNotDetermined bandwidthNotDetermined { get; set; }
    }

    [Serializable]
    public class BandwidthNotDetermined { }

    [Serializable]
    public class GetPossiblePromotionsResult
    {
        public PromotionsReceived promotionsReceived { get; set; }
    }

    [Serializable]
    public class PromotionsReceived { }

    [Serializable]
    public class ExistingCustomerCheckResult : AvailabiliyProductStatus { }

    [Serializable]
    public class RadioAvailabilityCheckResult : AvailabiliyProductStatus { }

    [Serializable]
    public class CustomerHasArcorLine { }

    [Serializable]
    public class AvailabiliyProductStatus
    {
        public available available { get; set; }

        public notAvailable notAvailable { get; set; }

        public insufficientData insufficientData { get; set; }
    }

    [Serializable]
    public class available { }

    [Serializable]
    public class notAvailable { }

    [Serializable]
    public class insufficientData { }

}
